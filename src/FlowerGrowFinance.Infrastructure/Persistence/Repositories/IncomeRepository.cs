using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using FlowerGrowFinance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlowerGrowFinance.Infrastructure.Persistence.Repositories;

public class IncomeRepository(AppDbContext context) : IIncomeRepository
{
    public async Task<IEnumerable<Income>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Incomes
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Income>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Incomes
            .Where(i => i.UserId == userId && i.IsActive)
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Income?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Incomes
            .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId, cancellationToken);
    }

    public async Task<Income> AddAsync(Income income, CancellationToken cancellationToken = default)
    {
        context.Incomes.Add(income);
        await context.SaveChangesAsync(cancellationToken);
        return income;
    }

    public async Task<Income> UpdateAsync(Income income, CancellationToken cancellationToken = default)
    {
        context.Incomes.Update(income);
        await context.SaveChangesAsync(cancellationToken);
        return income;
    }

    public async Task DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var income = await GetByIdAsync(id, userId, cancellationToken)
            ?? throw new KeyNotFoundException($"Income {id} not found for user {userId}.");

        context.Incomes.Remove(income);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalExpectedByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Incomes
            .Where(i => i.UserId == userId && i.IsActive)
            .SumAsync(i => i.ExpectedAmount, cancellationToken);
    }
}
