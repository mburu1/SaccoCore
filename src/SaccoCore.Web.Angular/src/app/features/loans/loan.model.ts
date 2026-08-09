import { PaymentChannel } from '../../core/models/payment-channel.model';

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

// Mirrors SaccoCore.Application.Loans.Commands.ApplyForLoan.GuarantorNomination.
export interface GuarantorNomination {
  memberId: string;
  guaranteedAmount: number;
}

// Mirrors SaccoCore.Application.Loans.Commands.ApplyForLoan.ApplyForLoanCommand.
export interface ApplyForLoanRequest {
  memberId: string;
  loanProductId: string;
  principalAmount: number;
  termMonths: number;
  guarantors: GuarantorNomination[];
}

// Mirrors SaccoCore.Api.Controllers.V1.ApproveLoanRequest.
export interface ApproveLoanRequest {
  approved: boolean;
  comments: string | null;
}

// Mirrors SaccoCore.Api.Controllers.V1.PostRepaymentRequest.
export interface PostRepaymentRequest {
  amount: number;
  channel: PaymentChannel;
  reference: string | null;
}
