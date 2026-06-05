namespace FlowerGrowFinance.Domain.Entities;

/// <summary>
/// Representa uma dívida/obrigação financeira do usuário.
/// Cada dívida pode ser recorrente (mensal) ou pontual.
/// </summary>
public class Debt
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public DateOnly DueDate { get; private set; }
    public bool IsNegotiable { get; private set; }
    public bool IsRecurring { get; private set; }
    public string? Category { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation
    public IReadOnlyCollection<DebtPayment> Payments { get; private set; } = [];

    private Debt() { } // EF Core

    public static Debt Create(
        Guid userId,
        string name,
        decimal amount,
        DateOnly dueDate,
        bool isNegotiable = false,
        bool isRecurring = false,
        string? category = null,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Debt name cannot be empty.", nameof(name));

        if (amount <= 0)
            throw new ArgumentException("Debt amount must be positive.", nameof(amount));

        return new Debt
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            Amount = amount,
            DueDate = dueDate,
            IsNegotiable = isNegotiable,
            IsRecurring = isRecurring,
            Category = category?.Trim(),
            Notes = notes?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string name,
        decimal amount,
        DateOnly dueDate,
        bool isNegotiable,
        bool isRecurring,
        string? category,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Debt name cannot be empty.", nameof(name));

        if (amount <= 0)
            throw new ArgumentException("Debt amount must be positive.", nameof(amount));

        Name = name.Trim();
        Amount = amount;
        DueDate = dueDate;
        IsNegotiable = isNegotiable;
        IsRecurring = isRecurring;
        Category = category?.Trim();
        Notes = notes?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}
