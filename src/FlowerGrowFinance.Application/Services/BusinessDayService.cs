namespace FlowerGrowFinance.Application.Services;

/// <summary>
/// Calcula a data de pagamento baseada em dias úteis do mês.
/// Regra: N-ésimo dia útil do mês (segunda a sexta, excluindo feriados nacionais BR).
/// 
/// Corresponde à lógica businessDays.ts do frontend.
/// </summary>
public class BusinessDayService
{
    // Feriados nacionais fixos do Brasil (dia/mês)
    private static readonly HashSet<(int Day, int Month)> FixedHolidays =
    [
        (1, 1),   // Confraternização Universal
        (21, 4),  // Tiradentes
        (1, 5),   // Dia do Trabalho
        (7, 9),   // Independência
        (12, 10), // Nossa Senhora Aparecida
        (2, 11),  // Finados
        (15, 11), // Proclamação da República
        (25, 12), // Natal
    ];

    /// <summary>
    /// Retorna a data do N-ésimo dia útil do mês.
    /// </summary>
    /// <param name="year">Ano</param>
    /// <param name="month">Mês (1-12)</param>
    /// <param name="businessDay">N-ésimo dia útil (ex: 5 = 5º dia útil)</param>
    /// <returns>Data calculada</returns>
    public DateOnly GetNthBusinessDay(int year, int month, int businessDay)
    {
        if (businessDay < 1)
            throw new ArgumentException("Business day must be >= 1.", nameof(businessDay));

        var count = 0;
        var daysInMonth = DateTime.DaysInMonth(year, month);

        for (var day = 1; day <= daysInMonth; day++)
        {
            var date = new DateOnly(year, month, day);
            if (IsBusinessDay(date))
            {
                count++;
                if (count == businessDay)
                    return date;
            }
        }

        // Se não houver dias úteis suficientes, retorna o último dia útil do mês
        for (var day = daysInMonth; day >= 1; day--)
        {
            var date = new DateOnly(year, month, day);
            if (IsBusinessDay(date))
                return date;
        }

        throw new InvalidOperationException($"No business days found in {year}/{month}.");
    }

    /// <summary>
    /// Verifica se uma data é dia útil (segunda a sexta, excluindo feriados).
    /// </summary>
    public bool IsBusinessDay(DateOnly date)
    {
        // Fins de semana
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return false;

        // Feriados fixos
        if (FixedHolidays.Contains((date.Day, date.Month)))
            return false;

        return true;
    }

    /// <summary>
    /// Calcula a próxima data esperada de pagamento dado um tipo e dia.
    /// </summary>
    public DateOnly GetNextPaymentDate(string paymentDateType, int paymentDay, int year, int month)
    {
        return paymentDateType switch
        {
            "fixed_date" => new DateOnly(year, month, Math.Min(paymentDay, DateTime.DaysInMonth(year, month))),
            "business_day" => GetNthBusinessDay(year, month, paymentDay),
            _ => throw new ArgumentException($"Unknown payment date type: {paymentDateType}")
        };
    }
}
