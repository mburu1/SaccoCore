import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-loan-list',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './loan-list.html',
  styleUrl: './loan-list.scss',
})
export class LoanList {
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);

  protected readonly jumpForm = this.fb.nonNullable.group({
    loanId: ['', Validators.required],
  });

  protected openLoan(): void {
    if (this.jumpForm.invalid) {
      this.jumpForm.markAllAsTouched();
      return;
    }

    const { loanId } = this.jumpForm.getRawValue();
    this.router.navigate(['/loans', loanId]);
  }
}
