using FlowerGrowFinance.Domain.Entities;

namespace FlowerGrowFinance.Application.Interfaces;

/// <summary>
/// Repositório de perfis de usuário.
/// </summary>
public interface IProfileRepository
{
    Task<Profile?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Profile> AddAsync(Profile profile, CancellationToken cancellationToken = default);
    Task<Profile> UpdateAsync(Profile profile, CancellationToken cancellationToken = default);
}
