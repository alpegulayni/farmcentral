using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock-pricing")]
public sealed class LivestockPricingController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpGet("animals")]
    public async Task<IActionResult> GetAnimals([FromQuery] decimal? targetProfitMargin, [FromQuery] bool includeGeneralExpenses = false, [FromQuery] bool includeProductionFeed = true, CancellationToken ct = default)
    {
        if (!IsValidMargin(targetProfitMargin)) return BadRequest("Target profit margin must be greater than or equal to 0 and less than 100.");

        var animals = await db.Livestock.AsNoTracking()
            .Where(x => x.Status == LivestockStatus.Active)
            .OrderBy(x => x.Type).ThenBy(x => x.TagNumber)
            .ToListAsync(ct);

        // Farm-wide pricing must still honor each animal's own production-group
        // margin and cost options. Animals without a current group have no group
        // margin, so we do not apply a farm-wide margin to them.
        var currentMemberships = await db.ProductionGroupMembers.AsNoTracking()
            .Where(x => animals.Select(a => a.Id).Contains(x.LivestockId) && !x.LeftOn.HasValue)
            .OrderByDescending(x => x.JoinedOn)
            .ToListAsync(ct);
        var currentGroupByAnimal = currentMemberships
            .GroupBy(x => x.LivestockId)
            .ToDictionary(x => x.Key, x => x.First().ProductionGroupId);
        var groupIds = currentGroupByAnimal.Values.Distinct().ToArray();
        var groupsById = await db.ProductionGroups.AsNoTracking()
            .Where(x => groupIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);

        var results = new List<AnimalPricingResult>();
        foreach (var animal in animals)
        {
            if (currentGroupByAnimal.TryGetValue(animal.Id, out var groupId) &&
                groupsById.TryGetValue(groupId, out var group))
            {
                results.Add(await CalculateAnimal(animal, group.TargetProfitMargin,
                    group.IncludeGeneralLivestockExpenses, group.IncludeProductionFeedCosts, ct));
            }
            else
            {
                results.Add(await CalculateAnimal(animal, null, includeGeneralExpenses, includeProductionFeed, ct));
            }
        }

        return Ok(new
        {
            Items = results,
            TotalAnimals = results.Count,
            TotalRaisingCost = results.Sum(x => x.TotalRaisingCost),
            TotalEstimatedMarketValue = results.Sum(x => x.EstimatedMarketValue ?? 0m),
            TotalSuggestedSellingAmount = results.Sum(x => x.SuggestedSellingAmount ?? 0m),
            TotalExpectedProfit = results.Sum(x => x.ExpectedProfit ?? 0m)
        });
    }

    [HttpGet("animals/{livestockId:guid}")]
    public async Task<IActionResult> GetAnimal(Guid livestockId, [FromQuery] decimal? targetProfitMargin, [FromQuery] bool includeGeneralExpenses = false, [FromQuery] bool includeProductionFeed = true, CancellationToken ct = default)
    {
        if (!IsValidMargin(targetProfitMargin)) return BadRequest("Target profit margin must be greater than or equal to 0 and less than 100.");
        var animal = await db.Livestock.AsNoTracking().FirstOrDefaultAsync(x => x.Id == livestockId, ct);
        if (animal is null) return NotFound("Livestock was not found.");
        return Ok(await CalculateAnimal(animal, targetProfitMargin, includeGeneralExpenses, includeProductionFeed, ct));
    }

    [HttpPost("animals/{livestockId:guid}/calculate")]
    public async Task<IActionResult> Calculate(Guid livestockId, CalculatePricingRequest request, CancellationToken ct)
    {
        if (!IsValidMargin(request.TargetProfitMargin))
            return BadRequest("Target profit margin must be greater than or equal to 0 and less than 100.");
        var animal = await db.Livestock.AsNoTracking().FirstOrDefaultAsync(x => x.Id == livestockId, ct);
        if (animal is null) return NotFound("Livestock was not found.");
        return Ok(await CalculateAnimal(animal, request.TargetProfitMargin, request.IncludeGeneralExpenses, request.IncludeProductionFeed, ct));
    }

    [HttpGet("groups/{groupId:guid}")]
    public async Task<IActionResult> GetGroup(Guid groupId, CancellationToken ct = default)
    {
        var group = await db.ProductionGroups.AsNoTracking().FirstOrDefaultAsync(x => x.Id == groupId, ct);
        if (group is null) return NotFound("Production group was not found.");
        var targetProfitMargin = group.TargetProfitMargin;
        var includeGeneralExpenses = group.IncludeGeneralLivestockExpenses;
        var includeProductionFeed = group.IncludeProductionFeedCosts;
        if (!IsValidMargin(targetProfitMargin)) return BadRequest("Target profit margin must be greater than or equal to 0 and less than 100.");

        // Keep sold animals in group pricing history even if their group
        // membership was closed when the sale was recorded. Other exited members
        // (removed, transferred, or deceased) remain excluded from the current group.
        var members = await db.ProductionGroupMembers.AsNoTracking()
            .Where(x => x.ProductionGroupId == groupId &&
                (!x.LeftOn.HasValue || x.ExitReason == GroupMemberExitReason.Sold))
            .ToListAsync(ct);
        var memberIds = members.Select(x => x.LivestockId).Distinct().ToArray();
        var animals = await db.Livestock.AsNoTracking().Where(x => memberIds.Contains(x.Id))
            .OrderBy(x => x.TagNumber).ToListAsync(ct);
        var results = new List<AnimalPricingResult>();
        foreach (var animal in animals)
            results.Add(await CalculateAnimal(animal, targetProfitMargin, includeGeneralExpenses, includeProductionFeed, ct));

        var totalCost = results.Sum(x => x.TotalRaisingCost);
        var totalWeight = results.Sum(x => x.CurrentWeightKg ?? 0m);
        var breakEven = totalWeight > 0 ? totalCost / totalWeight : (decimal?)null;
        var suggested = breakEven.HasValue && targetProfitMargin.HasValue
            ? breakEven.Value / (1m - targetProfitMargin.Value / 100m) : (decimal?)null;
        // Total selling amount and profit can be calculated from total cost without weight.
        // Weight is only required to derive a per-kg selling price.
        var suggestedTotal = targetProfitMargin.HasValue
            ? totalCost / (1m - targetProfitMargin.Value / 100m) : (decimal?)null;

        return Ok(new
        {
            group.Id, group.GroupNumber, group.Name, LivestockType = group.LivestockType.ToString(),
            MemberCount = animals.Count, TotalWeightKg = totalWeight, TotalRaisingCost = totalCost,
            AcquisitionCost = results.Sum(x => x.AcquisitionCost),
            FeedCost = results.Sum(x => x.FeedCost), OtherExpenses = results.Sum(x => x.OtherExpenses),
            TotalEstimatedMarketValue = results.Sum(x => x.EstimatedMarketValue ?? 0m),
            BreakEvenPricePerKg = breakEven, TargetProfitMargin = targetProfitMargin,
            IncludeGeneralLivestockExpenses = group.IncludeGeneralLivestockExpenses,
            IncludeProductionFeedCosts = group.IncludeProductionFeedCosts,
            SuggestedPricePerKg = suggested, SuggestedSellingAmount = suggestedTotal,
            ExpectedProfit = suggestedTotal.HasValue ? suggestedTotal.Value - totalCost : (decimal?)null,
            Animals = results
        });
    }

    [HttpPut("groups/{groupId:guid}/margin")]
    public async Task<IActionResult> SaveGroupMargin(Guid groupId, SaveProductionGroupMarginRequest request, CancellationToken ct)
    {
        if (!IsValidMargin(request.TargetProfitMargin))
            return BadRequest("Target profit margin must be greater than or equal to 0 and less than 100.");
        var group = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == groupId, ct);
        if (group is null) return NotFound("Production group was not found.");
        group.TargetProfitMargin = request.TargetProfitMargin;
        await db.SaveChangesAsync(ct);
        return Ok(new { groupId, targetProfitMargin = group.TargetProfitMargin });
    }

    [HttpPut("groups/{groupId:guid}/pricing-options")]
    public async Task<IActionResult> SaveGroupPricingOptions(Guid groupId, SaveProductionGroupPricingOptionsRequest request, CancellationToken ct)
    {
        var group = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == groupId, ct);
        if (group is null) return NotFound("Production group was not found.");
        group.IncludeGeneralLivestockExpenses = request.IncludeGeneralLivestockExpenses;
        group.IncludeProductionFeedCosts = request.IncludeProductionFeedCosts;
        await db.SaveChangesAsync(ct);
        return Ok(new { groupId, group.IncludeGeneralLivestockExpenses, group.IncludeProductionFeedCosts });
    }

    [HttpPost("groups/{groupId:guid}/calculate")]
    public async Task<IActionResult> CalculateGroup(Guid groupId, CalculatePricingRequest request, CancellationToken ct)
    {
        var group = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == groupId, ct);
        if (group is null) return NotFound("Production group was not found.");
        group.TargetProfitMargin = request.TargetProfitMargin;
        group.IncludeGeneralLivestockExpenses = request.IncludeGeneralExpenses;
        group.IncludeProductionFeedCosts = request.IncludeProductionFeed;
        await db.SaveChangesAsync(ct);
        return await GetGroup(groupId, ct);
    }

    private async Task<AnimalPricingResult> CalculateAnimal(Livestock animal, decimal? margin, bool includeGeneralExpenses, bool includeProductionFeed, CancellationToken ct)
    {
        var details = new List<PricingCostLine>();
        var asOf = DateOnly.FromDateTime(DateTime.UtcNow);

        // PurchaseAmount is the authoritative recorded cash outlay. Do not require the
        // AcquisitionType flag: legacy records may have an amount but an Unknown type.
        if (animal.PurchaseAmount is > 0)
            details.Add(new("Animal acquisition", "Livestock", animal.Id, animal.PurchaseDate ?? animal.DateAcquired, null, null, animal.PurchaseAmount.Value));

        var directExpenses = await db.LivestockExpenses.AsNoTracking()
            .Where(x => x.LivestockId == animal.Id && x.ExpenseCategory != LivestockExpenseCategory.Feed)
            .ToListAsync(ct);
        details.AddRange(directExpenses.Select(x => new PricingCostLine(
            x.ExpenseCategory.ToString(), "Livestock expense", x.Id, x.ExpenseDate, null, null, x.Amount)));

        if (includeProductionFeed)
        {
            var directConsumption = await db.FeedConsumptionRecords.AsNoTracking()
                .Where(x => x.LivestockId == animal.Id)
                .ToListAsync(ct);
            var directLotIds = directConsumption.Select(x => x.FeedPurchaseId).Distinct().ToArray();
            var directLots = await db.FeedPurchases.AsNoTracking().Where(x => directLotIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, ct);
            foreach (var consumption in directConsumption)
                AddFeedCost(details, consumption, directLots);
        }

        var memberships = await db.ProductionGroupMembers.AsNoTracking()
            .Where(x => x.LivestockId == animal.Id)
            .ToListAsync(ct);
        var groupIds = memberships.Select(x => x.ProductionGroupId).Distinct().ToArray();

        if (groupIds.Length > 0)
        {
            if (includeProductionFeed)
            {
                var sharedConsumption = await db.FeedConsumptionRecords.AsNoTracking()
                    .Where(x => groupIds.Contains(x.ProductionGroupId) && x.LivestockId == null)
                    .ToListAsync(ct);
                var sharedLotIds = sharedConsumption.Select(x => x.FeedPurchaseId).Distinct().ToArray();
                var sharedLots = await db.FeedPurchases.AsNoTracking()
                    .Where(x => sharedLotIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id, ct);

                // Load every membership for these groups. The animal-specific
                // memberships collection above contains only this animal, so using
                // it to calculate memberCount incorrectly treats each animal as the
                // entire group and cannot reliably allocate historical consumption.
                var groupMemberships = await db.ProductionGroupMembers.AsNoTracking()
                    .Where(x => groupIds.Contains(x.ProductionGroupId))
                    .ToListAsync(ct);

                foreach (var consumption in sharedConsumption)
                {
                    var eligibleMembers = groupMemberships.Where(m =>
                        m.ProductionGroupId == consumption.ProductionGroupId &&
                        m.JoinedOn <= consumption.ConsumptionDate &&
                        (!m.LeftOn.HasValue || m.LeftOn.Value >= consumption.ConsumptionDate))
                        .ToList();

                    // Older production-group records may not have reliable historical
                    // membership dates. If no membership row covers the consumption
                    // date at all, use the group's current members rather than dropping
                    // the entire feed cost from livestock pricing.
                    if (eligibleMembers.Count == 0 ||
                        !eligibleMembers.Any(m => m.LivestockId == animal.Id))
                    {
                        var currentMembers = groupMemberships.Where(m =>
                            m.ProductionGroupId == consumption.ProductionGroupId &&
                            !m.LeftOn.HasValue).ToList();

                        if (currentMembers.Any(m => m.LivestockId == animal.Id))
                            eligibleMembers = currentMembers;
                    }

                    if (eligibleMembers.Count == 0 ||
                        !eligibleMembers.Any(m => m.LivestockId == animal.Id))
                        continue;

                    if (!sharedLots.TryGetValue(consumption.FeedPurchaseId, out var lot) ||
                        lot.QuantityPurchasedKg <= 0 || lot.TotalCost <= 0)
                        continue;

                    var unitCost = lot.TotalCost / lot.QuantityPurchasedKg;
                    var allocatedQuantity = consumption.QuantityKg / eligibleMembers.Count;
                    var allocatedCost = allocatedQuantity * unitCost;
                    details.Add(new("Feed (shared group)", "Feed consumption", consumption.Id, consumption.ConsumptionDate,
                        allocatedQuantity, unitCost, allocatedCost));
                }
            }

            var groupExpenses = await db.ProductionGroupExpenses.AsNoTracking()
                .Where(x => groupIds.Contains(x.ProductionGroupId) && x.Category != ProductionExpenseCategory.Feed)
                .ToListAsync(ct);
            foreach (var expense in groupExpenses)
            {
                var memberCount = memberships.Count(m => m.ProductionGroupId == expense.ProductionGroupId &&
                    m.JoinedOn <= expense.ExpenseDate && (!m.LeftOn.HasValue || m.LeftOn.Value >= expense.ExpenseDate));
                if (memberCount <= 0) continue;
                details.Add(new(expense.Category.ToString(), "Shared group expense", expense.Id, expense.ExpenseDate,
                    null, null, expense.Amount / memberCount));
            }
        }

        if (includeGeneralExpenses)
        {
            // Include this animal's explicit allocations plus its equal share of any
            // unallocated balance so recorded farm overhead is represented in pricing.
            var activeAnimalCount = await db.Livestock.AsNoTracking()
                .CountAsync(x => x.Type == animal.Type && x.Status == LivestockStatus.Active, ct);

            var generalExpenses = await db.GeneralLivestockExpenses.AsNoTracking()
                .Where(x => x.LivestockType == animal.Type)
                .Select(expense => new
                {
                    expense.Id,
                    expense.Category,
                    expense.ExpenseDate,
                    expense.Amount,
                    AllocatedTotal = db.GeneralLivestockExpenseAllocations
                        .Where(x => x.GeneralLivestockExpenseId == expense.Id)
                        .Sum(x => (decimal?)x.AllocatedAmount) ?? 0m,
                    AllocatedToAnimal = db.GeneralLivestockExpenseAllocations
                        .Where(x => x.GeneralLivestockExpenseId == expense.Id && x.LivestockId == animal.Id)
                        .Sum(x => (decimal?)x.AllocatedAmount) ?? 0m
                })
                .ToListAsync(ct);

            foreach (var expense in generalExpenses)
            {
                var unallocatedBalance = Math.Max(0m, expense.Amount - expense.AllocatedTotal);
                var sharedUnallocatedAmount = activeAnimalCount > 0
                    ? unallocatedBalance / activeAnimalCount
                    : 0m;
                var animalExpenseAmount = expense.AllocatedToAnimal + sharedUnallocatedAmount;

                if (animalExpenseAmount <= 0m) continue;

                details.Add(new PricingCostLine(
                    "General: " + expense.Category, "General livestock expense", expense.Id,
                    expense.ExpenseDate, null, null, animalExpenseAmount));
            }
        }
        var latestWeight = await db.LivestockWeightHistory.AsNoTracking()
            .Where(x => x.LivestockId == animal.Id)
            .OrderByDescending(x => x.RecordedAt)
            .Select(x => (decimal?)x.Weight)
            .FirstOrDefaultAsync(ct);
        var weight = latestWeight ?? animal.CurrentWeight;
        var acquisitionCost = details.Where(x => x.Category == "Animal acquisition").Sum(x => x.Amount);
        var totalCost = details.Sum(x => x.Amount);
        var breakEven = weight is > 0 ? totalCost / weight.Value : (decimal?)null;
        var suggestedPerKg = breakEven.HasValue && margin.HasValue
            ? breakEven.Value / (1m - margin.Value / 100m) : (decimal?)null;
        // Total selling amount and profit do not depend on weight. Weight is only
        // required for the suggested selling price per kilogram.
        var suggestedTotal = margin.HasValue
            ? totalCost / (1m - margin.Value / 100m) : (decimal?)null;
        var marketValue = animal.CurrentMarketValue;
        var marketPerKg = marketValue.HasValue && weight is > 0 ? marketValue.Value / weight.Value : (decimal?)null;
        var expectedProfit = suggestedTotal.HasValue ? suggestedTotal.Value - totalCost : (decimal?)null;
        var productionStart = animal.DateAcquired ?? animal.PurchaseDate;
        var productionDays = productionStart.HasValue ? Math.Max(0, asOf.DayNumber - productionStart.Value.DayNumber) : (int?)null;

        return new AnimalPricingResult(
            animal.Id, animal.TagNumber, animal.Name, animal.Type.ToString(), animal.Breed, animal.Status.ToString(),
            weight, productionDays, totalCost, acquisitionCost,
            details.Where(x => x.Category.StartsWith("Feed", StringComparison.OrdinalIgnoreCase)).Sum(x => x.Amount),
            details.Where(x => !x.Category.StartsWith("Feed", StringComparison.OrdinalIgnoreCase) && x.SourceType != "Livestock").Sum(x => x.Amount),
            breakEven, margin, suggestedPerKg, suggestedTotal, marketPerKg, marketValue, expectedProfit,
            weight.HasValue && weight.Value > 0 && productionStart.HasValue,
            details.OrderBy(x => x.Date).ThenBy(x => x.SourceType).ToList());
    }

    private static void AddFeedCost(List<PricingCostLine> details, FeedConsumptionRecord consumption, IReadOnlyDictionary<Guid, FeedPurchase> lots)
    {
        if (!lots.TryGetValue(consumption.FeedPurchaseId, out var lot) || lot.QuantityPurchasedKg <= 0) return;
        var unitCost = lot.TotalCost / lot.QuantityPurchasedKg;
        details.Add(new("Feed", "Feed consumption", consumption.Id, consumption.ConsumptionDate,
            consumption.QuantityKg, unitCost, consumption.QuantityKg * unitCost));
    }

    private static bool IsValidMargin(decimal? margin) => !margin.HasValue || (margin.Value >= 0 && margin.Value < 100 && decimal.Truncate(margin.Value) == margin.Value);

    public sealed record SaveProductionGroupMarginRequest(decimal? TargetProfitMargin);
    public sealed record SaveProductionGroupPricingOptionsRequest(bool IncludeGeneralLivestockExpenses, bool IncludeProductionFeedCosts);
    public sealed record CalculatePricingRequest(decimal TargetProfitMargin, bool IncludeGeneralExpenses = false, bool IncludeProductionFeed = true);
    public sealed record PricingCostLine(string Category, string SourceType, Guid SourceId, DateOnly? Date,
        decimal? QuantityKg, decimal? UnitCostPerKg, decimal Amount);
    public sealed record AnimalPricingResult(Guid LivestockId, string TagNumber, string Name, string Type, string? Breed, string Status,
        decimal? CurrentWeightKg, int? ProductionDays, decimal TotalRaisingCost, decimal AcquisitionCost, decimal FeedCost, decimal OtherExpenses,
        decimal? BreakEvenPricePerKg, decimal? TargetProfitMargin, decimal? SuggestedPricePerKg,
        decimal? SuggestedSellingAmount, decimal? MarketPricePerKg, decimal? EstimatedMarketValue,
        decimal? ExpectedProfit, bool DataComplete, IReadOnlyList<PricingCostLine> CostBreakdown);
}

