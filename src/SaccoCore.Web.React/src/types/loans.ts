// Mirrors SaccoCore.Application.Loans.Queries.GetLoanSchedule.AmortizationScheduleEntryDto.
export interface AmortizationScheduleEntry {
  installmentNumber: number;
  dueDate: string;
  principalDue: number;
  interestDue: number;
  totalDue: number;
  outstandingBalance: number;
  isPaid: boolean;
}
