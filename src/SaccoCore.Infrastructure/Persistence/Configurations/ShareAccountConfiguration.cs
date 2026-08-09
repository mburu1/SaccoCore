using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Shares;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class ShareAccountConfiguration : IEntityTypeConfiguration<ShareAccount>
{
    public void Configure(EntityTypeBuilder<ShareAccount> builder)
    {
        builder.ToTable("ShareAccounts");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.ShareBalance).HasPrecision(18, 2);

        builder.Property(s => s.CreatedBy).HasMaxLength(256);
        builder.Property(s => s.LastModifiedBy).HasMaxLength(256);

        builder.HasOne(s => s.Member)
            .WithMany(m => m.ShareAccounts)
            .HasForeignKey(s => s.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Transactions)
            .WithOne(t => t.ShareAccount)
            .HasForeignKey(t => t.ShareAccountId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(s => s.Transactions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class ShareTransactionConfiguration : IEntityTypeConfiguration<ShareTransaction>
{
    public void Configure(EntityTypeBuilder<ShareTransaction> builder)
    {
        builder.ToTable("ShareTransactions");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Reference).HasMaxLength(100);
    }
}
