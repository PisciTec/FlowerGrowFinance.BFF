using FlowerGrowFinance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowerGrowFinance.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext — conecta ao PostgreSQL do Supabase.
/// Configurado como Scoped: cada request HTTP = nova instância = nova conexão ao banco.
/// Não há persistência de sessão entre requests.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Debt> Debts => Set<Debt>();
    public DbSet<DebtPayment> DebtPayments => Set<DebtPayment>();
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<FinanceShare> FinanceShares => Set<FinanceShare>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas as configurações do namespace Configurations/
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Schema padrão do Supabase é "public"
        modelBuilder.HasDefaultSchema("public");
    }
}
