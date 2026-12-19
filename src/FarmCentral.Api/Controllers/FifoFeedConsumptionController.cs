using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/production/feed/consumption")]
public sealed class FifoFeedConsumptionController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpPost("fifo")]
    public async Task<IActionResult> RecordFifoConsumption(RecordFifoConsumptionRequest request, CancellationToken ct)
    {
        if (request.QuantityKg <= 0) return BadRequest("Consumption quantity must be greater than zero.");

        var group = await db.ProductionGroups.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ProductionGroupId, ct);
        if (group is null) return NotFound("Production group was not found.");

        if (!await db.FeedProducts.AnyAsync(x => x.Id == request.FeedProductId && x.IsActive, ct))
            return NotFound("Active feed product was not found.");

        if (request.LivestockId.HasValue &&
            !await db.ProductionGroupMembers.AnyAsync(x =>
                x.ProductionGroupId == request.ProductionGroupId &&
                x.LivestockId == request.LivestockId.Value &&
                x.JoinedOn <= request.ConsumptionDate &&
                (!x.LeftOn.HasValue || x.LeftOn.Value >= request.ConsumptionDate), ct))
            return BadRequest("The selected livestock is not an active member of this production group on the consumption date.");

        if (request.StageHistoryId.HasValue &&
            !await db.LivestockProductionStageHistory.AnyAsync(x =>
                x.Id == request.StageHistoryId.Value &&
                x.ProductionGroupId == request.ProductionGroupId &&
                (!request.LivestockId.HasValue || x.LivestockId == request.LivestockId.Value), ct))
            return BadRequest("The selected production stage does not belong to this group and livestock.");

        var candidateLots = await db.FeedPurchases
            .Where(x => x.FeedProductId == request.FeedProductId &&
                        x.PurchaseDate <= request.ConsumptionDate &&
                        (x.ProductionGroupId == request.ProductionGroupId ||
                         (x.ProductionGroupId == null && (x.BatchId == null || x.BatchId == group.BatchId))))
            .OrderBy(x => x.PurchaseDate)
            .ThenBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

        if (candidateLots.Count == 0) return BadRequest("No eligible feed purchase lots were found for this product and production group.");

        var lotIds = candidateLots.Select(x => x.Id).ToArray();
        var transactions = await db.FeedStockTransactions.AsNoTracking()
            .Where(x => x.FeedPurchaseId.HasValue && lotIds.Contains(x.FeedPurchaseId.Value) &&
                        x.TransactionDate <= request.ConsumptionDate)
            .Select(x => new { LotId = x.FeedPurchaseId!.Value, x.TransactionType, x.QuantityKg })
            .ToListAsync(ct);

        var remainingByLot = transactions.GroupBy(x => x.LotId).ToDictionary(
            x => x.Key,
            x => x.Sum(t => IsStockIncrease(t.TransactionType) ? t.QuantityKg : -t.QuantityKg));

        var remainingToAllocate = request.QuantityKg;
        var allocations = new List<ConsumptionAllocation>();
        foreach (var lot in candidateLots)
        {
            var available = Math.Max(0m, remainingByLot.GetValueOrDefault(lot.Id));
            if (available <= 0) continue;

            var allocated = Math.Min(available, remainingToAllocate);
            var unitCost = lot.QuantityPurchasedKg > 0 ? lot.TotalCost / lot.QuantityPurchasedKg : 0m;
            if (unitCost <= 0) return BadRequest($"Purchase lot '{lot.PurchaseReference}' has no valid unit cost.");

            var record = new FeedConsumptionRecord
            {
                FeedProductId = request.FeedProductId,
                FeedPurchaseId = lot.Id,
                ProductionGroupId = request.ProductionGroupId,
                LivestockId = request.LivestockId,
                StageHistoryId = request.StageHistoryId,
                ConsumptionDate = request.ConsumptionDate,
                QuantityKg = allocated,
                RecordedBy = Normalize(request.RecordedBy),
                Notes = Normalize(request.Notes)
            };
            db.FeedConsumptionRecords.Add(record);
            db.FeedStockTransactions.Add(new FeedStockTransaction
            {
                FeedProductId = request.FeedProductId,
                FeedPurchaseId = lot.Id,
                ProductionGroupId = request.ProductionGroupId,
                TransactionType = FeedStockTransactionType.Consumption,
                TransactionDate = request.ConsumptionDate,
                QuantityKg = allocated,
                UnitCost = unitCost,
                Reference = lot.PurchaseReference,
                Reason = "FIFO feed consumption"
            });

            lot.FirstConsumedOn ??= request.ConsumptionDate;
            if (!lot.LastConsumedOn.HasValue || request.ConsumptionDate > lot.LastConsumedOn.Value)
                lot.LastConsumedOn = request.ConsumptionDate;
            if (allocated == available)
            {
                lot.DepletedOn = request.ConsumptionDate;
                lot.Status = FeedPurchaseStatus.Depleted;
            }

            allocations.Add(new ConsumptionAllocation(lot.Id, lot.PurchaseReference, allocated, unitCost, allocated * unitCost));
            remainingToAllocate -= allocated;
            if (remainingToAllocate <= 0) break;
        }

        if (remainingToAllocate > 0)
            return BadRequest($"Insufficient eligible feed stock. Short by {remainingToAllocate:0.###} kg.");

        await db.SaveChangesAsync(ct);
        return Ok(new
        {
            request.FeedProductId,
            request.ProductionGroupId,
            request.LivestockId,
            request.ConsumptionDate,
            RequestedQuantityKg = request.QuantityKg,
            AllocatedQuantityKg = allocations.Sum(x => x.QuantityKg),
            TotalConsumptionCost = allocations.Sum(x => x.TotalCost),
            Allocations = allocations
        });
    }

    private static bool IsStockIncrease(FeedStockTransactionType type) =>
        type is FeedStockTransactionType.Purchase or FeedStockTransactionType.AdjustmentIn
            or FeedStockTransactionType.Returned or FeedStockTransactionType.TransferIn;

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public sealed record RecordFifoConsumptionRequest(Guid FeedProductId, Guid ProductionGroupId,
        Guid? LivestockId, Guid? StageHistoryId, DateOnly ConsumptionDate, decimal QuantityKg,
        string? RecordedBy, string? Notes);
    public sealed record ConsumptionAllocation(Guid FeedPurchaseId, string PurchaseReference,
        decimal QuantityKg, decimal UnitCostPerKg, decimal TotalCost);
}
