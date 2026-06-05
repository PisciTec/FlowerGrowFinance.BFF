using FlowerGrowFinance.Domain.Entities;

namespace FlowerGrowFinance.Application.Interfaces;

/// <summary>
/// Repositório de pagamentos de dívidas por período (mês/ano).
/// Suporta operação de upsert para toggle paid/unpaid.
/// </summary>
public interface IDebtPaymentRepository
{
    Task<IEnumerable<DebtPayment>> GetByUserAndPeriodAsync(Guid userId, int year, int month, CancellationToken cancellationToken = default);
    Task<DebtPayment?> GetByDebtAndPeriodAsync(Guid debtId, int year, int month, CancellationToken cancellationToken = default);
    Task<DebtPayment> UpsertAsync(DebtPayment payment, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalPaidByUserAndPeriodAsync(Guid userId, int year, int month, CancellationToken cancellationToken = default);
}
