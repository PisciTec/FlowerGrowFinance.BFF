using FlowerGrowFinance.Domain.Entities;

namespace FlowerGrowFinance.Application.Interfaces;

/// <summary>
/// Repositório de fontes de renda do usuário.
/// </summary>
public interface IIncomeRepository
{
    Task<IEnumerable<Income>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Income>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Income?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<Income> AddAsync(Income income, CancellationToken cancellationToken = default);
    Task<Income> UpdateAsync(Income income, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalExpectedByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
