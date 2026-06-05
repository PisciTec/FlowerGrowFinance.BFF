using FlowerGrowFinance.Application.DTOs;
using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FlowerGrowFinance.Api.Controllers;

/// <summary>
/// Gerencia o toggle paid/unpaid de dívidas por período.
/// PUT /api/debts/{debtId}/payments/{year}/{month}
/// GET /api/debts/{debtId}/payments — lista todos os pagamentos de uma dívida
/// </summary>
[ApiController]
[Route("api/debts/{debtId:guid}/payments")]
[Authorize]
public class DebtPaymentsController(IDebtPaymentRepository paymentRepository) : ControllerBase
{
    // GET /api/debts/{debtId}/payments
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DebtPaymentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPayments(Guid debtId, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var payments = await paymentRepository.GetByUserAndPeriodAsync(userId,
            DateTime.UtcNow.Year, DateTime.UtcNow.Month, cancellationToken);

        return Ok(payments.Where(p => p.DebtId == debtId).Select(MapToResponse));
    }

    // PUT /api/debts/{debtId}/payments/{year}/{month}
    [HttpPut("{year:int}/{month:int}")]
    [ProducesResponseType(typeof(DebtPaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> TogglePayment(
        Guid debtId,
        int year,
        int month,
        [FromBody] TogglePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        var existing = await paymentRepository.GetByDebtAndPeriodAsync(debtId, year, month, cancellationToken);

        DebtPayment payment;
        if (existing is null)
        {
            payment = DebtPayment.Create(debtId, userId, year, month);
        }
        else
        {
            payment = existing;
        }

        if (request.Paid)
            payment.MarkAsPaid(request.AmountPaid);
        else
            payment.MarkAsUnpaid();

        var result = await paymentRepository.UpsertAsync(payment, cancellationToken);
        return Ok(MapToResponse(result));
    }

    private static DebtPaymentResponse MapToResponse(DebtPayment p) => new(
        p.Id, p.DebtId, p.PeriodYear, p.PeriodMonth, p.IsPaid, p.PaidAt, p.AmountPaid);

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));
}
