using FlowerGrowFinance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlowerGrowFinance.Infrastructure.Persistence.Configurations;

public class IncomeConfiguration : IEntityTypeConfiguration<Income>
{
    public void Configure(EntityTypeBuilder<Income> builder)
    {
        builder.ToTable("incomes");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(i => i.Name).HasColumnName("name").IsRequired().HasMaxLength(255);
        builder.Property(i => i.ExpectedAmount).HasColumnName("expected_amount").HasPrecision(12, 2).IsRequired();
        builder.Property(i => i.PaymentDateType)
               .HasColumnName("payment_date_type")
               .HasConversion(
                   v => v == PaymentDateType.FixedDate ? "fixed_date" : "business_day",
                   v => v == "fixed_date" ? PaymentDateType.FixedDate : PaymentDateType.BusinessDay)
               .IsRequired();
        builder.Property(i => i.PaymentDay).HasColumnName("payment_day").IsRequired();
        builder.Property(i => i.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(i => i.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(i => i.UpdatedAt).HasColumnName("updated_at").IsRequired();

        builder.HasIndex(i => i.UserId).HasDatabaseName("idx_incomes_user_id");
    }
}
