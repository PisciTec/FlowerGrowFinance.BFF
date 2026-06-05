namespace FlowerGrowFinance.Domain.Entities;

/// <summary>
/// Registro de pagamento de uma dívida em um período específico (mês/ano).
/// Permite o histórico de pagamentos mensais para dívidas recorrentes.
/// </summary>
public class DebtPayment
{
    public Guid Id { get; private set; }
    public Guid DebtId { get; private set; }
    public Guid UserId { get; private set; }
    public int PeriodYear { get; private set; }
    public int PeriodMonth { get; private set; }
    public DateTime? PaidAt { get; private set; }
    public decimal? AmountPaid { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation
    public Debt? Debt { get; private set; }

    public bool IsPaid => PaidAt.HasValue;

    private DebtPayment() { } // EF Core

    public static DebtPayment Create(Guid debtId, Guid userId, int year, int month)
    {
        ValidatePeriod(year, month);

        return new DebtPayment
        {
            Id = Guid.NewGuid(),
            DebtId = debtId,
            UserId = userId,
            PeriodYear = year,
            PeriodMonth = month,
            PaidAt = null,
            AmountPaid = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void MarkAsPaid(decimal amountPaid)
    {
        if (amountPaid <= 0)
            throw new ArgumentException("Amount paid must be positive.", nameof(amountPaid));

        PaidAt = DateTime.UtcNow;
        AmountPaid = amountPaid;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsUnpaid()
    {
        PaidAt = null;
        AmountPaid = null;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void ValidatePeriod(int year, int month)
    {
        if (year < 2000 || year > 2100)
            throw new ArgumentException("Year must be between 2000 and 2100.", nameof(year));

        if (month < 1 || month > 12)
            throw new ArgumentException("Month must be between 1 and 12.", nameof(month));
    }
}
