import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { Savings } from './savings';

describe('Savings', () => {
  let service: Savings;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(Savings);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
