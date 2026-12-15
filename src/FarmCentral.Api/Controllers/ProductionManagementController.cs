using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/production")]
public sealed class ProductionManagementController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpGet("batches")]
    public async Task<IActionResult> GetBatches(CancellationToken ct) =>
        Ok(await db.LivestockBatches.AsNoTracking().OrderByDescending(x => x.StartDate).ToListAsync(ct));

    [HttpDelete("batches/{id:guid}")]
    public async Task<IActionResult> ArchiveBatch(Guid id, CancellationToken ct)
    {
        var batch = await db.LivestockBatches.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (batch is null) return NotFound();

        if (await db.ProductionGroups.AnyAsync(x => x.BatchId == id && x.Status == ProductionGroupStatus.Active, ct))
            return Conflict("Archive or remove all active production groups before removing this batch.");

        batch.Status = LivestockBatchStatus.Archived;
        batch.EndDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        var members = await db.LivestockBatchMembers
            .Where(x => x.BatchId == id && x.RemovedOn == null).ToListAsync(ct);
        foreach (var member in members)
            member.RemovedOn = DateOnly.FromDateTime(DateTime.UtcNow);

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("batches")]
    public async Task<IActionResult> CreateBatch(CreateBatchRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.BatchNumber) || string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Batch number and name are required.");
        if (await db.LivestockBatches.AnyAsync(x => x.BatchNumber == request.BatchNumber, ct))
            return Conflict("Batch number already exists.");
        var batch = new LivestockBatch { BatchNumber = request.BatchNumber.Trim(), Name = request.Name.Trim(),
            LivestockType = request.LivestockType, StartDate = request.StartDate, Notes = request.Notes };
        db.LivestockBatches.Add(batch);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetBatches), new { id = batch.Id }, batch);
    }

    [HttpDelete("groups/{id:guid}")]
    public async Task<IActionResult> ArchiveGroup(Guid id, CancellationToken ct)
    {
        var group = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (group is null) return NotFound();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        group.Status = ProductionGroupStatus.Archived;
        group.EndDate ??= today;
        var members = await db.ProductionGroupMembers
            .Where(x => x.ProductionGroupId == id && x.LeftOn == null).ToListAsync(ct);
        foreach (var member in members)
        {
            member.LeftOn = today;
            member.ExitReason = GroupMemberExitReason.Removed;
        }

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("groups/{id:guid}/members/{livestockId:guid}")]
    public async Task<IActionResult> RemoveGroupMember(Guid id, Guid livestockId, CancellationToken ct)
    {
        var member = await db.ProductionGroupMembers.FirstOrDefaultAsync(
            x => x.ProductionGroupId == id && x.LivestockId == livestockId && x.LeftOn == null, ct);
        if (member is null) return NotFound("Active group membership was not found.");

        member.LeftOn = DateOnly.FromDateTime(DateTime.UtcNow);
        member.ExitReason = GroupMemberExitReason.Removed;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("groups")]
    public async Task<IActionResult> GetGroups([FromQuery] Guid? batchId, CancellationToken ct)
    {
        var query = db.ProductionGroups.AsNoTracking().AsQueryable();
        if (batchId.HasValue) query = query.Where(x => x.BatchId == batchId.Value);
        var groups = await query.OrderByDescending(x => x.StartDate).ToListAsync(ct);
        var ids = groups.Select(x => x.Id).ToArray();
        var counts = await db.ProductionGroupMembers.AsNoTracking()
            .Where(x => ids.Contains(x.ProductionGroupId) && x.LeftOn == null)
            .GroupBy(x => x.ProductionGroupId).Select(x => new { Id = x.Key, Count = x.Count() }).ToListAsync(ct);
        return Ok(groups.Select(x => new { Group = x, ActiveAnimals = counts.FirstOrDefault(c => c.Id == x.Id)?.Count ?? 0 }));
    }

    [HttpPost("groups")]
    public async Task<IActionResult> CreateGroup(CreateGroupRequest request, CancellationToken ct)
    {
        var batch = await db.LivestockBatches.FirstOrDefaultAsync(x => x.Id == request.BatchId, ct);
        if (batch is null) return BadRequest("Batch was not found.");
        if (string.IsNullOrWhiteSpace(request.GroupNumber) || string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Group number and name are required.");
        if (await db.ProductionGroups.AnyAsync(x => x.GroupNumber == request.GroupNumber, ct))
            return Conflict("Group number already exists.");
        var group = new ProductionGroup { BatchId = request.BatchId, GroupNumber = request.GroupNumber.Trim(),
            Name = request.Name.Trim(), LivestockType = batch.LivestockType, Purpose = request.Purpose,
            StartDate = request.StartDate, Notes = request.Notes };
        db.ProductionGroups.Add(group);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetGroups), new { batchId = group.BatchId }, group);
    }

    [HttpGet("groups/{id:guid}/members")]
    public async Task<IActionResult> GetGroupMembers(Guid id, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == id, ct)) return NotFound();
        var members = await (from m in db.ProductionGroupMembers.AsNoTracking()
            join a in db.Livestock.AsNoTracking() on m.LivestockId equals a.Id
            where m.ProductionGroupId == id && m.LeftOn == null
            orderby a.TagNumber
            select new { m.Id, m.LivestockId, a.TagNumber, a.Name, a.Type, a.CurrentWeight, m.JoinedOn }).ToListAsync(ct);
        return Ok(members);
    }

    [HttpPost("groups/{id:guid}/members")]
    public async Task<IActionResult> AddGroupMember(Guid id, AddGroupMemberRequest request, CancellationToken ct)
    {
        var group = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (group is null) return NotFound();
        var animal = await db.Livestock.FirstOrDefaultAsync(x => x.Id == request.LivestockId, ct);
        if (animal is null) return BadRequest("Livestock was not found.");
        if (animal.Type != group.LivestockType) return BadRequest("Livestock type must match the production group.");
        if (await db.ProductionGroupMembers.AnyAsync(x => x.LivestockId == animal.Id && x.LeftOn == null, ct))
            return Conflict("Livestock already belongs to an active production group.");
        if (!await db.LivestockBatchMembers.AnyAsync(x => x.BatchId == group.BatchId && x.LivestockId == animal.Id && x.RemovedOn == null, ct))
            db.LivestockBatchMembers.Add(new LivestockBatchMember { BatchId = group.BatchId, LivestockId = animal.Id, JoinedOn = request.JoinedOn });
        db.ProductionGroupMembers.Add(new ProductionGroupMember { ProductionGroupId = id, LivestockId = animal.Id, JoinedOn = request.JoinedOn });
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("groups/{id:guid}/transfers")]
    public async Task<IActionResult> TransferMember(Guid id, TransferMemberRequest request, CancellationToken ct)
    {
        var source = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == id, ct);
        var target = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == request.TargetGroupId, ct);
        if (source is null || target is null) return NotFound("Source or target group was not found.");
        if (source.Id == target.Id || source.LivestockType != target.LivestockType) return BadRequest("Choose a different group with the same livestock type.");
        var member = await db.ProductionGroupMembers.FirstOrDefaultAsync(x => x.ProductionGroupId == id && x.LivestockId == request.LivestockId && x.LeftOn == null, ct);
        if (member is null) return NotFound("Active group membership was not found.");
        member.LeftOn = request.TransferDate; member.ExitReason = GroupMemberExitReason.Transferred;
        db.ProductionGroupMembers.Add(new ProductionGroupMember { ProductionGroupId = target.Id, LivestockId = request.LivestockId, JoinedOn = request.TransferDate });
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPost("groups/{id:guid}/stages")]
    public async Task<IActionResult> RecordStage(Guid id, RecordStageRequest request, CancellationToken ct)
    {
        if (!await db.ProductionGroupMembers.AnyAsync(x => x.ProductionGroupId == id && x.LivestockId == request.LivestockId && x.LeftOn == null, ct))
            return BadRequest("Livestock must be an active member of this group.");
        var current = await db.LivestockProductionStageHistory.FirstOrDefaultAsync(x => x.LivestockId == request.LivestockId && x.EndedOn == null, ct);
        if (current is not null) current.EndedOn = request.StartedOn.AddDays(-1);
        var history = new LivestockProductionStageHistory { LivestockId = request.LivestockId, ProductionGroupId = id, Stage = request.Stage, StartedOn = request.StartedOn, Notes = request.Notes };
        db.LivestockProductionStageHistory.Add(history);
        await db.SaveChangesAsync(ct);
        return Ok(history);
    }

    [HttpGet("feed/products")]
    public async Task<IActionResult> GetFeedProducts(CancellationToken ct) =>
        Ok(await db.FeedProducts.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct));

    [HttpPost("feed/products")]
    public async Task<IActionResult> CreateFeedProduct(CreateFeedProductRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.DefaultUnitWeightKg <= 0) return BadRequest("Name and a positive unit weight are required.");
        var product = new FeedProduct { Name = request.Name.Trim(), Brand = request.Brand, Description = request.Description, DefaultUnitWeightKg = request.DefaultUnitWeightKg };
        db.FeedProducts.Add(product); await db.SaveChangesAsync(ct);
        return Ok(product);
    }

    [HttpGet("feed/suppliers")]
    public async Task<IActionResult> GetSuppliers(CancellationToken ct) =>
        Ok(await db.FeedSuppliers.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct));

    [HttpPost("feed/suppliers")]
    public async Task<IActionResult> CreateSupplier(CreateSupplierRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Supplier name is required.");
        var supplier = new FeedSupplier { Name = request.Name.Trim(), ContactPerson = request.ContactPerson, PhoneNumber = request.PhoneNumber, Email = request.Email, Address = request.Address, Notes = request.Notes };
        db.FeedSuppliers.Add(supplier); await db.SaveChangesAsync(ct); return Ok(supplier);
    }

    [HttpGet("feed/stock")]
    public async Task<IActionResult> GetStock(CancellationToken ct)
    {
        var products = await db.FeedProducts.AsNoTracking().ToListAsync(ct);
        var transactions = await db.FeedStockTransactions.AsNoTracking().ToListAsync(ct);
        return Ok(products.Select(p => new { Product = p, OnHandKg = transactions.Where(t => t.FeedProductId == p.Id).Sum(t => t.TransactionType is FeedStockTransactionType.Purchase or FeedStockTransactionType.AdjustmentIn or FeedStockTransactionType.TransferIn ? t.QuantityKg : -t.QuantityKg) }));
    }

    [HttpGet("feed/purchases")]
    public async Task<IActionResult> GetPurchases(CancellationToken ct) =>
        Ok(await db.FeedPurchases.AsNoTracking().OrderByDescending(x => x.PurchaseDate).ToListAsync(ct));

    [HttpPost("feed/purchases")]
    public async Task<IActionResult> CreatePurchase(CreateFeedPurchaseRequest request, CancellationToken ct)
    {
        if (request.PackageCount <= 0 || request.UnitWeightKg <= 0 || request.PricePerPackage < 0 || request.DiscountAmount < 0 || request.DeliveryCost < 0)
            return BadRequest("Enter valid package, weight, and cost values.");
        if (!await db.FeedProducts.AnyAsync(x => x.Id == request.FeedProductId, ct) || !await db.FeedSuppliers.AnyAsync(x => x.Id == request.FeedSupplierId, ct))
            return BadRequest("Select an existing feed product and supplier.");
        if (request.ProductionGroupId.HasValue && !await db.ProductionGroups.AnyAsync(x => x.Id == request.ProductionGroupId, ct))
            return BadRequest("Production group was not found.");
        var totalKg = request.PackageCount * request.UnitWeightKg;
        var totalCost = request.PackageCount * request.PricePerPackage - request.DiscountAmount + request.DeliveryCost;
        if (totalCost < 0) return BadRequest("Discount cannot exceed the purchase amount.");
        var purchase = new FeedPurchase { FeedProductId = request.FeedProductId, FeedSupplierId = request.FeedSupplierId, BatchId = request.BatchId, ProductionGroupId = request.ProductionGroupId, ProductionStage = request.ProductionStage, PurchaseReference = string.IsNullOrWhiteSpace(request.PurchaseReference) ? $"FP-{Guid.NewGuid():N}"[..15] : request.PurchaseReference.Trim(), PurchaseDate = request.PurchaseDate, PackageCount = request.PackageCount, UnitWeightKg = request.UnitWeightKg, QuantityPurchasedKg = totalKg, PricePerPackage = request.PricePerPackage, DiscountAmount = request.DiscountAmount, DeliveryCost = request.DeliveryCost, TotalCost = totalCost, Notes = request.Notes };
        if (await db.FeedPurchases.AnyAsync(x => x.PurchaseReference == purchase.PurchaseReference, ct)) return Conflict("Purchase reference already exists.");
        db.FeedPurchases.Add(purchase);
        db.FeedStockTransactions.Add(new FeedStockTransaction { FeedProductId = purchase.FeedProductId, FeedPurchaseId = purchase.Id, TransactionType = FeedStockTransactionType.Purchase, TransactionDate = purchase.PurchaseDate, QuantityKg = totalKg, UnitCost = totalKg == 0 ? 0 : totalCost / totalKg, Reference = purchase.PurchaseReference });
        await db.SaveChangesAsync(ct); return Ok(purchase);
    }

    [HttpGet("feed/consumption")]
    public async Task<IActionResult> GetConsumption([FromQuery] Guid? groupId, CancellationToken ct)
    {
        var query = db.FeedConsumptionRecords.AsNoTracking().AsQueryable();
        if (groupId.HasValue) query = query.Where(x => x.ProductionGroupId == groupId.Value);
        return Ok(await query.OrderByDescending(x => x.ConsumptionDate).ToListAsync(ct));
    }

    [HttpPost("feed/consumption")]
    public async Task<IActionResult> RecordConsumption(RecordConsumptionRequest request, CancellationToken ct)
    {
        if (request.QuantityKg <= 0) return BadRequest("Quantity must be greater than zero.");
        var purchase = await db.FeedPurchases.FirstOrDefaultAsync(x => x.Id == request.FeedPurchaseId, ct);
        if (purchase is null || purchase.FeedProductId != request.FeedProductId) return BadRequest("Purchase lot does not match the feed product.");
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == request.ProductionGroupId, ct)) return BadRequest("Production group was not found.");
        var consumed = await db.FeedConsumptionRecords.Where(x => x.FeedPurchaseId == purchase.Id).SumAsync(x => (decimal?)x.QuantityKg, ct) ?? 0;
        if (consumed + request.QuantityKg > purchase.QuantityPurchasedKg) return Conflict("Consumption exceeds the remaining quantity in this purchase lot.");
        var record = new FeedConsumptionRecord { FeedProductId = request.FeedProductId, FeedPurchaseId = request.FeedPurchaseId, ProductionGroupId = request.ProductionGroupId, LivestockId = request.LivestockId, ConsumptionDate = request.ConsumptionDate, QuantityKg = request.QuantityKg, RecordedBy = request.RecordedBy, Notes = request.Notes };
        db.FeedConsumptionRecords.Add(record);
        db.FeedStockTransactions.Add(new FeedStockTransaction { FeedProductId = request.FeedProductId, FeedPurchaseId = request.FeedPurchaseId, ProductionGroupId = request.ProductionGroupId, TransactionType = FeedStockTransactionType.Consumption, TransactionDate = request.ConsumptionDate, QuantityKg = request.QuantityKg, UnitCost = purchase.TotalCost / purchase.QuantityPurchasedKg, Reference = purchase.PurchaseReference });
        purchase.FirstConsumedOn ??= request.ConsumptionDate; purchase.LastConsumedOn = request.ConsumptionDate;
        if (consumed + request.QuantityKg == purchase.QuantityPurchasedKg) { purchase.DepletedOn = request.ConsumptionDate; purchase.Status = FeedPurchaseStatus.Depleted; }
        await db.SaveChangesAsync(ct); return Ok(record);
    }

    [HttpGet("groups/{id:guid}/expenses")]
    public async Task<IActionResult> GetExpenses(Guid id, CancellationToken ct) =>
        Ok(await db.ProductionGroupExpenses.AsNoTracking().Where(x => x.ProductionGroupId == id).OrderByDescending(x => x.ExpenseDate).ToListAsync(ct));

    [HttpPost("groups/{id:guid}/expenses")]
    public async Task<IActionResult> AddExpense(Guid id, CreateExpenseRequest request, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == id, ct)) return NotFound();
        if (request.Amount <= 0 || string.IsNullOrWhiteSpace(request.Description)) return BadRequest("Description and positive amount are required.");
        var expense = new ProductionGroupExpense { ProductionGroupId = id, Category = request.Category, Description = request.Description.Trim(), Amount = request.Amount, ExpenseDate = request.ExpenseDate, Reference = request.Reference, Notes = request.Notes };
        db.ProductionGroupExpenses.Add(expense); await db.SaveChangesAsync(ct); return Ok(expense);
    }

    [HttpGet("groups/{id:guid}/cost-summary")]
    public async Task<IActionResult> GetCostSummary(Guid id, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == id, ct)) return NotFound();
        var expenses = await db.ProductionGroupExpenses.Where(x => x.ProductionGroupId == id).SumAsync(x => (decimal?)x.Amount, ct) ?? 0;
        var feed = await db.FeedConsumptionRecords.Where(x => x.ProductionGroupId == id)
            .Join(db.FeedPurchases, c => c.FeedPurchaseId, p => p.Id, (c,p) => new { c.QuantityKg, p.TotalCost, p.QuantityPurchasedKg })
            .SumAsync(x => (decimal?)(x.QuantityKg * x.TotalCost / x.QuantityPurchasedKg), ct) ?? 0;
        var animalCount = await db.ProductionGroupMembers.CountAsync(x => x.ProductionGroupId == id && x.LeftOn == null, ct);
        return Ok(new { ProductionGroupId = id, AnimalCount = animalCount, FeedCost = feed, OtherExpenses = expenses, TotalCost = feed + expenses, CostPerAnimal = animalCount == 0 ? 0 : (feed + expenses) / animalCount });
    }

    [HttpGet("groups/{id:guid}/valuations")]
    public async Task<IActionResult> GetValuations(Guid id, CancellationToken ct) =>
        Ok(await db.ProductionGroupValuations.AsNoTracking().Where(x => x.ProductionGroupId == id).OrderByDescending(x => x.ValuationDate).ToListAsync(ct));

    [HttpPost("groups/{id:guid}/valuations")]
    public async Task<IActionResult> AddValuation(Guid id, CreateValuationRequest request, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == id, ct)) return NotFound();
        if (request.EstimatedMarketValue < 0 || request.AccumulatedCost < 0) return BadRequest("Values cannot be negative.");
        var valuation = new ProductionGroupValuation { ProductionGroupId = id, ValuationDate = request.ValuationDate, AverageWeightKg = request.AverageWeightKg, ExpectedPricePerKg = request.ExpectedPricePerKg, EstimatedMarketValue = request.EstimatedMarketValue, AccumulatedCost = request.AccumulatedCost, ProjectedProfit = request.EstimatedMarketValue - request.AccumulatedCost, Notes = request.Notes };
        db.ProductionGroupValuations.Add(valuation); await db.SaveChangesAsync(ct); return Ok(valuation);
    }
}

