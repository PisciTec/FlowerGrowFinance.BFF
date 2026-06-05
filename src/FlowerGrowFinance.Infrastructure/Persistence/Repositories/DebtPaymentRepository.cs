using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using FlowerGrowFinance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlowerGrowFinance.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repositório de pagamentos de dívidas.
/// Usa Upsert (ExecuteUpdate ou Add) para garantir idempotência no toggle paid/unpaid.
/// </summary>
public class DebtPaymentRepository(AppDbContext context) : IDebtPaymentRepository
{
    public async Task<IEnumerable<DebtPayment>> GetByUserAndPeriodAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
    {
        return await context.DebtPayments
            .Where(p => p.UserId == userId && p.PeriodYear == year && p.PeriodMonth == month)
            .Include(p => p.Debt)
            .ToListAsync(cancellationToken);
    }

    public async Task<DebtPayment?> GetByDebtAndPeriodAsync(
        Guid debtId, int year, int month, CancellationToken cancellationToken = default)
    {
        return await context.DebtPayments
            .FirstOrDefaultAsync(p =>
                p.DebtId == debtId &&
                p.PeriodYear == year &&
                p.PeriodMonth == month, cancellationToken);
    }

    public async Task<DebtPayment> UpsertAsync(DebtPayment payment, CancellationToken cancellationToken = default)
    {
        var existing = await GetByDebtAndPeriodAsync(
            payment.DebtId, payment.PeriodYear, payment.PeriodMonth, cancellationToken);

        if (existing is null)
        {
            context.DebtPayments.Add(payment);
        }
        else
        {
            context.Entry(existing).CurrentValues.SetValues(payment);
        }

        await context.SaveChangesAsync(cancellationToken);
        return existing ?? payment;
    }

    public async Task<decimal> GetTotalPaidByUserAndPeriodAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
    {
        return await context.DebtPayments
            .Where(p =>
                p.UserId == userId &&
                p.PeriodYear == year &&
                p.PeriodMonth == month &&
                p.PaidAt != null)
            .SumAsync(p => p.AmountPaid ?? 0, cancellationToken);
    }
}
