using FlowerGrowFinance.Domain.Entities;

namespace FlowerGrowFinance.Application.Interfaces;

/// <summary>
/// Repositório de dívidas — define o contrato de acesso a dados.
/// Implementado na camada Infrastructure.
/// Cada chamada usa uma nova sessão de banco (DbContext Scoped).
/// </summary>
public interface IDebtRepository
{
    Task<IEnumerable<Debt>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Debt>> GetByUserIdAndPeriodAsync(Guid userId, int year, int month, CancellationToken cancellationToken = default);
    Task<Debt?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<Debt> AddAsync(Debt debt, CancellationToken cancellationToken = default);
    Task<Debt> UpdateAsync(Debt debt, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
}
