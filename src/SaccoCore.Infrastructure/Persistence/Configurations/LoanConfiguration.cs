using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Loans;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.LoanNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(l => l.LoanNumber).IsUnique();

        builder.Property(l => l.PrincipalAmount).HasPrecision(18, 2);
        builder.Property(l => l.InterestRate).HasPrecision(9, 4);
        builder.Property(l => l.InterestMethod).HasConversion<string>().HasMaxLength(20);
        builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(l => l.SubmittedByUserId).HasMaxLength(256).IsRequired();

        builder.Property(l => l.CreatedBy).HasMaxLength(256);
        builder.Property(l => l.LastModifiedBy).HasMaxLength(256);

        // Computed, get-only domain properties - not persisted.
        builder.Ignore(l => l.OutstandingPrincipal);
        builder.Ignore(l => l.OutstandingInterest);
        builder.Ignore(l => l.OutstandingPenalties);
        builder.Ignore(l => l.OutstandingBalance);
        builder.Ignore(l => l.IsFullyGuaranteed);

        builder.HasOne(l => l.Member)
            .WithMany(m => m.Loans)
            .HasForeignKey(l => l.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.LoanProduct)
            .WithMany()
            .HasForeignKey(l => l.LoanProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // All five collections below are owned children of the Loan aggregate: cascade delete is
        // correct here (unlike the cross-aggregate relationships above, which use Restrict).
        builder.HasMany(l => l.Approvals)
            .WithOne(a => a.Loan)
            .HasForeignKey(a => a.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(l => l.Approvals).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(l => l.Guarantors)
            .WithOne(g => g.Loan)
            .HasForeignKey(g => g.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(l => l.Guarantors).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(l => l.AmortizationSchedule)
            .WithOne(e => e.Loan)
            .HasForeignKey(e => e.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(l => l.AmortizationSchedule).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(l => l.Repayments)
            .WithOne(r => r.Loan)
            .HasForeignKey(r => r.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(l => l.Repayments).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(l => l.PenaltyCharges)
            .WithOne(p => p.Loan)
            .HasForeignKey(p => p.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(l => l.PenaltyCharges).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class LoanApprovalConfiguration : IEntityTypeConfiguration<LoanApproval>
{
    public void Configure(EntityTypeBuilder<LoanApproval> builder)
    {
        builder.ToTable("LoanApprovals");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.ApproverUserId).HasMaxLength(256).IsRequired();
        builder.Property(a => a.Decision).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.Comments).HasMaxLength(1000);
    }
}

public class AmortizationScheduleEntryConfiguration : IEntityTypeConfiguration<AmortizationScheduleEntry>
{
    public void Configure(EntityTypeBuilder<AmortizationScheduleEntry> builder)
    {
        builder.ToTable("AmortizationScheduleEntries");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.PrincipalDue).HasPrecision(18, 2);
        builder.Property(e => e.InterestDue).HasPrecision(18, 2);
        builder.Property(e => e.TotalDue).HasPrecision(18, 2);
        builder.Property(e => e.OutstandingBalance).HasPrecision(18, 2);
        builder.Property(e => e.PrincipalPaid).HasPrecision(18, 2);
        builder.Property(e => e.InterestPaid).HasPrecision(18, 2);

        builder.HasIndex(e => new { e.LoanId, e.InstallmentNumber }).IsUnique();
    }
}

public class RepaymentTransactionConfiguration : IEntityTypeConfiguration<RepaymentTransaction>
{
    public void Configure(EntityTypeBuilder<RepaymentTransaction> builder)
    {
        builder.ToTable("RepaymentTransactions");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Amount).HasPrecision(18, 2);
        builder.Property(r => r.PrincipalPortion).HasPrecision(18, 2);
        builder.Property(r => r.InterestPortion).HasPrecision(18, 2);
        builder.Property(r => r.PenaltyPortion).HasPrecision(18, 2);
        builder.Property(r => r.Channel).HasConversion<string>().HasMaxLength(20);
        builder.Property(r => r.Reference).HasMaxLength(100);
    }
}

public class PenaltyChargeConfiguration : IEntityTypeConfiguration<PenaltyCharge>
{
    public void Configure(EntityTypeBuilder<PenaltyCharge> builder)
    {
        builder.ToTable("PenaltyCharges");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.AmountPaid).HasPrecision(18, 2);
        builder.Property(p => p.Reason).HasMaxLength(500).IsRequired();

        builder.Ignore(p => p.OutstandingAmount);
    }
}
