using FlowerGrowFinance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlowerGrowFinance.Infrastructure.Persistence.Configurations;

public class DebtPaymentConfiguration : IEntityTypeConfiguration<DebtPayment>
{
    public void Configure(EntityTypeBuilder<DebtPayment> builder)
    {
        builder.ToTable("debt_payments");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.DebtId).HasColumnName("debt_id").IsRequired();
        builder.Property(p => p.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(p => p.PeriodYear).HasColumnName("period_year").IsRequired();
        builder.Property(p => p.PeriodMonth).HasColumnName("period_month").IsRequired();
        builder.Property(p => p.PaidAt).HasColumnName("paid_at");
        builder.Property(p => p.AmountPaid).HasColumnName("amount_paid").HasPrecision(12, 2);
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at").IsRequired();

        // Unique constraint: uma dívida só pode ter um registro por período
        builder.HasIndex(p => new { p.DebtId, p.PeriodYear, p.PeriodMonth })
               .IsUnique()
               .HasDatabaseName("idx_debt_payments_unique_period");

        builder.HasIndex(p => new { p.UserId, p.PeriodYear, p.PeriodMonth })
               .HasDatabaseName("idx_debt_payments_user_period");
    }
}
