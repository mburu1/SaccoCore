using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaccoCore.Domain.Members;

namespace SaccoCore.Infrastructure.Persistence.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.MemberNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(m => m.MemberNumber).IsUnique();

        builder.Property(m => m.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.LastName).HasMaxLength(100).IsRequired();

        builder.Property(m => m.NationalId).HasMaxLength(20).IsRequired();
        builder.HasIndex(m => m.NationalId).IsUnique();

        builder.Property(m => m.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(m => m.Email).HasMaxLength(256);

        builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.Property(m => m.CreatedBy).HasMaxLength(256);
        builder.Property(m => m.LastModifiedBy).HasMaxLength(256);

        builder.Ignore(m => m.FullName);

        // NextsOfKin are owned by this aggregate; the other four are separate aggregate roots
        // reached only via FK, so their relationships are configured from their own side.
        builder.HasMany(m => m.NextsOfKin)
            .WithOne(n => n.Member)
            .HasForeignKey(n => n.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(m => m.NextsOfKin).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(m => m.ShareAccounts).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(m => m.SavingsAccounts).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(m => m.Loans).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(m => m.GuarantorEngagements).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class NextOfKinConfiguration : IEntityTypeConfiguration<NextOfKin>
{
    public void Configure(EntityTypeBuilder<NextOfKin> builder)
    {
        builder.ToTable("NextsOfKin");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.FullName).HasMaxLength(200).IsRequired();
        builder.Property(n => n.Relationship).HasMaxLength(50).IsRequired();
        builder.Property(n => n.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(n => n.NationalId).HasMaxLength(20);
    }
}
