using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Products;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class LoanProductConfiguration : IEntityTypeConfiguration<LoanProduct>
{
    public void Configure(EntityTypeBuilder<LoanProduct> builder)
    {
        builder.ToTable("LoanProducts");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Code).HasMaxLength(20).IsRequired();
        builder.HasIndex(p => p.Code).IsUnique();

        builder.Property(p => p.SharesMultiplier).HasPrecision(9, 4);
        builder.Property(p => p.GuarantorMultiplier).HasPrecision(9, 4);
        builder.Property(p => p.InterestRate).HasPrecision(9, 4);
        builder.Property(p => p.PenaltyRate).HasPrecision(9, 4);
        builder.Property(p => p.InterestMethod).HasConversion<string>().HasMaxLength(20);

        builder.Property(p => p.CreatedBy).HasMaxLength(256);
        builder.Property(p => p.LastModifiedBy).HasMaxLength(256);
    }
}
