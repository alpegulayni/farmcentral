using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/production/feed/purchases")]
public sealed class FeedPurchasesController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> RemovePurchase(Guid id, CancellationToken ct)
    {
        var purchase = await db.FeedPurchases.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (purchase is null) return NotFound("Feed purchase was not found.");

        var hasConsumption = await db.FeedConsumptionRecords
            .AnyAsync(x => x.FeedPurchaseId == id, ct);
        if (hasConsumption)
            return Conflict("This purchase cannot be removed because feed has already been consumed from it.");

        var transactions = await db.FeedStockTransactions
            .Where(x => x.FeedPurchaseId == id)
            .ToListAsync(ct);

        if (transactions.Any(x => x.TransactionType != FeedStockTransactionType.Purchase))
            return Conflict("This purchase cannot be removed because its stock has been adjusted or moved.");

        db.FeedStockTransactions.RemoveRange(transactions);
        db.FeedPurchases.Remove(purchase);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
