using Microsoft.EntityFrameworkCore;
using SaccoCore.Domain.Guarantors;
using SaccoCore.Domain.Loans;
using SaccoCore.Domain.Members;
using SaccoCore.Domain.Payments;
using SaccoCore.Domain.Products;
using SaccoCore.Domain.Savings;
using SaccoCore.Domain.Shares;

namespace SaccoCore.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Member> Members { get; }
    DbSet<ShareAccount> ShareAccounts { get; }
    DbSet<LoanProduct> LoanProducts { get; }
    DbSet<SavingsProduct> SavingsProducts { get; }
    DbSet<Loan> Loans { get; }
    DbSet<Guarantor> Guarantors { get; }
    DbSet<GuarantorLiability> GuarantorLiabilities { get; }
    DbSet<SavingsAccount> SavingsAccounts { get; }
    DbSet<FixedDepositAccount> FixedDepositAccounts { get; }
    DbSet<PaymentTransaction> PaymentTransactions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
