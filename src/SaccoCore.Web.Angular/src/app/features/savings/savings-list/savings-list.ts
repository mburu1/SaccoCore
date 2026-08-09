import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Savings } from '../savings';
import { PAYMENT_CHANNELS, PaymentChannel } from '../../../core/models/payment-channel.model';
import { extractErrorMessages } from '../../../core/utils/http-error.util';

@Component({
  selector: 'app-savings-list',
  imports: [ReactiveFormsModule],
  templateUrl: './savings-list.html',
  styleUrl: './savings-list.scss',
})
export class SavingsList {
  private readonly fb = inject(FormBuilder);
  private readonly savingsService = inject(Savings);

  protected readonly paymentChannels = PAYMENT_CHANNELS;

  protected readonly form = this.fb.nonNullable.group({
    savingsAccountId: ['', Validators.required],
    amount: [0, [Validators.required, Validators.min(1)]],
    channel: this.fb.nonNullable.control<PaymentChannel>('MpesaDaraja', Validators.required),
    reference: [''],
  });

  protected readonly submitting = signal(false);
  protected readonly errors = signal<string[]>([]);
  protected readonly success = signal(false);

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.submitting.set(true);
    this.errors.set([]);
    this.success.set(false);

    this.savingsService
      .deposit(value.savingsAccountId, {
        amount: value.amount,
        channel: value.channel,
        reference: value.reference || null,
      })
      .subscribe({
        next: () => {
          this.submitting.set(false);
          this.success.set(true);
          this.form.reset({ savingsAccountId: '', amount: 0, channel: 'MpesaDaraja', reference: '' });
        },
        error: (error) => {
          this.errors.set(extractErrorMessages(error));
          this.submitting.set(false);
        },
      });
  }
}
