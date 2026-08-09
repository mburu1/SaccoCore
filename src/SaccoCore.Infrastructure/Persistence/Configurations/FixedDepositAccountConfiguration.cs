using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Savings;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class FixedDepositAccountConfiguration : IEntityTypeConfiguration<FixedDepositAccount>
{
    public void Configure(EntityTypeBuilder<FixedDepositAccount> builder)
    {
        builder.ToTable("FixedDepositAccounts");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.AccountNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(f => f.AccountNumber).IsUnique();

        builder.Property(f => f.PrincipalAmount).HasPrecision(18, 2);
        builder.Property(f => f.InterestRate).HasPrecision(9, 4);

        builder.Property(f => f.CreatedBy).HasMaxLength(256);
        builder.Property(f => f.LastModifiedBy).HasMaxLength(256);

        builder.HasOne(f => f.Member)
            .WithMany()
            .HasForeignKey(f => f.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.SavingsProduct)
            .WithMany()
            .HasForeignKey(f => f.SavingsProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
