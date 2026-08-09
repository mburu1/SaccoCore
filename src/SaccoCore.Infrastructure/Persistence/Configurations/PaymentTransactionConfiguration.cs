using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Payments;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("PaymentTransactions");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.Channel).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Purpose).HasConversion<string>().HasMaxLength(30);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.ExternalReference).HasMaxLength(100);

        builder.Property(p => p.CreatedBy).HasMaxLength(256);
        builder.Property(p => p.LastModifiedBy).HasMaxLength(256);
    }
}

public class MpesaTransactionConfiguration : IEntityTypeConfiguration<MpesaTransaction>
{
    public void Configure(EntityTypeBuilder<MpesaTransaction> builder)
    {
        builder.ToTable("MpesaTransactions");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.MerchantRequestId).HasMaxLength(100).IsRequired();
        builder.Property(m => m.CheckoutRequestId).HasMaxLength(100).IsRequired();
        builder.HasIndex(m => m.CheckoutRequestId).IsUnique();

        builder.Property(m => m.MpesaReceiptNumber).HasMaxLength(50);
        builder.Property(m => m.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(m => m.ResultDescription).HasMaxLength(500);

        builder.Ignore(m => m.IsSuccessful);

        builder.HasOne(m => m.PaymentTransaction)
            .WithMany()
            .HasForeignKey(m => m.PaymentTransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
