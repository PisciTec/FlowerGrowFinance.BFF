namespace FlowerGrowFinance.Domain.Entities;

/// <summary>
/// Registro de compartilhamento de finanças entre usuários.
/// Estrutura preparada para implementação futura da tela "Share Finances".
/// </summary>
public class FinanceShare
{
    public Guid Id { get; private set; }
    public Guid OwnerId { get; private set; }
    public Guid SharedWithId { get; private set; }
    public SharePermission Permission { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private FinanceShare() { } // EF Core

    public static FinanceShare Create(Guid ownerId, Guid sharedWithId, SharePermission permission = SharePermission.View)
    {
        if (ownerId == sharedWithId)
            throw new ArgumentException("Cannot share finances with yourself.");

        return new FinanceShare
        {
            Id = Guid.NewGuid(),
            OwnerId = ownerId,
            SharedWithId = sharedWithId,
            Permission = permission,
            CreatedAt = DateTime.UtcNow
        };
    }
}
