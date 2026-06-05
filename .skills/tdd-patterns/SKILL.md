---
name: tdd-patterns
description: 'Guia de TDD para o FlowerGrow Finance BFF. Cobre padrão AAA, xUnit, FluentAssertions, NSubstitute para mocks, e Testcontainers para integração.'
---

# TDD — FlowerGrow Finance BFF

## Filosofia

**Red → Green → Refactor**

1. ✍️ **Red**: Escreva o teste primeiro — ele falha porque a feature não existe
2. ✅ **Green**: Implemente o mínimo necessário para o teste passar
3. 🔄 **Refactor**: Limpe o código sem quebrar os testes

## Estrutura de Projeto de Testes

```
tests/
├── FlowerGrowFinance.UnitTests/
│   ├── Domain/
│   │   └── EntityTests.cs      # Entidades e value objects
│   └── Application/
│       └── Services/
│           ├── DashboardMetricsServiceTests.cs
│           └── BusinessDayServiceTests.cs
│
└── FlowerGrowFinance.IntegrationTests/
    ├── Fixtures/
    │   └── ApiTestFixture.cs   # WebApplicationFactory + Testcontainers
    └── Controllers/
        ├── HealthCheckTests.cs
        ├── DebtsControllerTests.cs
        └── DashboardControllerTests.cs
```

## Padrão AAA

```csharp
[Fact]
public async Task GetMetrics_WithValidPeriod_ReturnsCorrectForecast()
{
    // Arrange — setup dos dados e mocks
    var userId = Guid.NewGuid();
    _debtRepo.GetByUserIdAndPeriodAsync(userId, 2026, 6, default)
        .Returns(someDebts);

    // Act — executa a operação sendo testada
    var result = await _sut.GetMetricsAsync(userId, 2026, 6);

    // Assert — verifica o resultado
    result.BalanceForecast.Should().Be(1610.20m);
}
```

## Mocking com NSubstitute

```csharp
// Criar mock
var repo = Substitute.For<IDebtRepository>();

// Configurar retorno
repo.GetByUserIdAsync(userId, Arg.Any<CancellationToken>())
    .Returns(Task.FromResult<IEnumerable<Debt>>(debts));

// Verificar chamada
await repo.Received(1).GetByUserIdAsync(userId, Arg.Any<CancellationToken>());
```

## FluentAssertions

```csharp
// Primitivos
result.Should().Be(99.90m);
result.Should().BeGreaterThan(0);
result.Should().BeNegative();

// Coleções
list.Should().HaveCount(3);
list.Should().ContainSingle(d => d.IsRecurring);
list.Should().BeEmpty();

// Exceções
var action = () => entity.Update(null!, 0, ...);
action.Should().Throw<ArgumentException>()
      .WithMessage("*name*");

// Nulabilidade
value.Should().NotBeNull();
value.Should().BeNull();
```

## Testes de Integração com Testcontainers

Os testes de integração usam PostgreSQL real em container Docker:

```csharp
// Fixture inicia o container automaticamente
public class DebtsControllerTests(ApiTestFixture fixture) : IClassFixture<ApiTestFixture>
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetDebts_WithValidToken_ReturnsOk()
    {
        // Adicionar token JWT de teste
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestJwtHelper.CreateToken(userId));

        var response = await _client.GetAsync("/api/debts");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
```

> Pré-requisito: Docker rodando localmente para testes de integração.

## Traits para Categorizar Testes

```csharp
[Trait("Category", "Unit")]        // Testes rápidos, sem I/O
[Trait("Category", "Integration")] // Requerem Docker
```

```bash
# Rodar apenas unit tests (CI sem Docker)
dotnet test --filter "Category=Unit"

# Rodar tudo (local com Docker)
dotnet test
```

## Nomenclatura de Testes

Padrão: `MetodoOuCenario_Condicao_ResultadoEsperado`

```csharp
public void GetNthBusinessDay_FirstOfJune2026_ReturnsMonday() { }
public void Create_WithEmptyName_ThrowsArgumentException() { }
public async Task GetMetrics_WithNoData_ReturnsZeroMetrics() { }
```
