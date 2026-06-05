namespace FlowerGrowFinance.Domain.Entities;

/// <summary>
/// Fonte de renda do usuário.
/// Suporta pagamento em dia fixo ou N-ésimo dia útil do mês.
/// </summary>
public class Income
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal ExpectedAmount { get; private set; }
    public PaymentDateType PaymentDateType { get; private set; }
    public int PaymentDay { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Income() { } // EF Core

    public static Income Create(
        Guid userId,
        string name,
        decimal expectedAmount,
        PaymentDateType paymentDateType,
        int paymentDay,
        bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Income name cannot be empty.", nameof(name));

        if (expectedAmount <= 0)
            throw new ArgumentException("Expected amount must be positive.", nameof(expectedAmount));

        ValidatePaymentDay(paymentDay, paymentDateType);

        return new Income
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            ExpectedAmount = expectedAmount,
            PaymentDateType = paymentDateType,
            PaymentDay = paymentDay,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string name,
        decimal expectedAmount,
        PaymentDateType paymentDateType,
        int paymentDay,
        bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Income name cannot be empty.", nameof(name));

        if (expectedAmount <= 0)
            throw new ArgumentException("Expected amount must be positive.", nameof(expectedAmount));

        ValidatePaymentDay(paymentDay, paymentDateType);

        Name = name.Trim();
        ExpectedAmount = expectedAmount;
        PaymentDateType = paymentDateType;
        PaymentDay = paymentDay;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void ValidatePaymentDay(int paymentDay, PaymentDateType type)
    {
        var maxDay = type == PaymentDateType.FixedDate ? 31 : 30; // business day limit
        if (paymentDay < 1 || paymentDay > maxDay)
            throw new ArgumentException(
                $"Payment day must be between 1 and {maxDay} for {type}.", nameof(paymentDay));
    }
}
