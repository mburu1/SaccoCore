import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Api } from '../../core/services/api';
import { DepositRequest } from './savings.model';

@Service()
export class Savings {
  private readonly http = inject(HttpClient);
  private readonly api = inject(Api);

  deposit(savingsAccountId: string, request: DepositRequest): Observable<void> {
    return this.http.post<void>(`${this.api.baseUrl}/savings/${savingsAccountId}/deposits`, request);
  }
}
