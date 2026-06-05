using FlowerGrowFinance.Application.DTOs;
using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FlowerGrowFinance.Api.Controllers;

/// <summary>
/// CRUD de dívidas do usuário autenticado.
/// Todas as operações respeitam RLS — userId extraído do JWT.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DebtsController(IDebtRepository debtRepository) : ControllerBase
{
    // GET /api/debts?year=2026&month=6
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DebtResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDebts(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        IEnumerable<Debt> debts;
        if (year.HasValue && month.HasValue)
            debts = await debtRepository.GetByUserIdAndPeriodAsync(userId, year.Value, month.Value, cancellationToken);
        else
            debts = await debtRepository.GetByUserIdAsync(userId, cancellationToken);

        return Ok(debts.Select(MapToResponse));
    }

    // GET /api/debts/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DebtResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDebt(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var debt = await debtRepository.GetByIdAsync(id, userId, cancellationToken);

        return debt is null ? NotFound() : Ok(MapToResponse(debt));
    }

    // POST /api/debts
    [HttpPost]
    [ProducesResponseType(typeof(DebtResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateDebt([FromBody] CreateDebtRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var debt = Debt.Create(
            userId,
            request.Name,
            request.Amount,
            request.DueDate,
            request.IsNegotiable,
            request.IsRecurring,
            request.Category,
            request.Notes);

        var created = await debtRepository.AddAsync(debt, cancellationToken);
        return CreatedAtAction(nameof(GetDebt), new { id = created.Id }, MapToResponse(created));
    }

    // PUT /api/debts/{id}
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(DebtResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDebt(Guid id, [FromBody] UpdateDebtRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var debt = await debtRepository.GetByIdAsync(id, userId, cancellationToken);

        if (debt is null) return NotFound();

        debt.Update(request.Name, request.Amount, request.DueDate,
            request.IsNegotiable, request.IsRecurring, request.Category, request.Notes);

        var updated = await debtRepository.UpdateAsync(debt, cancellationToken);
        return Ok(MapToResponse(updated));
    }

    // DELETE /api/debts/{id}
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteDebt(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        try
        {
            await debtRepository.DeleteAsync(id, userId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private static DebtResponse MapToResponse(Debt d) => new(
        d.Id, d.Name, d.Amount, d.DueDate,
        d.IsNegotiable, d.IsRecurring, d.Category, d.Notes,
        d.CreatedAt, d.UpdatedAt);

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));
}
