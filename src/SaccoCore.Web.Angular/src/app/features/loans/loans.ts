import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Api } from '../../core/services/api';
import {
  AmortizationScheduleEntry,
  ApplyForLoanRequest,
  ApproveLoanRequest,
  PostRepaymentRequest,
} from './loan.model';

@Service()
export class Loans {
  private readonly http = inject(HttpClient);
  private readonly api = inject(Api);

  apply(request: ApplyForLoanRequest): Observable<string> {
    return this.http.post<string>(`${this.api.baseUrl}/loans`, request);
  }

  approve(loanId: string, request: ApproveLoanRequest): Observable<void> {
    return this.http.post<void>(`${this.api.baseUrl}/loans/${loanId}/approve`, request);
  }

  postRepayment(loanId: string, request: PostRepaymentRequest): Observable<void> {
    return this.http.post<void>(`${this.api.baseUrl}/loans/${loanId}/repayments`, request);
  }

  getSchedule(loanId: string): Observable<AmortizationScheduleEntry[]> {
    return this.http.get<AmortizationScheduleEntry[]>(`${this.api.baseUrl}/loans/${loanId}/schedule`);
  }
}
