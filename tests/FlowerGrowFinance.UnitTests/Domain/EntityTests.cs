using FlowerGrowFinance.Domain.Entities;
using FluentAssertions;

namespace FlowerGrowFinance.UnitTests.Domain;

/// <summary>
/// Testes unitários das entidades do domínio.
/// Verifica invariantes e regras de negócio encapsuladas nas entidades.
/// </summary>
public class DebtEntityTests
{
    [Fact]
    [Trait("Category", "Unit")]
    public void Create_WithValidData_CreatesDebt()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var debt = Debt.Create(userId, "Cartão Nubank", 1450m, new DateOnly(2026, 6, 14),
            isNegotiable: true, isRecurring: true, category: "Cartão de Crédito");

        // Assert
        debt.Id.Should().NotBeEmpty();
        debt.UserId.Should().Be(userId);
        debt.Name.Should().Be("Cartão Nubank");
        debt.Amount.Should().Be(1450m);
        debt.IsRecurring.Should().BeTrue();
        debt.IsNegotiable.Should().BeTrue();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyName_ThrowsArgumentException(string? name)
    {
        var action = () => Debt.Create(Guid.NewGuid(), name!, 100m, new DateOnly(2026, 6, 1));
        action.Should().Throw<ArgumentException>();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(0)]
    [InlineData(-100)]
    public void Create_WithNonPositiveAmount_ThrowsArgumentException(decimal amount)
    {
        var action = () => Debt.Create(Guid.NewGuid(), "Test", amount, new DateOnly(2026, 6, 1));
        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void Update_WithValidData_UpdatesFields()
    {
        var debt = Debt.Create(Guid.NewGuid(), "Original", 100m, new DateOnly(2026, 6, 1));
        var beforeUpdate = debt.UpdatedAt;

        debt.Update("Updated Name", 200m, new DateOnly(2026, 7, 1), true, false, "Nova Categoria", null);

        debt.Name.Should().Be("Updated Name");
        debt.Amount.Should().Be(200m);
        debt.IsNegotiable.Should().BeTrue();
        debt.IsRecurring.Should().BeFalse();
    }
}

public class DebtPaymentEntityTests
{
    [Fact]
    [Trait("Category", "Unit")]
    public void Create_DefaultState_IsNotPaid()
    {
        var payment = DebtPayment.Create(Guid.NewGuid(), Guid.NewGuid(), 2026, 6);
        payment.IsPaid.Should().BeFalse();
        payment.PaidAt.Should().BeNull();
        payment.AmountPaid.Should().BeNull();
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void MarkAsPaid_WithValidAmount_SetsPaidAt()
    {
        var payment = DebtPayment.Create(Guid.NewGuid(), Guid.NewGuid(), 2026, 6);
        payment.MarkAsPaid(99.90m);

        payment.IsPaid.Should().BeTrue();
        payment.PaidAt.Should().NotBeNull();
        payment.AmountPaid.Should().Be(99.90m);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void MarkAsUnpaid_AfterPaying_ClearsPaymentData()
    {
        var payment = DebtPayment.Create(Guid.NewGuid(), Guid.NewGuid(), 2026, 6);
        payment.MarkAsPaid(100m);
        payment.MarkAsUnpaid();

        payment.IsPaid.Should().BeFalse();
        payment.PaidAt.Should().BeNull();
        payment.AmountPaid.Should().BeNull();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(0)]
    [InlineData(-50)]
    public void MarkAsPaid_WithNonPositiveAmount_ThrowsArgumentException(decimal amount)
    {
        var payment = DebtPayment.Create(Guid.NewGuid(), Guid.NewGuid(), 2026, 6);
        var action = () => payment.MarkAsPaid(amount);
        action.Should().Throw<ArgumentException>();
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(0)]
    [InlineData(13)]
    public void Create_WithInvalidMonth_ThrowsArgumentException(int month)
    {
        var action = () => DebtPayment.Create(Guid.NewGuid(), Guid.NewGuid(), 2026, month);
        action.Should().Throw<ArgumentException>();
    }
}
