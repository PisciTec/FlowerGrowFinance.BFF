using FlowerGrowFinance.Application.DTOs;
using FlowerGrowFinance.Application.Interfaces;

namespace FlowerGrowFinance.Application.Services;

/// <summary>
/// Calcula as métricas do Dashboard para um período (mês/ano).
/// 
/// Fórmulas:
/// - DPP: SUM(amount_paid) onde paid_at IS NOT NULL e período = mês selecionado
/// - RecurringCardDebts: SUM(debts.amount) onde is_recurring = true e due_date no período
/// - ExpectedSpending: SUM(debts.amount) onde due_date no mês selecionado
/// - ExpectedIncome: SUM(incomes.expected_amount) onde is_active = true
/// - BalanceForecast: ExpectedIncome − ExpectedSpending
/// </summary>
public class DashboardMetricsService(
    IDebtRepository debtRepository,
    IDebtPaymentRepository debtPaymentRepository,
    IIncomeRepository incomeRepository)
{
    public async Task<DashboardMetricsResponse> GetMetricsAsync(
        Guid userId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        // Executa as 3 queries em paralelo para máxima eficiência
        var debtsTask = debtRepository.GetByUserIdAndPeriodAsync(userId, year, month, cancellationToken);
        var dppTask = debtPaymentRepository.GetTotalPaidByUserAndPeriodAsync(userId, year, month, cancellationToken);
        var incomeTask = incomeRepository.GetTotalExpectedByUserIdAsync(userId, cancellationToken);

        await Task.WhenAll(debtsTask, dppTask, incomeTask);

        var debts = await debtsTask;
        var dpp = await dppTask;
        var expectedIncome = await incomeTask;

        var debtList = debts.ToList();

        var recurringCardDebts = debtList
            .Where(d => d.IsRecurring)
            .Sum(d => d.Amount);

        var expectedSpending = debtList.Sum(d => d.Amount);
        var balanceForecast = expectedIncome - expectedSpending;

        return new DashboardMetricsResponse(
            Period: new PeriodDto(year, month),
            Dpp: dpp,
            RecurringCardDebts: recurringCardDebts,
            ExpectedSpending: expectedSpending,
            ExpectedIncome: expectedIncome,
            BalanceForecast: balanceForecast
        );
    }
}
