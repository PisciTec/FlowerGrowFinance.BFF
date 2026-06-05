---
name: folder-structure-bff
description: 'Guia da estrutura de pastas do FlowerGrow Finance BFF (.NET 9). Documenta onde cada tipo de arquivo deve ser criado e as convenções de nomenclatura.'
---

# Estrutura de Pastas — FlowerGrow Finance BFF

## Visão Geral

```
FlowerGrowFinance.BFF/
│
├── src/                                    # Código de produção
│   ├── FlowerGrowFinance.Api/              # Camada de Apresentação
│   │   ├── Controllers/                   # Endpoints HTTP
│   │   ├── Middleware/                    # Middlewares customizados
│   │   ├── appsettings.json               # Config base
│   │   ├── appsettings.Development.json   # Config dev (commitado)
│   │   ├── appsettings.Production.json    # Config prod (NÃO commitado)
│   │   └── Program.cs                     # Entry point + DI
│   │
│   ├── FlowerGrowFinance.Application/     # Regras de Negócio
│   │   ├── DTOs/                          # Request/Response records
│   │   ├── Interfaces/                    # Contratos de repositório
│   │   ├── Services/                      # Application services
│   │   └── Validators/                    # FluentValidation (a criar)
│   │
│   ├── FlowerGrowFinance.Domain/          # Domínio Puro
│   │   └── Entities/                      # Entidades + Enums
│   │
│   └── FlowerGrowFinance.Infrastructure/  # Infraestrutura
│       └── Persistence/
│           ├── AppDbContext.cs
│           ├── Configurations/            # IEntityTypeConfiguration por entidade
│           └── Repositories/             # Implementações concretas
│
├── tests/
│   ├── FlowerGrowFinance.UnitTests/
│   │   ├── Domain/                        # Testes de entidades
│   │   └── Application/Services/          # Testes de services com mocks
│   │
│   └── FlowerGrowFinance.IntegrationTests/
│       ├── Fixtures/                      # ApiTestFixture (Testcontainers)
│       └── Controllers/                   # Testes HTTP completos
│
├── .skills/                               # Guias de desenvolvimento
│   ├── dotnet-api/SKILL.md
│   ├── supabase-dotnet/SKILL.md
│   ├── tdd-patterns/SKILL.md
│   ├── ef-core/SKILL.md
│   └── folder-structure/SKILL.md
│
├── docs/
│   └── decisions/                         # Architecture Decision Records
│
├── FlowerGrowFinance.BFF.slnx             # Solution file (.NET 10 format)
├── .gitignore
├── .gitmessage
├── README.md
├── IMPLEMENTATION_PLAN.md
└── CHANGELOG.md
```

## Dependências entre Camadas

```
Domain ← Application ← Infrastructure ← Api
  ↑            ↑              ↑            ↑
(puro)   (contratos)   (implementações) (HTTP)
```

**Regra**: Domain não depende de nada externo. Application só depende de Domain.

## Onde Criar Cada Tipo de Arquivo

| O que criar | Onde vai |
|------------|----------|
| Nova entidade | `Domain/Entities/` |
| Novo enum | `Domain/Entities/` (arquivo separado) |
| Novo DTO | `Application/DTOs/Dtos.cs` (adicionar record) |
| Nova interface de repositório | `Application/Interfaces/I{Nome}Repository.cs` |
| Novo service de negócio | `Application/Services/{Nome}Service.cs` |
| Nova config EF Core | `Infrastructure/Persistence/Configurations/{Nome}Configuration.cs` |
| Novo repositório concreto | `Infrastructure/Persistence/Repositories/{Nome}Repository.cs` |
| Novo controller | `Api/Controllers/{Nome}Controller.cs` |
| Testes unitários | `UnitTests/{Camada}/{Subpasta}/{Nome}Tests.cs` |
| Testes de integração | `IntegrationTests/Controllers/{Nome}ControllerTests.cs` |

## Convenções de Nomenclatura

| Tipo | Convenção | Exemplo |
|------|-----------|---------|
| Arquivo | PascalCase | `DebtRepository.cs` |
| Namespace | `FlowerGrowFinance.{Projeto}.{Subpasta}` | `FlowerGrowFinance.Application.Services` |
| Interface | `I` prefix | `IDebtRepository` |
| Test class | `{Sujeito}Tests` | `DashboardMetricsServiceTests` |
| Test method | `{Cenario}_{Condicao}_{Resultado}` | `GetMetrics_WithNoData_ReturnsZero` |

## Registrar Nova Feature (Checklist)

- [ ] Criar entidade em `Domain/Entities/`
- [ ] Adicionar DTOs em `Application/DTOs/Dtos.cs`
- [ ] Criar interface em `Application/Interfaces/`
- [ ] Criar service (se lógica complexa) em `Application/Services/`
- [ ] Criar configuração EF em `Infrastructure/Persistence/Configurations/`
- [ ] Implementar repositório em `Infrastructure/Persistence/Repositories/`
- [ ] Registrar no DI em `Api/Program.cs`
- [ ] Criar controller em `Api/Controllers/`
- [ ] Escrever testes unitários (TDD — antes da implementação)
- [ ] Escrever testes de integração
