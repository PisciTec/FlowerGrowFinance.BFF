namespace FlowerGrowFinance.Domain.Entities;

/// <summary>
/// Tipo de cálculo da data de pagamento de renda.
/// FixedDate: dia fixo do mês (ex: todo dia 5)
/// BusinessDay: N-ésimo dia útil do mês (ex: 5º dia útil)
/// </summary>
public enum PaymentDateType
{
    FixedDate,
    BusinessDay
}
