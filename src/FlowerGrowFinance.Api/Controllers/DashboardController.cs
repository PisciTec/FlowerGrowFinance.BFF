using FlowerGrowFinance.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FlowerGrowFinance.Api.Controllers;

/// <summary>
/// Retorna as métricas calculadas do Dashboard para um período (mês/ano).
/// GET /api/dashboard?year=2026&month=6
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController(DashboardMetricsService dashboardService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMetrics(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var targetYear = year ?? DateTime.UtcNow.Year;
        var targetMonth = month ?? DateTime.UtcNow.Month;

        var metrics = await dashboardService.GetMetricsAsync(userId, targetYear, targetMonth, cancellationToken);
        return Ok(metrics);
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));
}
