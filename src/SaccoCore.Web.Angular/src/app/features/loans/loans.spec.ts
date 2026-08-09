import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { Loans } from './loans';

describe('Loans', () => {
  let service: Loans;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(Loans);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
