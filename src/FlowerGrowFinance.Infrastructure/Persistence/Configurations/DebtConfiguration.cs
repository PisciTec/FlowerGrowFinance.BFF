using FlowerGrowFinance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlowerGrowFinance.Infrastructure.Persistence.Configurations;

public class DebtConfiguration : IEntityTypeConfiguration<Debt>
{
    public void Configure(EntityTypeBuilder<Debt> builder)
    {
        builder.ToTable("debts");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id");
        builder.Property(d => d.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(d => d.Name).HasColumnName("name").IsRequired().HasMaxLength(255);
        builder.Property(d => d.Amount).HasColumnName("amount").HasPrecision(12, 2).IsRequired();
        builder.Property(d => d.DueDate).HasColumnName("due_date").IsRequired();
        builder.Property(d => d.IsNegotiable).HasColumnName("is_negotiable").HasDefaultValue(false);
        builder.Property(d => d.IsRecurring).HasColumnName("is_recurring").HasDefaultValue(false);
        builder.Property(d => d.Category).HasColumnName("category");
        builder.Property(d => d.Notes).HasColumnName("notes");
        builder.Property(d => d.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(d => d.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasMany(d => d.Payments)
               .WithOne(p => p.Debt)
               .HasForeignKey(p => p.DebtId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => d.UserId).HasDatabaseName("idx_debts_user_id");
        builder.HasIndex(d => d.DueDate).HasDatabaseName("idx_debts_due_date");
        builder.HasIndex(d => new { d.UserId, d.DueDate }).HasDatabaseName("idx_debts_user_due");
    }
}
