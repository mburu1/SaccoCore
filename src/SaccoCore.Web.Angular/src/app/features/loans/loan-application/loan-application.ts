import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Loans } from '../loans';
import { extractErrorMessages } from '../../../core/utils/http-error.util';

@Component({
  selector: 'app-loan-application',
  imports: [ReactiveFormsModule],
  templateUrl: './loan-application.html',
  styleUrl: './loan-application.scss',
})
export class LoanApplication {
  private readonly fb = inject(FormBuilder);
  private readonly loansService = inject(Loans);
  private readonly router = inject(Router);

  protected readonly form = this.fb.nonNullable.group({
    memberId: ['', Validators.required],
    loanProductId: ['', Validators.required],
    principalAmount: [0, [Validators.required, Validators.min(1)]],
    termMonths: [12, [Validators.required, Validators.min(1)]],
    guarantors: this.fb.array([this.createGuarantorRow()]),
  });

  protected readonly submitting = signal(false);
  protected readonly errors = signal<string[]>([]);

  protected get guarantors() {
    return this.form.controls.guarantors;
  }

  protected addGuarantor(): void {
    this.guarantors.push(this.createGuarantorRow());
  }

  protected removeGuarantor(index: number): void {
    this.guarantors.removeAt(index);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.submitting.set(true);
    this.errors.set([]);

    this.loansService
      .apply({
        memberId: value.memberId,
        loanProductId: value.loanProductId,
        principalAmount: value.principalAmount,
        termMonths: value.termMonths,
        guarantors: value.guarantors,
      })
      .subscribe({
        next: (loanId) => {
          this.submitting.set(false);
          this.router.navigate(['/loans', loanId]);
        },
        error: (error) => {
          this.errors.set(extractErrorMessages(error));
          this.submitting.set(false);
        },
      });
  }

  private createGuarantorRow() {
    return this.fb.nonNullable.group({
      memberId: ['', Validators.required],
      guaranteedAmount: [0, [Validators.required, Validators.min(1)]],
    });
  }
}
