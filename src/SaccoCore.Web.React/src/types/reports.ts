export interface PortfolioAtRisk {
  totalOutstanding: number;
  atRiskAmount: number;
  parRatio: number;
}

export interface LoanAgingBucket {
  bucket: string;
  loanCount: number;
  amount: number;
}
