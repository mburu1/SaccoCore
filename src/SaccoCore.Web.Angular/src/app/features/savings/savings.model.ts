import { PaymentChannel } from '../../core/models/payment-channel.model';

// Mirrors SaccoCore.Api.Controllers.V1.DepositRequest.
export interface DepositRequest {
  amount: number;
  channel: PaymentChannel;
  reference: string | null;
}
