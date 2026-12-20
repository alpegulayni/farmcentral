using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/production")]
public sealed class ProductionController(IFarmCentralDbContext db) : ControllerBase
{
[HttpDelete("batches/{id:guid}")]
    public async Task<IActionResult> ArchiveBatch(Guid id, CancellationToken ct)
    {
        var batch = await db.LivestockBatches.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (batch is null) return NotFound();

        if (await db.ProductionGroups.AnyAsync(x => x.BatchId == id && x.Status == ProductionGroupStatus.Active, ct))
            return Conflict("Archive or remove all active production groups before archiving this stock-in.");

        batch.Status = LivestockBatchStatus.Archived;
        batch.EndDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        var members = await db.LivestockBatchMembers
            .Where(x => x.BatchId == id && x.RemovedOn == null).ToListAsync(ct);
        foreach (var member in members)
            member.RemovedOn = DateOnly.FromDateTime(DateTime.UtcNow);

        await db.SaveChangesAsync(ct);
        return NoContent();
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

    [HttpGet("batches")]
    public async Task<IActionResult> GetBatches(CancellationToken ct)
    {
        var rows = await db.LivestockBatches.AsNoTracking().OrderByDescending(x => x.StartDate)
            .Select(x => new {
                x.Id, x.BatchNumber, x.Name, LivestockType = x.LivestockType.ToString(), x.StartDate, x.EndDate, Status = x.Status.ToString(), x.Notes,
                TotalLivestock = db.LivestockBatchMembers.Count(m => m.BatchId == x.Id && m.RemovedOn == null),
                TotalPurchaseAmount = db.LivestockBatchMembers.Where(m => m.BatchId == x.Id && m.RemovedOn == null)
                    .Join(db.Livestock, m => m.LivestockId, l => l.Id, (m, l) => l.PurchaseAmount ?? 0m).Sum(),
                AssignedLivestock = db.LivestockBatchMembers.Where(m => m.BatchId == x.Id && m.RemovedOn == null)
                    .Count(m => db.ProductionGroupMembers.Any(gm => gm.LivestockId == m.LivestockId && gm.LeftOn == null)),
                UnassignedLivestock = db.LivestockBatchMembers.Where(m => m.BatchId == x.Id && m.RemovedOn == null)
                    .Count(m => !db.ProductionGroupMembers.Any(gm => gm.LivestockId == m.LivestockId && gm.LeftOn == null))
            }).ToListAsync(ct);
        return Ok(rows);
    }

    [HttpPost("batches")]
    public async Task<IActionResult> CreateBatch(CreateBatchRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Stock-in name is required.");
        if (!Enum.TryParse<LivestockType>(request.LivestockType, true, out var type) || !Enum.IsDefined(type)) return BadRequest("Invalid livestock type.");
        var batchNumber = $"STK-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        var batch = new LivestockBatch { BatchNumber = batchNumber, Name = request.Name.Trim(), LivestockType = type, StartDate = request.StartDate, Notes = Normalize(request.Notes) };
        db.LivestockBatches.Add(batch);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetBatches), new { id = batch.Id }, new { batch.Id, batch.BatchNumber, batch.Name, LivestockType = batch.LivestockType.ToString(), batch.StartDate, Status = batch.Status.ToString(), batch.Notes });
    }

    [HttpPut("batches/{id:guid}")]
    public async Task<IActionResult> UpdateBatch(Guid id, UpdateBatchRequest request, CancellationToken ct)
    {
        var batch = await db.LivestockBatches.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (batch is null) return NotFound("Livestock stock-in was not found.");
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Stock-in name is required.");
        if (!Enum.TryParse<LivestockType>(request.LivestockType, true, out var type) || !Enum.IsDefined(type))
            return BadRequest("Invalid livestock type.");
        if (request.StartDate > DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
            return BadRequest("Start date cannot be in the future.");
        batch.Name = request.Name.Trim();
        batch.LivestockType = type;
        batch.StartDate = request.StartDate;
        batch.Notes = Normalize(request.Notes);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("batches/{batchId:guid}/members")]
    public async Task<IActionResult> GetBatchMembers(Guid batchId, CancellationToken ct)
    {
        if (!await db.LivestockBatches.AnyAsync(x => x.Id == batchId, ct))
            return NotFound("Livestock stock-in was not found.");

        var members = await (
            from membership in db.LivestockBatchMembers.AsNoTracking()
            join animal in db.Livestock.AsNoTracking() on membership.LivestockId equals animal.Id
            where membership.BatchId == batchId && membership.RemovedOn == null
            orderby membership.JoinedOn descending
            select new {
                membership.Id, membership.LivestockId, animal.TagNumber, animal.Name,
                Type = animal.Type.ToString(), animal.Breed, animal.Gender, animal.CurrentWeight,
                animal.PurchaseAmount, membership.JoinedOn,
                IsAssignedToGroup = db.ProductionGroupMembers.Any(gm => gm.LivestockId == animal.Id && gm.LeftOn == null)
            }).ToListAsync(ct);

        return Ok(members);
    }

    [HttpPost("batches/{batchId:guid}/members")]
    public async Task<IActionResult> AddBatchMembers(Guid batchId, AddBatchMembersRequest request, CancellationToken ct)
    {
        var batch = await db.LivestockBatches.FirstOrDefaultAsync(x => x.Id == batchId, ct);
        if (batch is null) return NotFound("Batch was not found.");
        if (batch.Status != LivestockBatchStatus.Active) return Conflict("Livestock can only be received into an active stock-in.");
        if (request.LivestockIds is null || request.LivestockIds.Count == 0) return BadRequest("At least one livestock ID is required.");
        if (request.LivestockIds.Any(x => x == Guid.Empty) || request.LivestockIds.Distinct().Count() != request.LivestockIds.Count)
            return BadRequest("Livestock IDs must be valid and unique.");

        var animals = await db.Livestock.Where(x => request.LivestockIds.Contains(x.Id)).ToListAsync(ct);
        if (animals.Count != request.LivestockIds.Count) return NotFound("One or more livestock records were not found.");
        if (animals.Any(x => x.Type != batch.LivestockType)) return BadRequest("All livestock must match the batch livestock type.");
        if (animals.Any(x => x.Status != LivestockStatus.Active)) return Conflict("Only active livestock can be added to a batch.");

        var alreadyInBatch = await db.LivestockBatchMembers.AnyAsync(x =>
            request.LivestockIds.Contains(x.LivestockId) && x.RemovedOn == null, ct);
        if (alreadyInBatch) return Conflict("One or more livestock already belong to an active batch.");

        // BatchId + LivestockId is a permanent alternate key, so a previously
        // removed membership must be reactivated instead of inserting a duplicate row.
        var previousMemberships = await db.LivestockBatchMembers
            .Where(x => x.BatchId == batchId && request.LivestockIds.Contains(x.LivestockId))
            .ToDictionaryAsync(x => x.LivestockId, ct);

        foreach (var animal in animals)
        {
            if (previousMemberships.TryGetValue(animal.Id, out var previousMembership))
            {
                previousMembership.JoinedOn = request.JoinedOn;
                previousMembership.RemovedOn = null;
                previousMembership.Notes = Normalize(request.Notes);
            }
            else
            {
                db.LivestockBatchMembers.Add(new LivestockBatchMember
                {
                    BatchId = batchId,
                    LivestockId = animal.Id,
                    JoinedOn = request.JoinedOn,
                    Notes = Normalize(request.Notes)
                });
            }
        }

        await db.SaveChangesAsync(ct);
        return Ok(new { batchId, addedCount = animals.Count, request.JoinedOn });
    }

    [HttpDelete("batches/{batchId:guid}/members/{livestockId:guid}")]
    public async Task<IActionResult> RemoveBatchMember(Guid batchId, Guid livestockId, CancellationToken ct)
    {
        var membership = await db.LivestockBatchMembers.FirstOrDefaultAsync(x =>
            x.BatchId == batchId && x.LivestockId == livestockId && x.RemovedOn == null, ct);
        if (membership is null) return NotFound("Active batch membership was not found.");
        if (await db.ProductionGroupMembers.AnyAsync(x => x.LivestockId == livestockId && x.LeftOn == null, ct))
            return Conflict("Remove the livestock from its active production group before removing it from stock-in.");

        membership.RemovedOn = DateOnly.FromDateTime(DateTime.UtcNow);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("groups")]
    public async Task<IActionResult> GetGroups([FromQuery] Guid? batchId, CancellationToken ct)
    {
        var query = db.ProductionGroups.AsNoTracking();
        if (batchId.HasValue) query = query.Where(x => x.BatchId == batchId.Value);
        var rows = await query.OrderByDescending(x => x.StartDate).Select(x => new {
            x.Id, x.BatchId, x.GroupNumber, x.Name, LivestockType = x.LivestockType.ToString(), Purpose = x.Purpose.ToString(),
            Status = x.Status.ToString(), x.StartDate, x.EndDate, x.Notes,
            MemberCount = db.ProductionGroupMembers.Count(m => m.ProductionGroupId == x.Id && m.LeftOn == null),
            BatchNumber = db.LivestockBatches.Where(b => b.Id == x.BatchId).Select(b => b.BatchNumber).FirstOrDefault()
        }).ToListAsync(ct);
        return Ok(rows);
    }

    [HttpPost("groups")]
    public async Task<IActionResult> CreateGroup(CreateGroupRequest request, CancellationToken ct)
    {
        var batch = await db.LivestockBatches.FirstOrDefaultAsync(x => x.Id == request.BatchId, ct);
        if (batch is null) return NotFound("Batch was not found.");
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Production group name is required.");
        if (!Enum.TryParse<ProductionPurpose>(request.Purpose, true, out var purpose) || !Enum.IsDefined(purpose)) return BadRequest("Invalid production purpose.");
        var groupNumber = $"GRP-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
        var group = new ProductionGroup { BatchId = batch.Id, GroupNumber = groupNumber, Name = request.Name.Trim(), LivestockType = batch.LivestockType, Purpose = purpose, StartDate = request.StartDate, Notes = Normalize(request.Notes) };
        db.ProductionGroups.Add(group);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetGroups), new { batchId = batch.Id }, new { group.Id, group.BatchId, group.GroupNumber, group.Name, LivestockType = group.LivestockType.ToString(), Purpose = group.Purpose.ToString(), Status = group.Status.ToString(), group.StartDate, group.Notes });
    }

    [HttpPost("groups/{groupId:guid}/members")]
    public async Task<IActionResult> AddMember(Guid groupId, AddGroupMemberRequest request, CancellationToken ct)
    {
        var group = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == groupId, ct);
        if (group is null) return NotFound("Production group was not found.");
        var animal = await db.Livestock.FirstOrDefaultAsync(x => x.Id == request.LivestockId, ct);
        if (animal is null) return NotFound("Livestock was not found.");
        if (animal.Type != group.LivestockType) return BadRequest("Livestock type must match the production group.");
        if (await db.ProductionGroupMembers.AnyAsync(x => x.LivestockId == animal.Id && x.LeftOn == null, ct)) return Conflict("Livestock already belongs to an active production group.");
        if (group.Status != ProductionGroupStatus.Active) return Conflict("Livestock can only be assigned to an active production group.");
        var batchMember = await db.LivestockBatchMembers.FirstOrDefaultAsync(x =>
            x.BatchId == group.BatchId && x.LivestockId == animal.Id && x.RemovedOn == null, ct);
        if (batchMember is null) return BadRequest("Livestock must be recorded in the production group's stock-in before it can be assigned.");
        db.ProductionGroupMembers.Add(new ProductionGroupMember { ProductionGroupId = group.Id, BatchId = group.BatchId, LivestockId = animal.Id, JoinedOn = request.JoinedOn, Notes = Normalize(request.Notes) });
        await db.SaveChangesAsync(ct);
        return Ok(new { groupId, livestockId = animal.Id, request.JoinedOn });
    }

    [HttpPost("groups/{groupId:guid}/members/{livestockId:guid}/transfer")]
    public async Task<IActionResult> TransferMember(Guid groupId, Guid livestockId, TransferGroupMemberRequest request, CancellationToken ct)
    {
        var member = await db.ProductionGroupMembers.FirstOrDefaultAsync(x => x.ProductionGroupId == groupId && x.LivestockId == livestockId && x.LeftOn == null, ct);
        if (member is null) return NotFound("Active group membership was not found.");
        var sourceGroup = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == groupId, ct);
        if (sourceGroup is null) return NotFound("Source group was not found.");
        var target = await db.ProductionGroups.FirstOrDefaultAsync(x => x.Id == request.TargetGroupId, ct);
        if (target is null) return NotFound("Target group was not found.");
        if (target.LivestockType != sourceGroup.LivestockType) return BadRequest("Target group livestock type does not match.");
        if (target.Id == groupId) return BadRequest("Target group must be different.");
        if (target.BatchId != sourceGroup.BatchId) return BadRequest("Livestock can only be transferred between groups from the same stock-in.");
        if (!await db.LivestockBatchMembers.AnyAsync(x => x.BatchId == target.BatchId && x.LivestockId == livestockId && x.RemovedOn == null, ct))
            return BadRequest("Livestock must remain active in the group's stock-in.");
        if (await db.ProductionGroupMembers.AnyAsync(x => x.LivestockId == livestockId && x.LeftOn == null && x.ProductionGroupId != groupId, ct)) return Conflict("Livestock already has another active group membership.");
        member.LeftOn = request.TransferDate; member.ExitReason = GroupMemberExitReason.Transferred;
        db.ProductionGroupMembers.Add(new ProductionGroupMember { ProductionGroupId = target.Id, BatchId = target.BatchId, LivestockId = livestockId, JoinedOn = request.TransferDate, Notes = Normalize(request.Notes) });
        await db.SaveChangesAsync(ct);
        return Ok(new { livestockId, fromGroupId = groupId, toGroupId = target.Id, request.TransferDate });
    }

    [HttpGet("feed/products")]
    public async Task<IActionResult> GetFeedProducts(CancellationToken ct) => Ok(await db.FeedProducts.AsNoTracking().OrderBy(x => x.Name)
        .Select(x => new { x.Id, x.Name, x.Brand, x.Description, x.DefaultUnitWeightKg, x.IsActive }).ToListAsync(ct));

    [HttpPost("feed/products")]
    public async Task<IActionResult> CreateFeedProduct(FeedProductRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.DefaultUnitWeightKg < 0) return BadRequest("A product name and non-negative default unit weight are required.");
        var item = new FeedProduct { Name = request.Name.Trim(), Brand = Normalize(request.Brand), Description = Normalize(request.Description), DefaultUnitWeightKg = request.DefaultUnitWeightKg, IsActive = true };
        db.FeedProducts.Add(item); await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetFeedProducts), new { id = item.Id }, new { item.Id, item.Name, item.Brand, item.Description, item.DefaultUnitWeightKg, item.IsActive });
    }

    [HttpGet("feed/suppliers")]
    public async Task<IActionResult> GetSuppliers(CancellationToken ct) => Ok(await db.FeedSuppliers.AsNoTracking().OrderBy(x => x.Name)
        .Select(x => new { x.Id, x.Name, x.ContactPerson, x.PhoneNumber, x.Email, x.Address, x.IsActive, x.Notes }).ToListAsync(ct));

    [HttpPost("feed/suppliers")]
    public async Task<IActionResult> CreateSupplier(FeedSupplierRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Supplier name is required.");
        var supplier = new FeedSupplier { Name = request.Name.Trim(), ContactPerson = Normalize(request.ContactPerson), PhoneNumber = Normalize(request.PhoneNumber), Email = Normalize(request.Email), Address = Normalize(request.Address), Notes = Normalize(request.Notes), IsActive = true };
        db.FeedSuppliers.Add(supplier); await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetSuppliers), new { id = supplier.Id }, new { supplier.Id, supplier.Name, supplier.ContactPerson, supplier.PhoneNumber, supplier.Email, supplier.Address, supplier.IsActive, supplier.Notes });
    }

    [HttpGet("feed/purchases")]
    public async Task<IActionResult> GetPurchases(CancellationToken ct)
    {
        var purchases = await db.FeedPurchases.AsNoTracking()
            .OrderByDescending(x => x.PurchaseDate)
            .Select(x => new {
                x.Id, x.FeedProductId,
                ProductName = db.FeedProducts.Where(p => p.Id == x.FeedProductId).Select(p => p.Name).FirstOrDefault(),
                x.FeedSupplierId,
                SupplierName = db.FeedSuppliers.Where(s => s.Id == x.FeedSupplierId).Select(s => s.Name).FirstOrDefault(),
                x.BatchId, x.ProductionGroupId,
                ProductionStage = x.ProductionStage.HasValue ? x.ProductionStage.Value.ToString() : null,
                x.PurchaseReference, x.PurchaseDate, x.QuantityPurchasedKg, x.PackageCount, x.UnitWeightKg,
                x.PricePerPackage, x.DiscountAmount, x.DeliveryCost, x.TotalCost,
                x.FirstConsumedOn, x.LastConsumedOn, x.DepletedOn,
                Status = x.Status.ToString(), x.Notes
            }).ToListAsync(ct);

        var purchaseIds = purchases.Select(x => x.Id).ToList();
        var transactions = await db.FeedStockTransactions.AsNoTracking()
            .Where(t => t.FeedPurchaseId.HasValue && purchaseIds.Contains(t.FeedPurchaseId.Value))
            .Select(t => new { t.FeedPurchaseId, t.TransactionType, t.QuantityKg })
            .ToListAsync(ct);

        var purchaseById = purchases.ToDictionary(p => p.Id);
        var remainingByPurchase = transactions
            .GroupBy(t => t.FeedPurchaseId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(t =>
                t.TransactionType == FeedStockTransactionType.Purchase
                    ? purchaseById[g.Key].PackageCount * purchaseById[g.Key].UnitWeightKg
                    : (t.TransactionType == FeedStockTransactionType.AdjustmentIn ||
                       t.TransactionType == FeedStockTransactionType.Returned ||
                       t.TransactionType == FeedStockTransactionType.TransferIn)
                        ? t.QuantityKg
                        : -t.QuantityKg));

        return Ok(purchases.Select(p => new {
            p.Id, p.FeedProductId, p.ProductName, p.FeedSupplierId, p.SupplierName,
            p.BatchId, p.ProductionGroupId, p.ProductionStage, p.PurchaseReference, p.PurchaseDate,
            p.QuantityPurchasedKg, p.PackageCount, p.UnitWeightKg, p.PricePerPackage,
            p.DiscountAmount, p.DeliveryCost, p.TotalCost, p.FirstConsumedOn, p.LastConsumedOn,
            p.DepletedOn, p.Status, p.Notes,
            RemainingKg = remainingByPurchase.GetValueOrDefault(p.Id, 0m)
        }));
    }

    [HttpPost("feed/purchases")]
    public async Task<IActionResult> CreatePurchase(CreateFeedPurchaseRequest request, CancellationToken ct)
    {
        if (!await db.FeedProducts.AnyAsync(x => x.Id == request.FeedProductId && x.IsActive, ct)) return NotFound("Active feed product was not found.");
        if (!await db.FeedSuppliers.AnyAsync(x => x.Id == request.FeedSupplierId && x.IsActive, ct)) return NotFound("Active supplier was not found.");
        if (request.PackageCount <= 0 || request.UnitWeightKg <= 0 || request.PricePerPackage < 0 || request.DiscountAmount < 0 || request.DeliveryCost < 0) return BadRequest("Package count and unit weight must be positive, and costs cannot be negative.");
        if (string.IsNullOrWhiteSpace(request.PurchaseReference)) return BadRequest("Purchase reference is required.");
        if (await db.FeedPurchases.AnyAsync(x => x.PurchaseReference == request.PurchaseReference.Trim(), ct)) return Conflict("Purchase reference already exists.");
        if (request.ProductionGroupId.HasValue && !await db.ProductionGroups.AnyAsync(x => x.Id == request.ProductionGroupId, ct)) return NotFound("Production group was not found.");
        var totalQuantityKg = request.PackageCount * request.UnitWeightKg;
        var total = request.PackageCount * request.PricePerPackage - request.DiscountAmount + request.DeliveryCost;
        if (total < 0) return BadRequest("Discount cannot exceed the package cost.");
        var purchase = new FeedPurchase { FeedProductId = request.FeedProductId, FeedSupplierId = request.FeedSupplierId, BatchId = request.BatchId, ProductionGroupId = request.ProductionGroupId, ProductionStage = ParseEnum<ProductionStage>(request.ProductionStage), PurchaseReference = request.PurchaseReference.Trim(), PurchaseDate = request.PurchaseDate, QuantityPurchasedKg = totalQuantityKg, PackageCount = request.PackageCount, UnitWeightKg = request.UnitWeightKg, PricePerPackage = request.PricePerPackage, DiscountAmount = request.DiscountAmount, DeliveryCost = request.DeliveryCost, TotalCost = total, Notes = Normalize(request.Notes) };
        db.FeedPurchases.Add(purchase);
        db.FeedStockTransactions.Add(new FeedStockTransaction { FeedProductId = purchase.FeedProductId, FeedPurchaseId = purchase.Id, ProductionGroupId = purchase.ProductionGroupId, TransactionType = FeedStockTransactionType.Purchase, TransactionDate = purchase.PurchaseDate, QuantityKg = totalQuantityKg, UnitCost = totalQuantityKg == 0 ? 0 : total / totalQuantityKg, Reference = purchase.PurchaseReference, Reason = "Purchase received" });
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetPurchases), new { id = purchase.Id }, new { purchase.Id, purchase.PurchaseReference, purchase.TotalCost, purchase.QuantityPurchasedKg, Status = purchase.Status.ToString() });
    }

    [HttpGet("feed/stock")]
    public async Task<IActionResult> GetStock(CancellationToken ct)
    {
        var products = await db.FeedProducts.AsNoTracking()
            .Select(p => new { p.Id, p.Name, p.Brand })
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

        var transactions = await db.FeedStockTransactions.AsNoTracking()
            .Select(t => new { t.FeedProductId, t.FeedPurchaseId, t.TransactionType, t.QuantityKg })
            .ToListAsync(ct);

        var purchases = await db.FeedPurchases.AsNoTracking()
            .Select(p => new { p.Id, p.PackageCount, p.UnitWeightKg })
            .ToDictionaryAsync(p => p.Id, ct);

        var quantitiesByProduct = transactions
            .GroupBy(t => t.FeedProductId)
            .ToDictionary(g => g.Key, g => g.Sum(t =>
            {
                if (t.TransactionType == FeedStockTransactionType.Purchase &&
                    t.FeedPurchaseId.HasValue &&
                    purchases.TryGetValue(t.FeedPurchaseId.Value, out var purchase))
                    return purchase.PackageCount * purchase.UnitWeightKg;

                return (t.TransactionType == FeedStockTransactionType.Purchase ||
                        t.TransactionType == FeedStockTransactionType.AdjustmentIn ||
                        t.TransactionType == FeedStockTransactionType.Returned ||
                        t.TransactionType == FeedStockTransactionType.TransferIn)
                    ? t.QuantityKg
                    : -t.QuantityKg;
            }));

        return Ok(products.Select(p => new {
            p.Id, p.Name, p.Brand,
            QuantityOnHandKg = quantitiesByProduct.GetValueOrDefault(p.Id, 0m)
        }));
    }

    [HttpGet("feed/consumption")]
    public async Task<IActionResult> GetConsumption([FromQuery] Guid? groupId, CancellationToken ct)
    {
        var query = db.FeedConsumptionRecords.AsNoTracking();
        if (groupId.HasValue) query = query.Where(x => x.ProductionGroupId == groupId.Value);
        return Ok(await query.OrderByDescending(x => x.ConsumptionDate).Select(x => new { x.Id, x.FeedProductId, x.FeedPurchaseId, x.ProductionGroupId, x.LivestockId, x.StageHistoryId, x.ConsumptionDate, x.QuantityKg, x.RecordedBy, x.Notes,
            ProductName = db.FeedProducts.Where(p => p.Id == x.FeedProductId).Select(p => p.Name).FirstOrDefault(),
            PurchaseReference = db.FeedPurchases.Where(p => p.Id == x.FeedPurchaseId).Select(p => p.PurchaseReference).FirstOrDefault(),
            GroupName = db.ProductionGroups.Where(g => g.Id == x.ProductionGroupId).Select(g => g.Name).FirstOrDefault() }).ToListAsync(ct));
    }

    [HttpPost("feed/consumption")]
    public async Task<IActionResult> RecordConsumption(CreateFeedConsumptionRequest request, CancellationToken ct)
    {
        if (request.QuantityKg <= 0) return BadRequest("Consumption quantity must be greater than zero.");
        var purchase = await db.FeedPurchases.FirstOrDefaultAsync(x => x.Id == request.FeedPurchaseId, ct);
        if (purchase is null) return NotFound("Feed purchase lot was not found.");
        if (purchase.FeedProductId != request.FeedProductId) return BadRequest("Feed product does not match the selected purchase lot.");
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == request.ProductionGroupId, ct)) return NotFound("Production group was not found.");
        var onHand = await db.FeedStockTransactions.Where(x => x.FeedPurchaseId == purchase.Id)
            .SumAsync(x => (decimal?)(x.TransactionType == FeedStockTransactionType.Purchase ? purchase.PackageCount * purchase.UnitWeightKg : (x.TransactionType == FeedStockTransactionType.AdjustmentIn || x.TransactionType == FeedStockTransactionType.Returned || x.TransactionType == FeedStockTransactionType.TransferIn) ? x.QuantityKg : -x.QuantityKg), ct) ?? 0m;
        if (request.QuantityKg > onHand) return BadRequest($"Insufficient stock in this purchase lot. Available: {onHand:0.###} kg.");
        var record = new FeedConsumptionRecord { FeedProductId = request.FeedProductId, FeedPurchaseId = purchase.Id, ProductionGroupId = request.ProductionGroupId, LivestockId = request.LivestockId, StageHistoryId = request.StageHistoryId, ConsumptionDate = request.ConsumptionDate, QuantityKg = request.QuantityKg, RecordedBy = Normalize(request.RecordedBy), Notes = Normalize(request.Notes) };
        db.FeedConsumptionRecords.Add(record);
        db.FeedStockTransactions.Add(new FeedStockTransaction { FeedProductId = purchase.FeedProductId, FeedPurchaseId = purchase.Id, ProductionGroupId = request.ProductionGroupId, TransactionType = FeedStockTransactionType.Consumption, TransactionDate = request.ConsumptionDate, QuantityKg = request.QuantityKg, UnitCost = purchase.QuantityPurchasedKg == 0 ? null : purchase.TotalCost / purchase.QuantityPurchasedKg, Reference = purchase.PurchaseReference, Reason = "Feed consumed by production group" });
        purchase.FirstConsumedOn ??= request.ConsumptionDate;
        if (!purchase.LastConsumedOn.HasValue || request.ConsumptionDate > purchase.LastConsumedOn.Value) purchase.LastConsumedOn = request.ConsumptionDate;
        if (request.QuantityKg == onHand) { purchase.DepletedOn = request.ConsumptionDate; purchase.Status = FeedPurchaseStatus.Depleted; }
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetConsumption), new { groupId = request.ProductionGroupId }, new { record.Id, record.FeedProductId, record.FeedPurchaseId, record.ProductionGroupId, record.ConsumptionDate, record.QuantityKg });
    }

    [HttpGet("groups/{groupId:guid}/expenses")]
    public async Task<IActionResult> GetExpenses(Guid groupId, CancellationToken ct) => Ok(await db.ProductionGroupExpenses.AsNoTracking().Where(x => x.ProductionGroupId == groupId).OrderByDescending(x => x.ExpenseDate).Select(x => new { x.Id, x.ProductionGroupId, Category = x.Category.ToString(), x.Description, x.Amount, x.ExpenseDate, x.Reference, x.Notes }).ToListAsync(ct));

    [HttpPost("groups/{groupId:guid}/expenses")]
    public async Task<IActionResult> AddExpense(Guid groupId, CreateGroupExpenseRequest request, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == groupId, ct)) return NotFound("Production group was not found.");
        if (string.IsNullOrWhiteSpace(request.Description) || request.Amount <= 0) return BadRequest("Description and a positive amount are required.");
        if (!Enum.TryParse<ProductionExpenseCategory>(request.Category, true, out var category) || !Enum.IsDefined(category)) return BadRequest("Invalid expense category.");
        var expense = new ProductionGroupExpense { ProductionGroupId = groupId, Category = category, Description = request.Description.Trim(), Amount = request.Amount, ExpenseDate = request.ExpenseDate, Reference = Normalize(request.Reference), Notes = Normalize(request.Notes) };
        db.ProductionGroupExpenses.Add(expense); await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetExpenses), new { groupId }, new { expense.Id, expense.ProductionGroupId, Category = expense.Category.ToString(), expense.Description, expense.Amount, expense.ExpenseDate, expense.Reference, expense.Notes });
    }

    [HttpGet("groups/{groupId:guid}/valuations")]
    public async Task<IActionResult> GetValuations(Guid groupId, CancellationToken ct) => Ok(await db.ProductionGroupValuations.AsNoTracking().Where(x => x.ProductionGroupId == groupId).OrderByDescending(x => x.ValuationDate).Select(x => new { x.Id, x.ProductionGroupId, x.ValuationDate, x.AverageWeightKg, x.ExpectedPricePerKg, x.EstimatedMarketValue, x.AccumulatedCost, x.ProjectedProfit, x.Notes }).ToListAsync(ct));

    [HttpPost("groups/{groupId:guid}/valuations")]
    public async Task<IActionResult> AddValuation(Guid groupId, CreateGroupValuationRequest request, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == groupId, ct)) return NotFound("Production group was not found.");
        if (request.AverageWeightKg < 0 || request.ExpectedPricePerKg < 0 || request.EstimatedMarketValue < 0 || request.AccumulatedCost < 0) return BadRequest("Valuation values cannot be negative.");
        var valuation = new ProductionGroupValuation { ProductionGroupId = groupId, ValuationDate = request.ValuationDate, AverageWeightKg = request.AverageWeightKg, ExpectedPricePerKg = request.ExpectedPricePerKg, EstimatedMarketValue = request.EstimatedMarketValue, AccumulatedCost = request.AccumulatedCost, ProjectedProfit = request.EstimatedMarketValue - request.AccumulatedCost, Notes = Normalize(request.Notes) };
        db.ProductionGroupValuations.Add(valuation); await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetValuations), new { groupId }, new { valuation.Id, valuation.ProductionGroupId, valuation.ValuationDate, valuation.AverageWeightKg, valuation.ExpectedPricePerKg, valuation.EstimatedMarketValue, valuation.AccumulatedCost, valuation.ProjectedProfit, valuation.Notes });
    }

    [HttpGet("groups/{groupId:guid}/members")]
    public async Task<IActionResult> GetMembers(Guid groupId, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == groupId, ct)) return NotFound("Production group was not found.");
        var members =
            from membership in db.ProductionGroupMembers.AsNoTracking()
            join animal in db.Livestock.AsNoTracking() on membership.LivestockId equals animal.Id
            where membership.ProductionGroupId == groupId && membership.LeftOn == null
            orderby membership.JoinedOn descending
            select new
            {
                membership.Id,
                membership.LivestockId,
                TagNumber = animal.TagNumber,
                Name = animal.Name,
                Type = animal.Type.ToString(),
                animal.Breed,
                animal.Gender,
                CurrentWeight = animal.CurrentWeight,
                JoinedOn = membership.JoinedOn
            };

        return Ok(await members.ToListAsync(ct));
    }

    [HttpGet("groups/{groupId:guid}/stages")]
    public async Task<IActionResult> GetStages(Guid groupId, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == groupId, ct)) return NotFound("Production group was not found.");
        return Ok(await db.LivestockProductionStageHistory.AsNoTracking().Where(x => x.ProductionGroupId == groupId)
            .OrderByDescending(x => x.StartedOn).Select(x => new { x.Id, x.LivestockId, x.ProductionGroupId, Stage = x.Stage.ToString(), x.StartedOn, x.EndedOn, x.Notes }).ToListAsync(ct));
    }

    [HttpPost("groups/{groupId:guid}/stages")]
    public async Task<IActionResult> AddStage(Guid groupId, CreateStageRequest request, CancellationToken ct)
    {
        if (!await db.ProductionGroups.AnyAsync(x => x.Id == groupId, ct)) return NotFound("Production group was not found.");
        if (!await db.ProductionGroupMembers.AnyAsync(x => x.ProductionGroupId == groupId && x.LivestockId == request.LivestockId && x.LeftOn == null, ct)) return BadRequest("Livestock must be an active member of this group.");
        if (!Enum.TryParse<ProductionStage>(request.Stage, true, out var stage) || !Enum.IsDefined(stage)) return BadRequest("Invalid production stage.");
        var current = await db.LivestockProductionStageHistory.FirstOrDefaultAsync(x => x.LivestockId == request.LivestockId && x.EndedOn == null, ct);
        if (current is not null) current.EndedOn = request.StartedOn.AddDays(-1);
        var item = new LivestockProductionStageHistory { LivestockId = request.LivestockId, ProductionGroupId = groupId, Stage = stage, StartedOn = request.StartedOn, Notes = Normalize(request.Notes) };
        db.LivestockProductionStageHistory.Add(item); await db.SaveChangesAsync(ct);
        return Ok(new { item.Id, item.LivestockId, item.ProductionGroupId, Stage = item.Stage.ToString(), item.StartedOn, item.EndedOn, item.Notes });
    }

    [HttpGet("feed/supplier-prices")]
    public async Task<IActionResult> GetSupplierPrices([FromQuery] Guid? productId, CancellationToken ct)
    {
        var query = db.FeedSupplierPrices.AsNoTracking();
        if (productId.HasValue) query = query.Where(x => x.FeedProductId == productId.Value);
        return Ok(await query.OrderByDescending(x => x.EffectiveFrom).Select(x => new { x.Id, x.FeedProductId, x.FeedSupplierId,
            ProductName = db.FeedProducts.Where(p => p.Id == x.FeedProductId).Select(p => p.Name).FirstOrDefault(),
            SupplierName = db.FeedSuppliers.Where(s => s.Id == x.FeedSupplierId).Select(s => s.Name).FirstOrDefault(),
            x.PricePerUnit, x.UnitWeightKg, x.EffectiveFrom, x.EffectiveTo, x.Notes }).ToListAsync(ct));
    }

    [HttpPost("feed/supplier-prices")]
    public async Task<IActionResult> AddSupplierPrice(CreateSupplierPriceRequest request, CancellationToken ct)
    {
        if (!await db.FeedProducts.AnyAsync(x => x.Id == request.FeedProductId, ct) || !await db.FeedSuppliers.AnyAsync(x => x.Id == request.FeedSupplierId, ct)) return NotFound("Feed product or supplier was not found.");
        if (request.PricePerUnit < 0 || request.UnitWeightKg <= 0) return BadRequest("Price cannot be negative and unit weight must be greater than zero.");
        var price = new FeedSupplierPrice { FeedProductId = request.FeedProductId, FeedSupplierId = request.FeedSupplierId, PricePerUnit = request.PricePerUnit, UnitWeightKg = request.UnitWeightKg, EffectiveFrom = request.EffectiveFrom, EffectiveTo = request.EffectiveTo, Notes = Normalize(request.Notes) };
        db.FeedSupplierPrices.Add(price); await db.SaveChangesAsync(ct);
        return Ok(new { price.Id, price.FeedProductId, price.FeedSupplierId, price.PricePerUnit, price.UnitWeightKg, price.EffectiveFrom, price.EffectiveTo, price.Notes });
    }

    [HttpPost("feed/stock/adjustments")]
    public async Task<IActionResult> AdjustStock(StockAdjustmentRequest request, CancellationToken ct)
    {
        if (!await db.FeedProducts.AnyAsync(x => x.Id == request.FeedProductId, ct)) return NotFound("Feed product was not found.");
        if (request.QuantityKg <= 0) return BadRequest("Adjustment quantity must be greater than zero.");
        if (!Enum.TryParse<FeedStockTransactionType>(request.TransactionType, true, out var type) ||
            type is not (FeedStockTransactionType.AdjustmentIn or FeedStockTransactionType.AdjustmentOut or FeedStockTransactionType.Damaged or FeedStockTransactionType.Expired or FeedStockTransactionType.Returned)) return BadRequest("Unsupported stock adjustment type.");
        if (request.FeedPurchaseId.HasValue && !await db.FeedPurchases.AnyAsync(x => x.Id == request.FeedPurchaseId.Value && x.FeedProductId == request.FeedProductId, ct)) return BadRequest("Purchase lot does not match feed product.");
        var transaction = new FeedStockTransaction { FeedProductId = request.FeedProductId, FeedPurchaseId = request.FeedPurchaseId, ProductionGroupId = request.ProductionGroupId, TransactionType = type, TransactionDate = request.TransactionDate, QuantityKg = request.QuantityKg, UnitCost = request.UnitCost, Reference = Normalize(request.Reference), Reason = Normalize(request.Reason) };
        db.FeedStockTransactions.Add(transaction); await db.SaveChangesAsync(ct);
        return Ok(new { transaction.Id, transaction.FeedProductId, transaction.FeedPurchaseId, TransactionType = transaction.TransactionType.ToString(), transaction.TransactionDate, transaction.QuantityKg, transaction.Reason });
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static T? ParseEnum<T>(string? value) where T : struct, Enum =>
        string.IsNullOrWhiteSpace(value) ? null : Enum.TryParse<T>(value, true, out var parsed) && Enum.IsDefined(parsed) ? parsed : throw new ArgumentException($"Invalid {typeof(T).Name}.");

    public sealed record CreateBatchRequest(string Name, string LivestockType, DateOnly StartDate, string? Notes);
    public sealed record UpdateBatchRequest(string Name, string LivestockType, DateOnly StartDate, string? Notes);
    public sealed record CreateGroupRequest(Guid BatchId, string Name, string Purpose, DateOnly StartDate, string? Notes);
    public sealed record AddBatchMembersRequest(List<Guid> LivestockIds, DateOnly JoinedOn, string? Notes);
    public sealed record AddGroupMemberRequest(Guid LivestockId, DateOnly JoinedOn, string? Notes);
    public sealed record TransferGroupMemberRequest(Guid TargetGroupId, DateOnly TransferDate, string? Notes);
    public sealed record FeedProductRequest(string Name, string? Brand, string? Description, decimal DefaultUnitWeightKg);
    public sealed record FeedSupplierRequest(string Name, string? ContactPerson, string? PhoneNumber, string? Email, string? Address, string? Notes);
    public sealed record CreateFeedPurchaseRequest(Guid FeedProductId, Guid FeedSupplierId, Guid? BatchId, Guid? ProductionGroupId, string? ProductionStage, string PurchaseReference, DateOnly PurchaseDate, decimal QuantityPurchasedKg, decimal PackageCount, decimal UnitWeightKg, decimal PricePerPackage, decimal DiscountAmount, decimal DeliveryCost, string? Notes);
    public sealed record CreateFeedConsumptionRequest(Guid FeedProductId, Guid FeedPurchaseId, Guid ProductionGroupId, Guid? LivestockId, Guid? StageHistoryId, DateOnly ConsumptionDate, decimal QuantityKg, string? RecordedBy, string? Notes);
    public sealed record CreateGroupExpenseRequest(string Category, string Description, decimal Amount, DateOnly ExpenseDate, string? Reference, string? Notes);
    public sealed record CreateGroupValuationRequest(DateOnly ValuationDate, decimal? AverageWeightKg, decimal? ExpectedPricePerKg, decimal EstimatedMarketValue, decimal AccumulatedCost, string? Notes);
    public sealed record CreateStageRequest(Guid LivestockId, string Stage, DateOnly StartedOn, string? Notes);
    public sealed record CreateSupplierPriceRequest(Guid FeedProductId, Guid FeedSupplierId, decimal PricePerUnit, decimal UnitWeightKg, DateOnly EffectiveFrom, DateOnly? EffectiveTo, string? Notes);
    public sealed record StockAdjustmentRequest(Guid FeedProductId, Guid? FeedPurchaseId, Guid? ProductionGroupId, string TransactionType, DateOnly TransactionDate, decimal QuantityKg, decimal? UnitCost, string? Reference, string? Reason);
}
