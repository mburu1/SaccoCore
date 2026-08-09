import { apiClient } from './apiClient';
import type { AmortizationScheduleEntry } from '../types/loans';

export const loansApi = {
  getSchedule: (loanId: string) =>
    apiClient.get<AmortizationScheduleEntry[]>(`/loans/${loanId}/schedule`).then((res) => res.data),
};
