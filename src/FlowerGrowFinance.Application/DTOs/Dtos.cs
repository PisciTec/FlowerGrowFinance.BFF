namespace FlowerGrowFinance.Application.DTOs;

// ── Dashboard ──────────────────────────────────────────────────────────

public record DashboardMetricsResponse(
    PeriodDto Period,
    decimal Dpp,
    decimal RecurringCardDebts,
    decimal ExpectedSpending,
    decimal ExpectedIncome,
    decimal BalanceForecast
);

public record PeriodDto(int Year, int Month);

// ── Debts ──────────────────────────────────────────────────────────────

public record DebtResponse(
    Guid Id,
    string Name,
    decimal Amount,
    DateOnly DueDate,
    bool IsNegotiable,
    bool IsRecurring,
    string? Category,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateDebtRequest(
    string Name,
    decimal Amount,
    DateOnly DueDate,
    bool IsNegotiable,
    bool IsRecurring,
    string? Category,
    string? Notes
);

public record UpdateDebtRequest(
    string Name,
    decimal Amount,
    DateOnly DueDate,
    bool IsNegotiable,
    bool IsRecurring,
    string? Category,
    string? Notes
);

// ── Debt Payments ──────────────────────────────────────────────────────

public record DebtPaymentResponse(
    Guid Id,
    Guid DebtId,
    int PeriodYear,
    int PeriodMonth,
    bool IsPaid,
    DateTime? PaidAt,
    decimal? AmountPaid
);

public record TogglePaymentRequest(
    bool Paid,
    decimal AmountPaid
);

// ── Incomes ────────────────────────────────────────────────────────────

public record IncomeResponse(
    Guid Id,
    string Name,
    decimal ExpectedAmount,
    string PaymentDateType,
    int PaymentDay,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateIncomeRequest(
    string Name,
    decimal ExpectedAmount,
    string PaymentDateType,
    int PaymentDay,
    bool IsActive = true
);

public record UpdateIncomeRequest(
    string Name,
    decimal ExpectedAmount,
    string PaymentDateType,
    int PaymentDay,
    bool IsActive
);

// ── Profiles ───────────────────────────────────────────────────────────

public record ProfileResponse(
    Guid Id,
    string? FullName,
    string Currency,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record UpdateProfileRequest(
    string? FullName,
    string Currency = "BRL"
);
