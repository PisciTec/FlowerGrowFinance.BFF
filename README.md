# 🌸 FlowerGrow Finance — BFF Backend

> Backend-for-Frontend exclusivo para o app [FlowerGrow Finance](https://github.com/PisciTec/FlowerGrowFinance).
> API .NET 9 entre o frontend React/Vite e o Supabase PostgreSQL.

---

## 🏗 Arquitetura

**Clean Architecture** em 4 camadas:

```
┌─────────────────────────────────────────────────────────┐
│                    FlowerGrow Finance BFF                 │
├─────────────────────────────────────────────────────────┤
│  Api (Controllers)  ←  HTTP Requests via JWT Bearer      │
│         ↓                                                 │
│  Application (Services, Interfaces, DTOs)                │
│         ↓                                                 │
│  Domain (Entities: Debt, Income, Profile, Payment)       │
│         ↓                                                 │
│  Infrastructure (EF Core, Npgsql → Supabase PostgreSQL) │
└─────────────────────────────────────────────────────────┘
```

---

## 🛠 Tech Stack

| Camada | Tecnologia |
|--------|-----------|
| Runtime | .NET 9 + ASP.NET Core Web API |
| Banco de Dados | Supabase PostgreSQL (região sa-east-1) |
| ORM | EF Core 9 + Npgsql |
| Auth | Supabase JWT Bearer (HS256) |
| Testes Unit | xUnit + FluentAssertions + NSubstitute |
| Testes Integração | Testcontainers (PostgreSQL real) |
| Documentação | Swagger / OpenAPI |

---

## 🗂 Estrutura de Projetos

```
FlowerGrowFinance.BFF/
├── src/
│   ├── FlowerGrowFinance.Api/          # Entrada HTTP, Controllers, Program.cs
│   ├── FlowerGrowFinance.Application/  # Use Cases, DTOs, Interfaces
│   ├── FlowerGrowFinance.Domain/       # Entidades e regras de domínio
│   └── FlowerGrowFinance.Infrastructure/ # EF Core, Repositórios
│
├── tests/
│   ├── FlowerGrowFinance.UnitTests/    # Testes sem I/O (mocks)
│   └── FlowerGrowFinance.IntegrationTests/ # Testes com PostgreSQL real
│
└── .skills/                            # Guias de desenvolvimento
    ├── dotnet-api/
    ├── supabase-dotnet/
    ├── tdd-patterns/
    ├── ef-core/
    └── folder-structure/
```

---

## 🚀 Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/health` | Health check |
| GET | `/swagger` | Documentação interativa |
| GET | `/api/profiles/me` | Perfil do usuário autenticado |
| PUT | `/api/profiles/me` | Atualizar perfil |
| GET | `/api/debts` | Listar dívidas (`?year=&month=`) |
| POST | `/api/debts` | Criar dívida |
| PUT | `/api/debts/{id}` | Atualizar dívida |
| DELETE | `/api/debts/{id}` | Excluir dívida |
| PUT | `/api/debts/{id}/payments/{year}/{month}` | Toggle pago/não pago |
| GET | `/api/incomes` | Listar rendas (`?activeOnly=true`) |
| POST | `/api/incomes` | Criar renda |
| PUT | `/api/incomes/{id}` | Atualizar renda |
| DELETE | `/api/incomes/{id}` | Excluir renda |
| GET | `/api/dashboard` | Métricas do dashboard (`?year=&month=`) |

---

## 🧪 Testes

```bash
# Todos os testes
dotnet test

# Apenas unit tests (sem Docker)
dotnet test --filter "Category=Unit"

# Apenas integration tests (requer Docker)
dotnet test --filter "Category=Integration"

# Com cobertura
dotnet test --collect:"XPlat Code Coverage"
```

---

## ⚙️ Configuração Local

### Pré-requisitos

- .NET 9 SDK
- Docker (para testes de integração)
- Acesso ao projeto Supabase `hiijvflswsegdjujvtuw`

### Setup

```bash
# 1. Clonar o repositório
git clone https://github.com/PisciTec/FlowerGrowFinance.BFF.git
cd FlowerGrowFinance.BFF

# 2. Configurar secrets (NUNCA commitar)
dotnet user-secrets init --project src/FlowerGrowFinance.Api
dotnet user-secrets set "ConnectionStrings:Supabase" "<supabase-connection-string>" --project src/FlowerGrowFinance.Api
dotnet user-secrets set "Supabase:JwtSecret" "<jwt-secret>" --project src/FlowerGrowFinance.Api

# 3. Rodar a API
dotnet run --project src/FlowerGrowFinance.Api

# 4. Acessar Swagger
# http://localhost:5000/swagger
```

### Variáveis de Ambiente (Produção)

```
ConnectionStrings__Supabase=<connection-string>
Supabase__JwtSecret=<jwt-secret>
Supabase__Issuer=https://hiijvflswsegdjujvtuw.supabase.co/auth/v1
Cors__AllowedOrigins__0=https://seu-app.vercel.app
```

---

## 🌿 Git Workflow

Mesmo padrão do frontend — **GitHub Flow**:

```
main (protegida)
  ├── feat/setup-solution
  ├── feat/debts-crud
  ├── feat/incomes-crud
  ├── feat/dashboard-metrics
  └── feat/auth-middleware
```

### Commits (Conventional Commits)

```
feat(debts): add CRUD endpoints
test(dashboard): add metrics calculation tests
fix(payments): correct upsert on toggle paid
chore(deps): update EF Core to 9.x
docs(skills): add EF Core guide
```

**Scopes válidos:** `api`, `debts`, `payments`, `incomes`, `dashboard`, `auth`, `db`, `test`, `deps`

---

## 📁 Skills Disponíveis

| Skill | Quando usar |
|-------|-------------|
| `.skills/dotnet-api/` | Criar controllers, middleware, DI |
| `.skills/supabase-dotnet/` | Conexão, JWT, secrets |
| `.skills/tdd-patterns/` | Escrever testes (xUnit, FluentAssertions) |
| `.skills/ef-core/` | Queries, Fluent API, migrations |
| `.skills/folder-structure/` | Onde criar cada arquivo |

---

## 📜 License

Private — PisciTec. All rights reserved.