public sealed record CreateBatchRequest(string BatchNumber, string Name, [property: JsonConverter(typeof(JsonStringEnumConverter))] LivestockType LivestockType, DateOnly StartDate, string? Notes);
public sealed record CreateGroupRequest(Guid BatchId, string GroupNumber, string Name, [property: JsonConverter(typeof(JsonStringEnumConverter))] ProductionPurpose Purpose, DateOnly StartDate, string? Notes);
public sealed record AddGroupMemberRequest(Guid LivestockId, DateOnly JoinedOn);
public sealed record TransferMemberRequest(Guid LivestockId, Guid TargetGroupId, DateOnly TransferDate);
public sealed record RecordStageRequest(Guid LivestockId, ProductionStage Stage, DateOnly StartedOn, string? Notes);
public sealed record CreateFeedProductRequest(string Name, string? Brand, string? Description, decimal DefaultUnitWeightKg);
public sealed record CreateSupplierRequest(string Name, string? ContactPerson, string? PhoneNumber, string? Email, string? Address, string? Notes);
public sealed record CreateFeedPurchaseRequest(Guid FeedProductId, Guid FeedSupplierId, Guid? BatchId, Guid? ProductionGroupId, ProductionStage? ProductionStage, string? PurchaseReference, DateOnly PurchaseDate, decimal PackageCount, decimal UnitWeightKg, decimal PricePerPackage, decimal DiscountAmount, decimal DeliveryCost, string? Notes);
public sealed record RecordConsumptionRequest(Guid FeedProductId, Guid FeedPurchaseId, Guid ProductionGroupId, Guid? LivestockId, DateOnly ConsumptionDate, decimal QuantityKg, string? RecordedBy, string? Notes);
public sealed record CreateExpenseRequest(ProductionExpenseCategory Category, string Description, decimal Amount, DateOnly ExpenseDate, string? Reference, string? Notes);
public sealed record CreateValuationRequest(DateOnly ValuationDate, decimal? AverageWeightKg, decimal? ExpectedPricePerKg, decimal EstimatedMarketValue, decimal AccumulatedCost, string? Notes);
