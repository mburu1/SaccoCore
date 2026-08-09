using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Savings;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class SavingsAccountConfiguration : IEntityTypeConfiguration<SavingsAccount>
{
    public void Configure(EntityTypeBuilder<SavingsAccount> builder)
    {
        builder.ToTable("SavingsAccounts");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.AccountNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(s => s.AccountNumber).IsUnique();

        builder.Property(s => s.Balance).HasPrecision(18, 2);
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);

        builder.Property(s => s.CreatedBy).HasMaxLength(256);
        builder.Property(s => s.LastModifiedBy).HasMaxLength(256);

        builder.HasOne(s => s.Member)
            .WithMany(m => m.SavingsAccounts)
            .HasForeignKey(s => s.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.SavingsProduct)
            .WithMany()
            .HasForeignKey(s => s.SavingsProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Transactions)
            .WithOne(t => t.SavingsAccount)
            .HasForeignKey(t => t.SavingsAccountId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(s => s.Transactions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class SavingsTransactionConfiguration : IEntityTypeConfiguration<SavingsTransaction>
{
    public void Configure(EntityTypeBuilder<SavingsTransaction> builder)
    {
        builder.ToTable("SavingsTransactions");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Channel).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Reference).HasMaxLength(100);
    }
}
