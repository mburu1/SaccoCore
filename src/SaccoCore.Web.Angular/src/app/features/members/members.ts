import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Api } from '../../core/services/api';
import { CreateMemberRequest, Member } from './member.model';

@Service()
export class Members {
  private readonly http = inject(HttpClient);
  private readonly api = inject(Api);

  getById(id: string): Observable<Member> {
    return this.http.get<Member>(`${this.api.baseUrl}/members/${id}`);
  }

  create(request: CreateMemberRequest): Observable<string> {
    return this.http.post<string>(`${this.api.baseUrl}/members`, request);
  }
}
