using FlowerGrowFinance.Application.Services;
using FluentAssertions;

namespace FlowerGrowFinance.UnitTests.Application.Services;

/// <summary>
/// Testes unitários do BusinessDayService.
/// Verifica a lógica do N-ésimo dia útil do mês com feriados brasileiros.
/// </summary>
public class BusinessDayServiceTests
{
    private readonly BusinessDayService _sut = new();

    [Fact]
    [Trait("Category", "Unit")]
    public void GetNthBusinessDay_FirstBusinessDayOfJune2026_ReturnsMonday()
    {
        // Junho 2026: 1 = Segunda (dia útil)
        var result = _sut.GetNthBusinessDay(2026, 6, 1);
        result.Should().Be(new DateOnly(2026, 6, 1));
        result.DayOfWeek.Should().Be(DayOfWeek.Monday);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void GetNthBusinessDay_FifthBusinessDayOfJanuary2026_SkipsNewYear()
    {
        // Janeiro 2026: dia 1 é feriado (Confraternização)
        // Dias úteis: 2(Sex), 5(Seg), 6(Ter), 7(Qua), 8(Qui) → 5º dia útil = dia 8
        var result = _sut.GetNthBusinessDay(2026, 1, 5);
        result.Should().Be(new DateOnly(2026, 1, 8));
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(2026, 12, 25)] // Natal — feriado fixo
    [InlineData(2026, 11, 2)]  // Finados — feriado fixo
    [InlineData(2026, 9, 7)]   // Independência — feriado fixo
    public void IsBusinessDay_OnFixedHoliday_ReturnsFalse(int year, int month, int day)
    {
        var date = new DateOnly(year, month, day);
        _sut.IsBusinessDay(date).Should().BeFalse();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(2026, 6, 6)]  // Sábado
    [InlineData(2026, 6, 7)]  // Domingo
    public void IsBusinessDay_OnWeekend_ReturnsFalse(int year, int month, int day)
    {
        var date = new DateOnly(year, month, day);
        _sut.IsBusinessDay(date).Should().BeFalse();
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void GetNthBusinessDay_WithInvalidDay_ThrowsArgumentException()
    {
        var action = () => _sut.GetNthBusinessDay(2026, 6, 0);
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void GetNextPaymentDate_WithFixedDate_ReturnsCorrectDate()
    {
        var result = _sut.GetNextPaymentDate("fixed_date", 15, 2026, 6);
        result.Should().Be(new DateOnly(2026, 6, 15));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void GetNextPaymentDate_WithBusinessDay_ReturnsNthBusinessDay()
    {
        var result = _sut.GetNextPaymentDate("business_day", 5, 2026, 6);
        result.Should().Be(_sut.GetNthBusinessDay(2026, 6, 5));
    }
}
