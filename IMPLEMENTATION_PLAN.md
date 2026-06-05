# FlowerGrow Finance BFF — Plano de Execução

> 📌 **Documento vivo.** Atualizado ao iniciar e concluir cada fase.

---

## Contexto

Backend-for-Frontend em .NET 9 para o app FlowerGrow Finance.
Serve exclusivamente o frontend React/Vite via API REST com JWT auth (Supabase).

**Projeto Supabase:** `hiijvflswsegdjujvtuw` (sa-east-1)
**Frontend:** [PisciTec/FlowerGrowFinance](https://github.com/PisciTec/FlowerGrowFinance)

---

## Decisões Confirmadas

> ✅ **Auth:** JWT Supabase via `Authorization: Bearer <token>`
> ✅ **DB:** EF Core 9 + Npgsql (Repository Pattern, Scoped = nova sessão por request)
> ✅ **GitHub:** Repositório público em `PisciTec`
> ✅ **Testes:** Unit Tests (Domain + Application) + Integration Tests (Testcontainers)
> ✅ **Arquitetura:** Clean Architecture (4 camadas: Domain, Application, Infrastructure, Api)

---

## Fases de Execução

### FASE 0 — Scaffolding e Estrutura
> **Status:** `[x]` concluído — 2026-06-05

- [x] Criar solution `.NET 9` com 4 projetos src + 2 projetos de teste
- [x] Configurar referências entre projetos (dependency flow)
- [x] Instalar pacotes NuGet (EF Core, JWT, Swagger, xUnit, Testcontainers)
- [x] Criar entidades Domain: `Debt`, `DebtPayment`, `Income`, `Profile`, `FinanceShare`
- [x] Criar enums: `PaymentDateType`, `SharePermission`
- [x] Criar interfaces Application: `IDebtRepository`, `IDebtPaymentRepository`, `IIncomeRepository`, `IProfileRepository`
- [x] Criar DTOs: todos os Request/Response records
- [x] Criar services: `DashboardMetricsService`, `BusinessDayService`
- [x] Criar EF Core configurations (Fluent API) para todas as entidades
- [x] Criar repositórios concretos: `DebtRepository`, `DebtPaymentRepository`, `IncomeRepository`, `ProfileRepository`
- [x] Criar `AppDbContext`
- [x] Criar controllers: `DebtsController`, `DebtPaymentsController`, `IncomesController`, `ProfilesController`, `DashboardController`
- [x] Configurar `Program.cs`: JWT auth, CORS, Swagger, Health Check, DI
- [x] Criar `appsettings.json` e `appsettings.Development.json`
- [x] Criar testes unitários: `DashboardMetricsServiceTests`, `BusinessDayServiceTests`, `EntityTests`
- [x] Criar fixture de integração: `ApiTestFixture` (Testcontainers)
- [x] Criar testes básicos de integração: `HealthCheckTests`
- [x] Criar `.skills/` com 5 guias
- [x] Criar `README.md` e `IMPLEMENTATION_PLAN.md`
- [x] Inicializar git local e publicar no GitHub

---

### FASE 1 — Compilação e Testes
> **Status:** `[ ]` pendente

- [ ] Verificar que `dotnet build` passa sem erros
- [ ] Executar `dotnet test --filter "Category=Unit"` — todos passam
- [ ] Configurar `dotnet user-secrets` com credenciais Supabase
- [ ] Executar `dotnet run` e verificar Swagger em `http://localhost:5000/swagger`
- [ ] Testar endpoints autenticados com token real do Supabase

---

### FASE 2 — Integração com Frontend
> **Status:** `[ ]` pendente

- [ ] Atualizar frontend para chamar BFF em vez do Supabase diretamente
- [ ] Configurar CORS com URL de produção do frontend
- [ ] Deploy do BFF (a definir: Railway, Fly.io, Azure, etc.)
- [ ] Smoke test completo: Login → Dashboard → CRUD Dívidas → Pagamentos

---

### FASE 3 — Features Futuras
> **Status:** `[ ]` planejado

- [ ] Implementar `FinanceSharesController` (Share Finances)
- [ ] Adicionar FluentValidation para requests
- [ ] Adicionar rate limiting
- [ ] Configurar CI/CD (GitHub Actions)
- [ ] Logging estruturado (Serilog)

---

## Verification Plan

### Automated Tests
```bash
dotnet test --filter "Category=Unit"        # Sem Docker
dotnet test --filter "Category=Integration" # Requer Docker
dotnet test --collect:"XPlat Code Coverage"
```

### Manual Verification
1. `GET /health` → 200 OK
2. `GET /swagger` → UI completa
3. Obter JWT via Supabase Auth → `GET /api/debts` → 200 com dados
4. `GET /api/dashboard?year=2026&month=6` → métricas corretas vs seed data

---

## Histórico de Mudanças

| Data | Fase | Mudança |
|------|------|---------|
| 2026-06-05 | 0 | Estrutura inicial criada. Solution, 6 projetos, todas as entidades, controllers, testes e skills |
