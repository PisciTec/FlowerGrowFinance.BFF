---
name: dotnet-api-patterns
description: 'Guia de boas práticas para ASP.NET Core Web API no projeto FlowerGrow Finance BFF. Cobre controllers, middleware, error handling, DI, e configuration management.'
---

# ASP.NET Core Web API — Padrões do FlowerGrow Finance BFF

## Estrutura de Controllers

Todo controller deve:
1. Herdar de `ControllerBase` (não `Controller` — não precisamos de Views)
2. Decorar com `[ApiController]`, `[Route("api/[controller]")]`, `[Authorize]`
3. Extrair `userId` do JWT via `User.FindFirstValue("sub")`
4. Retornar `IActionResult` com os status codes corretos

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DebtsController(IDebtRepository repo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DebtResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDebts(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var debts = await repo.GetByUserIdAsync(userId, cancellationToken);
        return Ok(debts.Select(MapToResponse));
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token."));
}
```

## Status Codes por Operação

| Operação | Success | Not Found | Bad Request |
|----------|---------|-----------|-------------|
| GET lista | 200 | — | — |
| GET por ID | 200 | 404 | — |
| POST criar | 201 + Location | — | 400 |
| PUT atualizar | 200 | 404 | 400 |
| DELETE | 204 | 404 | — |

## Boas Práticas de DI

- **Scoped**: Repositories, DbContext, Application Services (acesso a banco)
- **Singleton**: BusinessDayService (stateless, pure logic)
- **Transient**: Evitar — use Scoped

## Adicionando Novo Endpoint

1. Criar DTO de request/response em `Application/DTOs/Dtos.cs`
2. Criar ou atualizar interface em `Application/Interfaces/`
3. Implementar método no repository em `Infrastructure/Persistence/Repositories/`
4. Adicionar action method no controller existente ou criar novo controller
5. Escrever testes unitários ANTES da implementação (TDD)

## Error Handling

Usar Problem Details (RFC 7807) — configurado globalmente. Para erros de domínio:

```csharp
// No controller — deixar o middleware global capturar exceções de domínio
var debt = await repo.GetByIdAsync(id, userId, cancellationToken)
    ?? return NotFound(); // Explícito para recursos não encontrados
```

## Configuração de Secrets

```bash
# Desenvolvimento local — nunca commitar
dotnet user-secrets set "Supabase:JwtSecret" "seu-jwt-secret-aqui"
dotnet user-secrets set "ConnectionStrings:Supabase" "Host=...;Database=postgres;..."
```

## Versionamento de API

Atualmente sem versionamento (v1 implícito via Swagger). Se necessário no futuro:
- Usar `Microsoft.AspNetCore.Mvc.Versioning`
- Prefixar rotas com `/api/v1/`
