using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using FlowerGrowFinance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlowerGrowFinance.Infrastructure.Persistence.Repositories;

public class ProfileRepository(AppDbContext context) : IProfileRepository
{
    public async Task<Profile?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Profiles
            .FirstOrDefaultAsync(p => p.Id == userId, cancellationToken);
    }

    public async Task<Profile> AddAsync(Profile profile, CancellationToken cancellationToken = default)
    {
        context.Profiles.Add(profile);
        await context.SaveChangesAsync(cancellationToken);
        return profile;
    }

    public async Task<Profile> UpdateAsync(Profile profile, CancellationToken cancellationToken = default)
    {
        context.Profiles.Update(profile);
        await context.SaveChangesAsync(cancellationToken);
        return profile;
    }
}
