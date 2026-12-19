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
    public async Task<IActionResult> GetSales([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var query = db.LivestockTransactions.AsNoTracking()
            .Where(x => x.TransactionType == LivestockTransactionType.Sale);
        if (from.HasValue) query = query.Where(x => x.TransactionDate >= from.Value);
        if (to.HasValue) query = query.Where(x => x.TransactionDate <= to.Value);
        var sales = await query.OrderByDescending(x => x.TransactionDate)
            .Select(x => new { x.Id, x.LivestockId, x.TransactionDate, ActualSellingPrice = x.Amount,
                x.PartyName, x.ReferenceNumber, x.Notes })
            .ToListAsync(ct);
        return Ok(sales);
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
