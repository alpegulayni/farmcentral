using FarmCentral.Domain.Entities;
using FarmCentral.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock-profitability")]
public sealed class LivestockProfitabilityController(FarmCentralDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? groupId, [FromQuery] string? livestockType, CancellationToken ct)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            return BadRequest("The start date must be on or before the end date.");

        var salesQuery = db.LivestockTransactions.AsNoTracking()
            .Where(x => x.TransactionType == LivestockTransactionType.Sale && !x.IsVoided);
        if (from.HasValue) salesQuery = salesQuery.Where(x => x.TransactionDate >= from.Value);
        if (to.HasValue) salesQuery = salesQuery.Where(x => x.TransactionDate <= to.Value);
        if (groupId.HasValue)
            salesQuery = salesQuery.Where(s => db.ProductionGroupMembers.Any(m =>
                m.LivestockId == s.LivestockId && m.ProductionGroupId == groupId.Value &&
                m.JoinedOn <= s.TransactionDate && (!m.LeftOn.HasValue || m.LeftOn >= s.TransactionDate)));

        var sales = await salesQuery.OrderByDescending(x => x.TransactionDate)
            .Select(x => new { x.Id, x.LivestockId, x.TransactionDate, Revenue = x.Amount ?? 0m,
                x.PartyName, x.ReferenceNumber, x.Notes })
            .ToListAsync(ct);
        var animalIds = sales.Select(x => x.LivestockId).Distinct().ToArray();
        var animals = await db.Livestock.AsNoTracking().Where(x => animalIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, ct);
        if (!string.IsNullOrWhiteSpace(livestockType) &&
            !Enum.TryParse<LivestockType>(livestockType, true, out _))
            return BadRequest("Invalid livestock type.");

        var rows = new List<object>();
        decimal totalRevenue = 0, totalCost = 0;
        foreach (var sale in sales)
        {
            if (!animals.TryGetValue(sale.LivestockId, out var animal)) continue;
            if (!string.IsNullOrWhiteSpace(livestockType) &&
                !string.Equals(animal.Type.ToString(), livestockType, StringComparison.OrdinalIgnoreCase)) continue;

            var costs = new List<object>();
            decimal acquisition = animal.PurchaseAmount.GetValueOrDefault();
            if (acquisition > 0 && (animal.PurchaseDate ?? animal.DateAcquired) is DateOnly acquired && acquired <= sale.TransactionDate)
                costs.Add(new { category = "Acquisition", source = "Livestock purchase", amount = acquisition });

            var direct = await db.LivestockExpenses.AsNoTracking()
                .Where(x => x.LivestockId == animal.Id && x.ExpenseDate <= sale.TransactionDate && x.ExpenseCategory != LivestockExpenseCategory.Feed)
                .ToListAsync(ct);
            foreach (var expense in direct)
                costs.Add(new { category = expense.ExpenseCategory.ToString(), source = "Individual expense", amount = expense.Amount });

            var allocations = await (from a in db.GeneralLivestockExpenseAllocations.AsNoTracking()
                join e in db.GeneralLivestockExpenses.AsNoTracking() on a.GeneralLivestockExpenseId equals e.Id
                where a.LivestockId == animal.Id && e.ExpenseDate <= sale.TransactionDate
                select new { e.Category, a.AllocatedAmount }).ToListAsync(ct);
            foreach (var allocation in allocations)
                costs.Add(new { category = allocation.Category, source = "Allocated general expense", amount = allocation.AllocatedAmount });

            var directFeed = await db.FeedConsumptionRecords.AsNoTracking()
                .Where(x => x.LivestockId == animal.Id && x.ConsumptionDate <= sale.TransactionDate)
                .ToListAsync(ct);
            foreach (var consumption in directFeed)
            {
                var lot = await db.FeedPurchases.AsNoTracking().FirstOrDefaultAsync(p => p.Id == consumption.FeedPurchaseId, ct);
                if (lot is not null && lot.QuantityPurchasedKg > 0)
                    costs.Add(new { category = "Feed", source = "Individual feed consumption",
                        amount = consumption.QuantityKg * (lot.TotalCost / lot.QuantityPurchasedKg) });
            }

            var memberships = await db.ProductionGroupMembers.AsNoTracking()
                .Where(m => m.LivestockId == animal.Id && m.JoinedOn <= sale.TransactionDate &&
                    (!m.LeftOn.HasValue || m.LeftOn >= sale.TransactionDate))
                .ToListAsync(ct);
            foreach (var membership in memberships)
            {
                var groupExpenses = await db.ProductionGroupExpenses.AsNoTracking()
                    .Where(e => e.ProductionGroupId == membership.ProductionGroupId && e.ExpenseDate <= sale.TransactionDate &&
                        e.Category != ProductionExpenseCategory.Feed)
                    .ToListAsync(ct);
                foreach (var expense in groupExpenses)
                {
                    var memberCount = await db.ProductionGroupMembers.AsNoTracking().CountAsync(m =>
                        m.ProductionGroupId == membership.ProductionGroupId && m.JoinedOn <= expense.ExpenseDate &&
                        (!m.LeftOn.HasValue || m.LeftOn >= expense.ExpenseDate), ct);
                    if (memberCount > 0)
                        costs.Add(new { category = expense.Category.ToString(), source = "Shared group expense",
                            amount = expense.Amount / memberCount });
                }

                var sharedFeed = await db.FeedConsumptionRecords.AsNoTracking()
                    .Where(c => c.ProductionGroupId == membership.ProductionGroupId && c.LivestockId == null &&
                        c.ConsumptionDate <= sale.TransactionDate)
                    .ToListAsync(ct);
                foreach (var consumption in sharedFeed)
                {
                    var lot = await db.FeedPurchases.AsNoTracking().FirstOrDefaultAsync(p => p.Id == consumption.FeedPurchaseId, ct);
                    var memberCount = await db.ProductionGroupMembers.AsNoTracking().CountAsync(m =>
                        m.ProductionGroupId == membership.ProductionGroupId && m.JoinedOn <= consumption.ConsumptionDate &&
                        (!m.LeftOn.HasValue || m.LeftOn >= consumption.ConsumptionDate), ct);
                    if (lot is not null && lot.QuantityPurchasedKg > 0 && memberCount > 0)
                        costs.Add(new { category = "Feed", source = "Shared group feed consumption",
                            amount = consumption.QuantityKg * (lot.TotalCost / lot.QuantityPurchasedKg) / memberCount });
                }
            }

            var cost = costs.Sum(x => (decimal)x.GetType().GetProperty("amount")!.GetValue(x)!);
            var profit = sale.Revenue - cost;
            totalRevenue += sale.Revenue;
            totalCost += cost;
            var group = await db.ProductionGroupMembers.AsNoTracking()
                .Where(m => m.LivestockId == animal.Id && m.JoinedOn <= sale.TransactionDate &&
                    (!m.LeftOn.HasValue || m.LeftOn >= sale.TransactionDate))
                .Join(db.ProductionGroups.AsNoTracking(), m => m.ProductionGroupId, g => g.Id,
                    (m, g) => new { g.Id, g.Name, g.GroupNumber }).FirstOrDefaultAsync(ct);

            rows.Add(new {
                sale.Id, sale.LivestockId, animal.TagNumber, animal.Name, LivestockType = animal.Type.ToString(),
                SaleDate = sale.TransactionDate, sale.Revenue, TotalCost = cost, Profit = profit,
                ProfitMargin = sale.Revenue > 0 ? profit / sale.Revenue * 100m : (decimal?)null,
                Buyer = sale.PartyName, sale.ReferenceNumber, Group = group, CostBreakdown = costs
            });
        }

        var matchingTypes = string.IsNullOrWhiteSpace(livestockType)
            ? Enum.GetValues<LivestockType>()
            : new[] { Enum.Parse<LivestockType>(livestockType, true) };
        var unallocatedQuery = db.GeneralLivestockExpenses.AsNoTracking();
        if (from.HasValue) unallocatedQuery = unallocatedQuery.Where(x => x.ExpenseDate >= from.Value);
        if (to.HasValue) unallocatedQuery = unallocatedQuery.Where(x => x.ExpenseDate <= to.Value);
        var unallocatedExpenses = await unallocatedQuery.Where(x => matchingTypes.Contains(x.LivestockType))
            .Select(x => new { x.Id, Type = x.LivestockType.ToString(), x.Category, x.Description, x.Amount,
                Allocated = db.GeneralLivestockExpenseAllocations.Where(a => a.GeneralLivestockExpenseId == x.Id)
                    .Sum(a => (decimal?)a.AllocatedAmount) ?? 0m })
            .ToListAsync(ct);
        var unallocated = unallocatedExpenses.Select(x => new {
            x.Id, x.Type, x.Category, x.Description, Amount = Math.Max(0, x.Amount - x.Allocated)
        }).Where(x => x.Amount > 0).ToList();

        return Ok(new {
            From = from, To = to, TotalSales = rows.Count, TotalRevenue = totalRevenue,
            TotalCost = totalCost, NetProfit = totalRevenue - totalCost,
            ProfitMargin = totalRevenue > 0 ? (totalRevenue - totalCost) / totalRevenue * 100m : (decimal?)null,
            UnallocatedGeneralExpenses = unallocated.Sum(x => x.Amount),
            UnallocatedExpenseCount = unallocated.Count,
            UnallocatedExpenses = unallocated,
            Sales = rows
        });
    }
}
