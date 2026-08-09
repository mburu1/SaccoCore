using MediatR;

namespace SaccoCore.Application.Reports.Queries.GetPortfolioAtRisk;

public record PortfolioAtRiskDto(decimal TotalOutstanding, decimal AtRiskAmount, decimal ParRatio);

public record GetPortfolioAtRiskQuery : IRequest<PortfolioAtRiskDto>;
