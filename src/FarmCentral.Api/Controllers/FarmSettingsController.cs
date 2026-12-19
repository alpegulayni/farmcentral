using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/farm-settings")]
public sealed class FarmSettingsController(IFarmCentralDbContext db) : ControllerBase
{
    private const string TargetMarginKey = "LivestockPricing.TargetProfitMargin";

    [HttpGet("livestock-pricing")]
    public async Task<IActionResult> GetLivestockPricing(CancellationToken ct)
    {
        var setting = await db.FarmSettings.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Key == TargetMarginKey, ct);
        return Ok(new { targetProfitMargin = setting is null ? (decimal?)null : decimal.Parse(setting.Value, System.Globalization.CultureInfo.InvariantCulture) });
    }

    [HttpPut("livestock-pricing")]
    public async Task<IActionResult> SaveLivestockPricing(SaveLivestockPricingSettingsRequest request, CancellationToken ct)
    {
        if (request.TargetProfitMargin is < 0 or >= 100)
            return BadRequest("Target profit margin must be greater than or equal to 0 and less than 100.");

        var setting = await db.FarmSettings.FirstOrDefaultAsync(x => x.Key == TargetMarginKey, ct);
        if (request.TargetProfitMargin is null)
        {
            if (setting is not null) db.FarmSettings.Remove(setting);
        }
        else if (setting is null)
        {
            db.FarmSettings.Add(new FarmSetting { Key = TargetMarginKey, Value = request.TargetProfitMargin.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) });
        }
        else
        {
            setting.Value = request.TargetProfitMargin.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            setting.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await db.SaveChangesAsync(ct);
        return Ok(new { targetProfitMargin = request.TargetProfitMargin });
    }
}

public sealed record SaveLivestockPricingSettingsRequest(decimal? TargetProfitMargin);
