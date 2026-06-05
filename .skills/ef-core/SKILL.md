---
name: ef-core-patterns
description: 'Guia de EF Core 9 com PostgreSQL/Npgsql para o FlowerGrow Finance BFF. Cobre Fluent API, configurações de entidade, query patterns e migrations.'
---

# EF Core 9 + PostgreSQL — FlowerGrow Finance BFF

## Configuração Fluent API

Cada entidade tem uma classe de configuração em `Infrastructure/Persistence/Configurations/`:

```csharp
public class DebtConfiguration : IEntityTypeConfiguration<Debt>
{
    public void Configure(EntityTypeBuilder<Debt> builder)
    {
        builder.ToTable("debts");           // Nome da tabela no Supabase
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id"); // snake_case para PostgreSQL

        builder.Property(d => d.Amount)
               .HasPrecision(12, 2)        // Corresponde a numeric(12,2) do Supabase
               .IsRequired();
    }
}
```

**Regra**: Propriedades do banco sempre em `snake_case` (padrão PostgreSQL/Supabase).

## Queries Comuns

```csharp
// Filtrar por userId + período
var debts = await context.Debts
    .Where(d => d.UserId == userId && d.DueDate.Year == year && d.DueDate.Month == month)
    .OrderBy(d => d.DueDate)
    .ToListAsync(cancellationToken);

// Aggregate — soma de pagamentos
var total = await context.DebtPayments
    .Where(p => p.UserId == userId && p.PeriodYear == year && p.PaidAt != null)
    .SumAsync(p => p.AmountPaid ?? 0, cancellationToken);

// Upsert pattern
var existing = await context.Payments.FirstOrDefaultAsync(p =>
    p.DebtId == debtId && p.PeriodYear == year && p.PeriodMonth == month);

if (existing is null)
    context.Payments.Add(payment);
else
    context.Entry(existing).CurrentValues.SetValues(payment);

await context.SaveChangesAsync();
```

## Convenções de Mapeamento

| C# (PascalCase) | PostgreSQL (snake_case) |
|-----------------|------------------------|
| `UserId` | `user_id` |
| `DueDate` | `due_date` |
| `IsRecurring` | `is_recurring` |
| `CreatedAt` | `created_at` |
| `PeriodYear` | `period_year` |

## Enums como String

```csharp
builder.Property(i => i.PaymentDateType)
       .HasConversion(
           v => v == PaymentDateType.FixedDate ? "fixed_date" : "business_day",
           v => v == "fixed_date" ? PaymentDateType.FixedDate : PaymentDateType.BusinessDay);
```

## Migrations (Somente para Testes)

Em produção, o Supabase gerencia as migrations via `supabase/migrations/`.
EF Core migrations são usadas apenas para Testcontainers:

```bash
# NÃO executar em produção
dotnet ef migrations add InitialCreate --project src/FlowerGrowFinance.Infrastructure --startup-project src/FlowerGrowFinance.Api
```

## DbContext Scoped (Por Design)

```csharp
// Registro correto — Scoped = novo DbContext por request
builder.Services.AddDbContext<AppDbContext>(options => ...);

// ❌ NÃO usar Singleton ou manipular DbContext entre requests
```

## Performance

- Usar `AsNoTracking()` para queries de leitura (GET endpoints)
- Evitar `Include()` desnecessário — carregar apenas o que precisa
- Usar `SumAsync()`, `CountAsync()` diretamente no banco

```csharp
// ✅ Leitura eficiente
var debts = await context.Debts.AsNoTracking()
    .Where(d => d.UserId == userId)
    .ToListAsync();

// ✅ Paralelo quando possível (DashboardMetricsService)
var task1 = repo1.GetAsync(userId);
var task2 = repo2.GetTotalAsync(userId);
await Task.WhenAll(task1, task2);
```
