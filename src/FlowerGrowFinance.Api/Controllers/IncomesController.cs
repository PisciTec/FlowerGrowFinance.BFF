using FlowerGrowFinance.Application.DTOs;
using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FlowerGrowFinance.Api.Controllers;

/// <summary>
/// CRUD de fontes de renda do usuário autenticado.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IncomesController(IIncomeRepository incomeRepository) : ControllerBase
{
    // GET /api/incomes
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<IncomeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIncomes(
        [FromQuery] bool activeOnly = false,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        var incomes = activeOnly
            ? await incomeRepository.GetActiveByUserIdAsync(userId, cancellationToken)
            : await incomeRepository.GetByUserIdAsync(userId, cancellationToken);

        return Ok(incomes.Select(MapToResponse));
    }

    // GET /api/incomes/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(IncomeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetIncome(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var income = await incomeRepository.GetByIdAsync(id, userId, cancellationToken);
        return income is null ? NotFound() : Ok(MapToResponse(income));
    }

    // POST /api/incomes
    [HttpPost]
    [ProducesResponseType(typeof(IncomeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateIncome([FromBody] CreateIncomeRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var paymentDateType = ParsePaymentDateType(request.PaymentDateType);

        var income = Income.Create(userId, request.Name, request.ExpectedAmount,
            paymentDateType, request.PaymentDay, request.IsActive);

        var created = await incomeRepository.AddAsync(income, cancellationToken);
        return CreatedAtAction(nameof(GetIncome), new { id = created.Id }, MapToResponse(created));
    }

    // PUT /api/incomes/{id}
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(IncomeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateIncome(Guid id, [FromBody] UpdateIncomeRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var income = await incomeRepository.GetByIdAsync(id, userId, cancellationToken);
        if (income is null) return NotFound();

        var paymentDateType = ParsePaymentDateType(request.PaymentDateType);
        income.Update(request.Name, request.ExpectedAmount, paymentDateType, request.PaymentDay, request.IsActive);

        var updated = await incomeRepository.UpdateAsync(income, cancellationToken);
        return Ok(MapToResponse(updated));
    }

    // DELETE /api/incomes/{id}
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteIncome(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        try
        {
            await incomeRepository.DeleteAsync(id, userId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private static IncomeResponse MapToResponse(Income i) => new(
        i.Id, i.Name, i.ExpectedAmount,
        i.PaymentDateType == PaymentDateType.FixedDate ? "fixed_date" : "business_day",
        i.PaymentDay, i.IsActive, i.CreatedAt, i.UpdatedAt);

    private static PaymentDateType ParsePaymentDateType(string type) =>
        type == "fixed_date" ? PaymentDateType.FixedDate : PaymentDateType.BusinessDay;

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));
}
