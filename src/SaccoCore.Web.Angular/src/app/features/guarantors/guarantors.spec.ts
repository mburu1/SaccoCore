import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { Guarantors } from './guarantors';

describe('Guarantors', () => {
  let service: Guarantors;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(Guarantors);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
