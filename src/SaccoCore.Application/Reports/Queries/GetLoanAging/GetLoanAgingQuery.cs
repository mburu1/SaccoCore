using MediatR;

namespace SaccoCore.Application.Reports.Queries.GetLoanAging;

public record LoanAgingBucketDto(string Bucket, int LoanCount, decimal Amount);

public record GetLoanAgingQuery : IRequest<IReadOnlyCollection<LoanAgingBucketDto>>;
