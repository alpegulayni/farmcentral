using FarmCentral.Domain.Entities;
using FarmCentral.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock-sales")]
public sealed class LivestockSalesController(FarmCentralDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetSales([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? groupId, CancellationToken ct)
    {
        var query = db.LivestockTransactions.AsNoTracking()
            .Where(x => x.TransactionType == LivestockTransactionType.Sale);
        if (from.HasValue) query = query.Where(x => x.TransactionDate >= from.Value);
        if (to.HasValue) query = query.Where(x => x.TransactionDate <= to.Value);
        if (groupId.HasValue)
            query = query.Where(s => db.ProductionGroupMembers.Any(m =>
                m.LivestockId == s.LivestockId &&
                m.ProductionGroupId == groupId.Value &&
                m.JoinedOn <= s.TransactionDate &&
                (m.LeftOn == null || m.LeftOn >= s.TransactionDate)));

        var sales = await query.OrderByDescending(x => x.CreatedAt)
            .Select(x => new {
                x.Id, x.LivestockId, x.TransactionDate, x.CreatedAt,
                ActualSellingPrice = x.Amount, x.IsVoided,
                x.PartyName, x.ReferenceNumber, x.Notes,
                Group = db.ProductionGroupMembers
                    .Where(m => m.LivestockId == x.LivestockId &&
                        m.JoinedOn <= x.TransactionDate &&
                        (m.LeftOn == null || m.LeftOn >= x.TransactionDate))
                    .Join(db.ProductionGroups, m => m.ProductionGroupId, g => g.Id,
                        (m, g) => new { g.Id, g.Name, g.GroupNumber })
                    .FirstOrDefault()
            })
            .ToListAsync(ct);
        return Ok(sales);
    }

    [HttpPost("{saleId:guid}/void")]
    public async Task<IActionResult> VoidSale(Guid saleId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var sale = await db.LivestockTransactions.FirstOrDefaultAsync(
            x => x.Id == saleId && x.TransactionType == LivestockTransactionType.Sale, ct);
        if (sale is null) return NotFound("Sale record was not found.");
        if (sale.IsVoided) return Conflict("This sale has already been marked as not sold.");

        var animal = await db.Livestock.FirstOrDefaultAsync(x => x.Id == sale.LivestockId, ct);
        if (animal is null) return NotFound("The livestock linked to this sale was not found.");
        if (animal.Status != LivestockStatus.Sold)
            return Conflict("The livestock status has changed since this sale was recorded. Review the animal before reversing this sale.");

        sale.IsVoided = true;
        animal.ChangeStatus(LivestockStatus.Active);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return Ok(new { sale.Id, sale.LivestockId, sale.IsVoided, LivestockStatus = animal.Status.ToString() });
    }

    [HttpPost]
    public async Task<IActionResult> Sell(SellLivestockRequest request, CancellationToken ct)
    {
        if (request.Items is null || request.Items.Count == 0)
            return BadRequest("Select at least one animal to sell.");
        if (request.Items.Any(x => x.ActualSellingPrice <= 0))
            return BadRequest("Every actual selling price must be greater than zero.");
        if (request.Items.Select(x => x.LivestockId).Distinct().Count() != request.Items.Count)
            return BadRequest("Duplicate livestock selections are not allowed.");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var ids = request.Items.Select(x => x.LivestockId).ToArray();
        var animals = await db.Livestock.Where(x => ids.Contains(x.Id)).ToListAsync(ct);
        if (animals.Count != ids.Length)
            return NotFound("One or more selected animals were not found.");
        if (animals.Any(x => x.Status != LivestockStatus.Active))
            return Conflict("Only active livestock can be sold.");

        var date = request.SaleDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        foreach (var item in request.Items)
        {
            var animal = animals.Single(x => x.Id == item.LivestockId);
            db.LivestockTransactions.Add(new LivestockTransaction
            {
                LivestockId = animal.Id,
                TransactionType = LivestockTransactionType.Sale,
                TransactionDate = date,
                Amount = item.ActualSellingPrice,
                PartyName = string.IsNullOrWhiteSpace(request.BuyerName) ? null : request.BuyerName.Trim(),
                ReferenceNumber = string.IsNullOrWhiteSpace(request.ReferenceNumber) ? null : request.ReferenceNumber.Trim(),
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim()
            });
            animal.ChangeStatus(LivestockStatus.Sold);
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return Ok(new { SoldCount = animals.Count, SaleDate = date,
            TotalActualSellingAmount = request.Items.Sum(x => x.ActualSellingPrice) });
    }
}

public sealed record SellLivestockRequest(
    IReadOnlyList<SellLivestockItemRequest> Items,
    DateOnly? SaleDate = null,
    string? BuyerName = null,
    string? ReferenceNumber = null,
    string? Notes = null);

public sealed record SellLivestockItemRequest(Guid LivestockId, decimal ActualSellingPrice);
