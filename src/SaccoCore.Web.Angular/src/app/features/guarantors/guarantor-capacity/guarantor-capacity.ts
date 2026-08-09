import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Guarantors } from '../guarantors';
import { GuarantorCapacityResult } from '../guarantor.model';
import { extractErrorMessages } from '../../../core/utils/http-error.util';

@Component({
  selector: 'app-guarantor-capacity',
  imports: [ReactiveFormsModule, DecimalPipe],
  templateUrl: './guarantor-capacity.html',
  styleUrl: './guarantor-capacity.scss',
})
export class GuarantorCapacity {
  private readonly fb = inject(FormBuilder);
  private readonly guarantorsService = inject(Guarantors);

  protected readonly form = this.fb.nonNullable.group({
    memberId: ['', Validators.required],
    loanProductId: ['', Validators.required],
  });

  protected readonly loading = signal(false);
  protected readonly errors = signal<string[]>([]);
  protected readonly result = signal<GuarantorCapacityResult | null>(null);

  protected check(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { memberId, loanProductId } = this.form.getRawValue();
    this.loading.set(true);
    this.errors.set([]);
    this.result.set(null);

    this.guarantorsService.getCapacity(memberId, loanProductId).subscribe({
      next: (result) => {
        this.result.set(result);
        this.loading.set(false);
      },
      error: (error) => {
        this.errors.set(extractErrorMessages(error));
        this.loading.set(false);
      },
    });
  }
}
