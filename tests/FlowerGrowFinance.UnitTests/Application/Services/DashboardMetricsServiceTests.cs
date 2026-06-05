using FlowerGrowFinance.Application.DTOs;
using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Application.Services;
using FluentAssertions;
using NSubstitute;

namespace FlowerGrowFinance.UnitTests.Application.Services;

/// <summary>
/// Testes unitários do DashboardMetricsService.
/// Todas as dependências são mockadas — sem I/O real.
/// Segue padrão AAA: Arrange / Act / Assert.
/// </summary>
public class DashboardMetricsServiceTests
{
    private readonly IDebtRepository _debtRepo = Substitute.For<IDebtRepository>();
    private readonly IDebtPaymentRepository _paymentRepo = Substitute.For<IDebtPaymentRepository>();
    private readonly IIncomeRepository _incomeRepo = Substitute.For<IIncomeRepository>();
    private readonly DashboardMetricsService _sut;

    public DashboardMetricsServiceTests()
    {
        _sut = new DashboardMetricsService(_debtRepo, _paymentRepo, _incomeRepo);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetMetrics_WithNoDebtsOrIncomes_ReturnsZeroMetrics()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _debtRepo.GetByUserIdAndPeriodAsync(userId, 2026, 6, Arg.Any<CancellationToken>())
            .Returns([]);
        _paymentRepo.GetTotalPaidByUserAndPeriodAsync(userId, 2026, 6, Arg.Any<CancellationToken>())
            .Returns(0m);
        _incomeRepo.GetTotalExpectedByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(0m);

        // Act
        var result = await _sut.GetMetricsAsync(userId, 2026, 6);

        // Assert
        result.Dpp.Should().Be(0);
        result.ExpectedSpending.Should().Be(0);
        result.ExpectedIncome.Should().Be(0);
        result.BalanceForecast.Should().Be(0);
        result.Period.Year.Should().Be(2026);
        result.Period.Month.Should().Be(6);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetMetrics_WithDebtsAndIncomes_CalculatesCorrectForecast()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var debts = new[]
        {
            CreateDebt(userId, 1800m, isRecurring: true),  // Aluguel
            CreateDebt(userId, 99.90m, isRecurring: true), // Internet
            CreateDebt(userId, 650m, isRecurring: false),  // Empréstimo
        };

        _debtRepo.GetByUserIdAndPeriodAsync(userId, 2026, 6, Arg.Any<CancellationToken>())
            .Returns(debts);
        _paymentRepo.GetTotalPaidByUserAndPeriodAsync(userId, 2026, 6, Arg.Any<CancellationToken>())
            .Returns(99.90m); // Internet paga
        _incomeRepo.GetTotalExpectedByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(5700m); // Salário + Freelance

        // Act
        var result = await _sut.GetMetricsAsync(userId, 2026, 6);

        // Assert
        result.Dpp.Should().Be(99.90m);
        result.ExpectedSpending.Should().Be(2549.90m); // 1800 + 99.90 + 650
        result.RecurringCardDebts.Should().Be(1899.90m); // 1800 + 99.90
        result.ExpectedIncome.Should().Be(5700m);
        result.BalanceForecast.Should().Be(3150.10m); // 5700 - 2549.90
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetMetrics_WithNegativeBalance_ReturnNegativeForecast()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var debts = new[] { CreateDebt(userId, 6000m, isRecurring: false) };

        _debtRepo.GetByUserIdAndPeriodAsync(userId, 2026, 6, Arg.Any<CancellationToken>())
            .Returns(debts);
        _paymentRepo.GetTotalPaidByUserAndPeriodAsync(userId, 2026, 6, Arg.Any<CancellationToken>())
            .Returns(0m);
        _incomeRepo.GetTotalExpectedByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(4500m);

        // Act
        var result = await _sut.GetMetricsAsync(userId, 2026, 6);

        // Assert
        result.BalanceForecast.Should().BeNegative();
        result.BalanceForecast.Should().Be(-1500m);
    }

    // Helpers
    private static FlowerGrowFinance.Domain.Entities.Debt CreateDebt(Guid userId, decimal amount, bool isRecurring)
    {
        return FlowerGrowFinance.Domain.Entities.Debt.Create(
            userId, "Test Debt", amount,
            new DateOnly(2026, 6, 15),
            isNegotiable: false,
            isRecurring: isRecurring);
    }
}
