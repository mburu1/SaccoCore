using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Guarantors;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class GuarantorConfiguration : IEntityTypeConfiguration<Guarantor>
{
    public void Configure(EntityTypeBuilder<Guarantor> builder)
    {
        builder.ToTable("Guarantors");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.GuaranteedAmount).HasPrecision(18, 2);
        builder.Property(g => g.Status).HasConversion<string>().HasMaxLength(20);

        // The Loan -> Guarantors relationship is configured from LoanConfiguration; here we only
        // configure the other FK on this entity, Guarantor -> Member (Member.GuarantorEngagements).
        builder.HasOne(g => g.Member)
            .WithMany(m => m.GuarantorEngagements)
            .HasForeignKey(g => g.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => new { g.LoanId, g.MemberId });
    }
}

public class GuarantorLiabilityConfiguration : IEntityTypeConfiguration<GuarantorLiability>
{
    public void Configure(EntityTypeBuilder<GuarantorLiability> builder)
    {
        builder.ToTable("GuarantorLiabilities");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.TotalGuaranteeCapacity).HasPrecision(18, 2);
        builder.Property(g => g.CommittedGuaranteedAmount).HasPrecision(18, 2);
        builder.Property(g => g.AvailableGuaranteeCapacity).HasPrecision(18, 2);

        builder.HasOne(g => g.Member)
            .WithMany()
            .HasForeignKey(g => g.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => new { g.MemberId, g.AsOfUtc });
    }
}
