using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Domain.Entities;
using FlowerGrowFinance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FlowerGrowFinance.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementação concreta do IDebtRepository usando EF Core + PostgreSQL (Supabase).
/// Instância Scoped — cada request HTTP usa uma nova conexão ao banco (sem sessão persistida).
/// </summary>
public class DebtRepository(AppDbContext context) : IDebtRepository
{
    public async Task<IEnumerable<Debt>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Debts
            .Where(d => d.UserId == userId)
            .OrderBy(d => d.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Debt>> GetByUserIdAndPeriodAsync(
        Guid userId, int year, int month, CancellationToken cancellationToken = default)
    {
        return await context.Debts
            .Where(d => d.UserId == userId
                && d.DueDate.Year == year
                && d.DueDate.Month == month)
            .OrderBy(d => d.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Debt?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.Debts
            .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId, cancellationToken);
    }

    public async Task<Debt> AddAsync(Debt debt, CancellationToken cancellationToken = default)
    {
        context.Debts.Add(debt);
        await context.SaveChangesAsync(cancellationToken);
        return debt;
    }

    public async Task<Debt> UpdateAsync(Debt debt, CancellationToken cancellationToken = default)
    {
        context.Debts.Update(debt);
        await context.SaveChangesAsync(cancellationToken);
        return debt;
    }

    public async Task DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        var debt = await GetByIdAsync(id, userId, cancellationToken)
            ?? throw new KeyNotFoundException($"Debt {id} not found for user {userId}.");

        context.Debts.Remove(debt);
        await context.SaveChangesAsync(cancellationToken);
    }
}
