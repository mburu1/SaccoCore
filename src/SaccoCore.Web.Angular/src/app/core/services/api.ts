import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Service()
export class Api {
  private readonly http = inject(HttpClient);
  readonly baseUrl = environment.apiBaseUrl;
}
