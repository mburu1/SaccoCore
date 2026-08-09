import { Component, inject, OnInit, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Loans } from '../loans';
import { AmortizationScheduleEntry } from '../loan.model';
import { PAYMENT_CHANNELS, PaymentChannel } from '../../../core/models/payment-channel.model';
import { extractErrorMessages } from '../../../core/utils/http-error.util';

@Component({
  selector: 'app-loan-workspace',
  imports: [ReactiveFormsModule, DecimalPipe],
  templateUrl: './loan-workspace.html',
  styleUrl: './loan-workspace.scss',
})
export class LoanWorkspace implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(FormBuilder);
  private readonly loansService = inject(Loans);

  protected readonly loanId = this.route.snapshot.paramMap.get('id')!;
  protected readonly paymentChannels = PAYMENT_CHANNELS;

  protected readonly schedule = signal<AmortizationScheduleEntry[]>([]);
  protected readonly loadingSchedule = signal(false);
  protected readonly scheduleErrors = signal<string[]>([]);

  protected readonly approveForm = this.fb.nonNullable.group({
    approved: [true, Validators.required],
    comments: [''],
  });
  protected readonly approving = signal(false);
  protected readonly approveErrors = signal<string[]>([]);
  protected readonly approveSuccess = signal(false);

  protected readonly repaymentForm = this.fb.nonNullable.group({
    amount: [0, [Validators.required, Validators.min(1)]],
    channel: this.fb.nonNullable.control<PaymentChannel>('MpesaDaraja', Validators.required),
    reference: [''],
  });
  protected readonly postingRepayment = signal(false);
  protected readonly repaymentErrors = signal<string[]>([]);
  protected readonly repaymentSuccess = signal(false);

  ngOnInit(): void {
    this.loadSchedule();
  }

  protected loadSchedule(): void {
    this.loadingSchedule.set(true);
    this.scheduleErrors.set([]);

    this.loansService.getSchedule(this.loanId).subscribe({
      next: (entries) => {
        this.schedule.set(entries);
        this.loadingSchedule.set(false);
      },
      error: (error) => {
        this.scheduleErrors.set(extractErrorMessages(error));
        this.loadingSchedule.set(false);
      },
    });
  }

  protected submitApproval(): void {
    if (this.approveForm.invalid) {
      this.approveForm.markAllAsTouched();
      return;
    }

    const value = this.approveForm.getRawValue();
    this.approving.set(true);
    this.approveErrors.set([]);
    this.approveSuccess.set(false);

    this.loansService
      .approve(this.loanId, { approved: value.approved, comments: value.comments || null })
      .subscribe({
        next: () => {
          this.approving.set(false);
          this.approveSuccess.set(true);
        },
        error: (error) => {
          this.approveErrors.set(extractErrorMessages(error));
          this.approving.set(false);
        },
      });
  }

  protected submitRepayment(): void {
    if (this.repaymentForm.invalid) {
      this.repaymentForm.markAllAsTouched();
      return;
    }

    const value = this.repaymentForm.getRawValue();
    this.postingRepayment.set(true);
    this.repaymentErrors.set([]);
    this.repaymentSuccess.set(false);

    this.loansService
      .postRepayment(this.loanId, {
        amount: value.amount,
        channel: value.channel,
        reference: value.reference || null,
      })
      .subscribe({
        next: () => {
          this.postingRepayment.set(false);
          this.repaymentSuccess.set(true);
          this.repaymentForm.reset({ amount: 0, channel: 'MpesaDaraja', reference: '' });
          this.loadSchedule();
        },
        error: (error) => {
          this.repaymentErrors.set(extractErrorMessages(error));
          this.postingRepayment.set(false);
        },
      });
  }
}
