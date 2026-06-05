using FlowerGrowFinance.Application.Interfaces;
using FlowerGrowFinance.Infrastructure.Persistence;
using FlowerGrowFinance.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FlowerGrowFinance.Infrastructure.Extensions;

/// <summary>
/// Extension method para registrar todos os serviços de Infrastructure no DI container.
/// Mantém as referências a EF Core e Npgsql encapsuladas no projeto Infrastructure.
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext — Scoped = nova conexão por request (sem persistência de sessão)
        services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("Supabase")
                ?? throw new InvalidOperationException("Connection string 'Supabase' not found.");

            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.EnableRetryOnFailure(maxRetryCount: 3);
            });
        });

        // Repositories — Scoped (mesmo ciclo de vida do DbContext)
        services.AddScoped<IDebtRepository, DebtRepository>();
        services.AddScoped<IDebtPaymentRepository, DebtPaymentRepository>();
        services.AddScoped<IIncomeRepository, IncomeRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();

        return services;
    }
}
