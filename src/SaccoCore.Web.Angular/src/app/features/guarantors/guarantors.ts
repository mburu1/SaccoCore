import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Api } from '../../core/services/api';
import { GuarantorCapacityResult } from './guarantor.model';

@Service()
export class Guarantors {
  private readonly http = inject(HttpClient);
  private readonly api = inject(Api);

  getCapacity(memberId: string, loanProductId: string): Observable<GuarantorCapacityResult> {
    return this.http.get<GuarantorCapacityResult>(`${this.api.baseUrl}/guarantors/members/${memberId}/capacity`, {
      params: { loanProductId },
    });
  }
}
