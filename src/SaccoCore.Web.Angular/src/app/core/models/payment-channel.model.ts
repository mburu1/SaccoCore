// Mirrors SaccoCore.Domain.Payments.PaymentChannel. The Api serializes enums as their member
// names (see Program.cs JsonStringEnumConverter), so this is a plain string union, not a numeric enum.
export type PaymentChannel = 'Cash' | 'BankTransfer' | 'MpesaDaraja' | 'InternalTransfer';

export const PAYMENT_CHANNELS: readonly PaymentChannel[] = ['Cash', 'BankTransfer', 'MpesaDaraja', 'InternalTransfer'];
