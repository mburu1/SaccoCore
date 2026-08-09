using Microsoft.EntityFrameworkCore;
using SaccoCore.Application.Common.Interfaces;
using SaccoCore.Domain.Guarantors;
using SaccoCore.Domain.Loans;
using SaccoCore.Domain.Members;
using SaccoCore.Domain.Payments;
using SaccoCore.Domain.Products;
using SaccoCore.Domain.Savings;
using SaccoCore.Domain.Shares;

namespace SaccoCore.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<ShareAccount> ShareAccounts => Set<ShareAccount>();
    public DbSet<LoanProduct> LoanProducts => Set<LoanProduct>();
    public DbSet<SavingsProduct> SavingsProducts => Set<SavingsProduct>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Guarantor> Guarantors => Set<Guarantor>();
    public DbSet<GuarantorLiability> GuarantorLiabilities => Set<GuarantorLiability>();
    public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();
    public DbSet<FixedDepositAccount> FixedDepositAccounts => Set<FixedDepositAccount>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

    internal DbSet<SequenceCounter> SequenceCounters => Set<SequenceCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
