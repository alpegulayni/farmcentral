using System.Text.Json;
using FarmCentral.Domain.Entities;
using FarmCentral.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock-income-calculations")]
public sealed class LivestockIncomeCalculationsController(FarmCentralDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var rows = await db.LivestockIncomeCalculations.AsNoTracking()
            .OrderByDescending(x => x.CalculatedAt)
            .Select(x => new { x.Id, x.Name, x.Description, x.CalculatedAt, x.SalesCount,
                x.AnimalCount, x.Revenue, x.Costs, x.NetIncome, x.SelectedSaleIdsJson })
            .ToListAsync(ct);

        return Ok(rows.Select(x => new
        {
            x.Id, x.Name, x.Description, x.CalculatedAt, x.SalesCount,
            x.AnimalCount, x.Revenue, x.Costs, x.NetIncome,
            SelectedSaleIds = JsonSerializer.Deserialize<List<Guid>>(x.SelectedSaleIdsJson) ?? []
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var row = await db.LivestockIncomeCalculations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row is null) return NotFound();
        return Ok(new { row.Id, row.Name, row.Description, row.CalculatedAt, row.SalesCount,
            row.AnimalCount, row.Revenue, row.Costs, row.NetIncome,
            SelectedSaleIds = JsonSerializer.Deserialize<List<Guid>>(row.SelectedSaleIdsJson) ?? [] });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateLivestockIncomeCalculationRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Calculation name is required.");
        if (request.Name.Trim().Length > 120) return BadRequest("Calculation name cannot exceed 120 characters.");
        if (request.Description?.Length > 500) return BadRequest("Description cannot exceed 500 characters.");
        if (request.SalesCount <= 0 || request.AnimalCount <= 0) return BadRequest("At least one sale and one animal are required.");
        if (request.Revenue < 0 || request.Costs < 0) return BadRequest("Revenue and costs cannot be negative.");
        if (request.SelectedSaleIds is null || request.SelectedSaleIds.Count == 0) return BadRequest("At least one source sale is required.");

        var row = new LivestockIncomeCalculation
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            SalesCount = request.SalesCount, AnimalCount = request.AnimalCount,
            Revenue = request.Revenue, Costs = request.Costs, NetIncome = request.Revenue - request.Costs,
            SelectedSaleIdsJson = JsonSerializer.Serialize(request.SelectedSaleIds.Distinct())
        };
        db.LivestockIncomeCalculations.Add(row);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = row.Id }, new { row.Id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, CreateLivestockIncomeCalculationRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Calculation name is required.");
        if (request.Name.Trim().Length > 120) return BadRequest("Calculation name cannot exceed 120 characters.");
        if (request.Description?.Length > 500) return BadRequest("Description cannot exceed 500 characters.");
        if (request.SalesCount <= 0 || request.AnimalCount <= 0) return BadRequest("At least one sale and one animal are required.");
        if (request.Revenue < 0 || request.Costs < 0) return BadRequest("Revenue and costs cannot be negative.");
        if (request.SelectedSaleIds is null || request.SelectedSaleIds.Count == 0) return BadRequest("At least one source sale is required.");

        var row = await db.LivestockIncomeCalculations.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row is null) return NotFound();

        row.Name = request.Name.Trim();
        row.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        row.SalesCount = request.SalesCount;
        row.AnimalCount = request.AnimalCount;
        row.Revenue = request.Revenue;
        row.Costs = request.Costs;
        row.NetIncome = request.Revenue - request.Costs;
        row.SelectedSaleIdsJson = JsonSerializer.Serialize(request.SelectedSaleIds.Distinct());
        row.CalculatedAt = DateTimeOffset.UtcNow;
        row.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);
        return Ok(new { row.Id });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var row = await db.LivestockIncomeCalculations.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row is null) return NotFound();
        db.LivestockIncomeCalculations.Remove(row);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}

public sealed record CreateLivestockIncomeCalculationRequest(
    string Name, string? Description, int SalesCount, int AnimalCount,
    decimal Revenue, decimal Costs, List<Guid> SelectedSaleIds);