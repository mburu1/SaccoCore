import { apiClient } from './apiClient';
import type { LoanAgingBucket, PortfolioAtRisk } from '../types/reports';

export const reportsApi = {
  getPortfolioAtRisk: () => apiClient.get<PortfolioAtRisk>('/reports/portfolio-at-risk').then((res) => res.data),
  getLoanAging: () => apiClient.get<LoanAgingBucket[]>('/reports/loan-aging').then((res) => res.data),
};
