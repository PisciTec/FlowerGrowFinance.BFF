namespace FlowerGrowFinance.Domain.Entities;

/// <summary>
/// Perfil do usuário — extensão de auth.users do Supabase.
/// Armazena preferências como nome e moeda padrão.
/// </summary>
public class Profile
{
    public Guid Id { get; private set; }
    public string? FullName { get; private set; }
    public string Currency { get; private set; } = "BRL";
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Profile() { } // EF Core

    public static Profile Create(Guid userId, string? fullName = null, string currency = "BRL")
    {
        return new Profile
        {
            Id = userId,
            FullName = fullName?.Trim(),
            Currency = currency,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(string? fullName, string currency)
    {
        FullName = fullName?.Trim();
        Currency = currency;
        UpdatedAt = DateTime.UtcNow;
    }
}
