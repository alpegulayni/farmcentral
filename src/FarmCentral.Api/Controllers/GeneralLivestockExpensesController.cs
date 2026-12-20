using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/general-livestock-expenses")]
public sealed class GeneralLivestockExpensesController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var expenses = await db.GeneralLivestockExpenses.AsNoTracking()
            .OrderByDescending(x => x.ExpenseDate).ToListAsync(ct);
        var ids = expenses.Select(x => x.Id).ToArray();
        var allocated = await db.GeneralLivestockExpenseAllocations.AsNoTracking()
            .Where(x => ids.Contains(x.GeneralLivestockExpenseId))
            .GroupBy(x => x.GeneralLivestockExpenseId)
            .Select(g => new { Id = g.Key, Amount = g.Sum(x => x.AllocatedAmount) }).ToListAsync(ct);
        var totals = allocated.ToDictionary(x => x.Id, x => x.Amount);
        return Ok(expenses.Select(x => new {
            x.Id, livestockType = x.LivestockType.ToString(), x.Category, x.Description, x.Amount,
            x.ExpenseDate, x.SupplierName, x.ReceiptNumber, x.Notes,
            allocatedAmount = totals.GetValueOrDefault(x.Id),
            remainingAmount = x.Amount - totals.GetValueOrDefault(x.Id),
            status = totals.GetValueOrDefault(x.Id) == 0 ? "Pending" : totals.GetValueOrDefault(x.Id) >= x.Amount ? "FullyAllocated" : "PartiallyAllocated"
        }));
    }


    [HttpGet("allocations")]
    public async Task<IActionResult> GetAllAllocations(CancellationToken ct)
    {
        var rows = await (from allocation in db.GeneralLivestockExpenseAllocations.AsNoTracking()
            join expense in db.GeneralLivestockExpenses.AsNoTracking()
                on allocation.GeneralLivestockExpenseId equals expense.Id
            join animal in db.Livestock.AsNoTracking()
                on allocation.LivestockId equals animal.Id
            orderby allocation.AllocatedAt descending
            select new {
                allocation.Id,
                allocation.GeneralLivestockExpenseId,
                allocation.LivestockId,
                livestockName = animal.Name,
                animal.TagNumber,
                livestockType = animal.Type.ToString(),
                expenseLivestockType = expense.LivestockType.ToString(),
                expense.Category,
                expense.Description,
                expense.ExpenseDate,
                expenseAmount = expense.Amount,
                allocatedAmount = allocation.AllocatedAmount,
                allocation.AllocatedAt,
                allocation.AllocationMethod,
                allocation.Notes
            }).ToListAsync(ct);

        return Ok(rows);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateGeneralLivestockExpenseRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<LivestockType>(request.LivestockType, true, out var type) || !Enum.IsDefined(type))
            return BadRequest("Invalid livestock type.");
        if (string.IsNullOrWhiteSpace(request.Category) || string.IsNullOrWhiteSpace(request.Description))
            return BadRequest("Category and description are required.");
        if (request.Amount <= 0) return BadRequest("Amount must be greater than zero.");
        var expense = new GeneralLivestockExpense { LivestockType = type, Category = request.Category.Trim(),
            Description = request.Description.Trim(), Amount = request.Amount, ExpenseDate = request.ExpenseDate,
            SupplierName = Normalize(request.SupplierName), ReceiptNumber = Normalize(request.ReceiptNumber), Notes = Normalize(request.Notes) };
        db.GeneralLivestockExpenses.Add(expense);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetAll), new { id = expense.Id }, new { expense.Id });
    }

    [HttpPost("{id:guid}/allocations")]
    public async Task<IActionResult> Allocate(Guid id, AllocateGeneralExpenseRequest request, CancellationToken ct)
    {
        if (request.Allocations is null || request.Allocations.Count == 0)
            return BadRequest("At least one allocation is required.");
        if (request.Allocations.Any(x => x.Amount <= 0 || x.LivestockId == Guid.Empty))
            return BadRequest("Each allocation requires a livestock record and an amount greater than zero.");
        if (request.Allocations.GroupBy(x => x.LivestockId).Any(g => g.Count() > 1))
            return BadRequest("A livestock record can only appear once per allocation request.");

        var expense = await db.GeneralLivestockExpenses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (expense is null) return NotFound();
        var alreadyAllocated = await db.GeneralLivestockExpenseAllocations
            .Where(x => x.GeneralLivestockExpenseId == id).SumAsync(x => (decimal?)x.AllocatedAmount, ct) ?? 0m;
        var requested = request.Allocations.Sum(x => x.Amount);
        if (requested > expense.Amount - alreadyAllocated)
            return Conflict("Allocations cannot exceed the remaining expense balance.");
        var livestockIds = request.Allocations.Select(x => x.LivestockId).ToArray();
        var matchingCount = await db.Livestock.CountAsync(x => livestockIds.Contains(x.Id) &&
            x.Type == expense.LivestockType && (x.Status == LivestockStatus.Active || x.Status == LivestockStatus.Sold), ct);
        if (matchingCount != livestockIds.Length)
            return BadRequest("Every allocated animal must match the expense livestock type and be active or sold.");

        foreach (var item in request.Allocations)
            db.GeneralLivestockExpenseAllocations.Add(new GeneralLivestockExpenseAllocation {
                GeneralLivestockExpenseId = id, LivestockId = item.LivestockId,
                AllocatedAmount = item.Amount, AllocationMethod = string.Equals(request.AllocationMethod, "Equal", StringComparison.OrdinalIgnoreCase) ? "Equal" : "Manual", Notes = Normalize(item.Notes)
            });
        await db.SaveChangesAsync(ct);
        return Ok(new { allocatedAmount = alreadyAllocated + requested, remainingAmount = expense.Amount - alreadyAllocated - requested });
    }

    [HttpGet("{id:guid}/allocations")]
    public async Task<IActionResult> GetAllocations(Guid id, CancellationToken ct)
    {
        if (!await db.GeneralLivestockExpenses.AnyAsync(x => x.Id == id, ct)) return NotFound();
        var rows = await (from allocation in db.GeneralLivestockExpenseAllocations.AsNoTracking()
            join animal in db.Livestock.AsNoTracking() on allocation.LivestockId equals animal.Id
            where allocation.GeneralLivestockExpenseId == id
            orderby allocation.AllocatedAt descending
            select new { allocation.Id, allocation.LivestockId, animal.TagNumber, animal.Name,
                amount = allocation.AllocatedAmount, allocation.AllocatedAt, allocation.AllocationMethod, allocation.Notes }).ToListAsync(ct);
        return Ok(rows);
    }

    [HttpDelete("{id:guid}/allocations/{allocationId:guid}")]
    public async Task<IActionResult> RemoveAllocation(Guid id, Guid allocationId, CancellationToken ct)
    {
        if (!await db.GeneralLivestockExpenses.AnyAsync(x => x.Id == id, ct))
            return NotFound("General livestock expense was not found.");

        var allocation = await db.GeneralLivestockExpenseAllocations
            .FirstOrDefaultAsync(x => x.Id == allocationId && x.GeneralLivestockExpenseId == id, ct);
        if (allocation is null)
            return NotFound("Allocation was not found for this expense.");

        db.GeneralLivestockExpenseAllocations.Remove(allocation);
        await db.SaveChangesAsync(ct);

        var allocatedAmount = await db.GeneralLivestockExpenseAllocations
            .Where(x => x.GeneralLivestockExpenseId == id)
            .SumAsync(x => (decimal?)x.AllocatedAmount, ct) ?? 0m;
        var expenseAmount = await db.GeneralLivestockExpenses
            .Where(x => x.Id == id)
            .Select(x => x.Amount)
            .SingleAsync(ct);

        return Ok(new { allocatedAmount, remainingAmount = expenseAmount - allocatedAmount });
    }

    [HttpDelete("{id:guid}/allocations")]
    public async Task<IActionResult> RemoveAllAllocations(Guid id, CancellationToken ct)
    {
        var expense = await db.GeneralLivestockExpenses.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (expense is null) return NotFound("General livestock expense was not found.");

        var allocations = await db.GeneralLivestockExpenseAllocations
            .Where(x => x.GeneralLivestockExpenseId == id)
            .ToListAsync(ct);
        if (allocations.Count == 0)
            return Ok(new { removedCount = 0, allocatedAmount = 0m, remainingAmount = expense.Amount });

        var removedCount = allocations.Count;
        db.GeneralLivestockExpenseAllocations.RemoveRange(allocations);
        await db.SaveChangesAsync(ct);

        return Ok(new { removedCount, allocatedAmount = 0m, remainingAmount = expense.Amount });
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record CreateGeneralLivestockExpenseRequest(string LivestockType, string Category, string Description,
    decimal Amount, DateOnly ExpenseDate, string? SupplierName, string? ReceiptNumber, string? Notes);
public sealed record AllocateGeneralExpenseRequest(List<GeneralExpenseAllocationItem> Allocations, string? AllocationMethod = null);
public sealed record GeneralExpenseAllocationItem(Guid LivestockId, decimal Amount, string? Notes);
