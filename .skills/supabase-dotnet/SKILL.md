---
name: supabase-dotnet
description: 'Guia de integração do Supabase com .NET 9. Cobre conexão PostgreSQL via Npgsql, validação de JWT do Supabase Auth, e boas práticas de acesso a banco sem sessão persistida.'
---

# Supabase + .NET 9 — FlowerGrow Finance BFF

## Conexão ao Banco

Este projeto usa **Npgsql + EF Core** para acessar o PostgreSQL do Supabase diretamente.

### Connection String

Formato para o Supabase (usar Transaction Pooler para menor latência):

```
Host=aws-0-sa-east-1.pooler.supabase.com;
Port=6543;
Database=postgres;
Username=postgres.hiijvflswsegdjujvtuw;
Password=<sua-senha>;
Pooling=true;
Maximum Pool Size=10;
SSL Mode=Require;
Trust Server Certificate=true
```

> ⚠️ **NUNCA** commitar a connection string. Use `dotnet user-secrets` em dev.

### Configurar no desenvolvimento local

```bash
dotnet user-secrets init --project src/FlowerGrowFinance.Api
dotnet user-secrets set "ConnectionStrings:Supabase" "<connection-string>" --project src/FlowerGrowFinance.Api
dotnet user-secrets set "Supabase:JwtSecret" "<jwt-secret-do-supabase>" --project src/FlowerGrowFinance.Api
```

O JWT Secret está em: Supabase Dashboard → Settings → API → JWT Settings → `JWT Secret`

## Validação do JWT do Supabase Auth

O middleware JWT Bearer valida:
- **Assinatura**: usando `HS256` com o JWT Secret do Supabase
- **Issuer**: `https://hiijvflswsegdjujvtuw.supabase.co/auth/v1`
- **Expiração**: verificada automaticamente

O `sub` claim do JWT contém o UUID do usuário — use para isolar dados:

```csharp
var userId = Guid.Parse(User.FindFirstValue("sub")!);
```

## Sem Persistência de Sessão (Por Design)

Cada request HTTP:
1. Cria uma nova instância de `AppDbContext` (Scoped)
2. Abre nova conexão ao banco via Npgsql connection pooling
3. Executa queries
4. Fecha a conexão ao final do request

**Por que isso é bom:**
- Sem estado entre requests (seguro para múltiplos usuários)
- Compatível com ambientes serverless
- Evita problemas de "change tracker" com dados de requests anteriores

## RLS do Supabase

⚠️ **Importante**: O BFF acessa o Supabase como `service_role` (bypassa RLS) via connection string direta.
A segurança é garantida pelo BFF — todos os queries filtram por `userId` extraído do JWT.

Nunca expor a `service_role` key no frontend. O BFF é o único que a usa.

## Projeto Supabase

- **Projeto ID**: `hiijvflswsegdjujvtuw`
- **Região**: `sa-east-1` (São Paulo)
- **Tabelas**: `profiles`, `debts`, `debt_payments`, `incomes`, `finance_shares`

## Migrations

Este BFF **não gerencia migrations** — o frontend gerencia via `supabase/migrations/`.
EF Core é usado apenas para queries (Code-First desabilitado para produção).

Para desenvolvimento local com Testcontainers:
```csharp
db.Database.EnsureCreated(); // Cria schema baseado no modelo EF
```
