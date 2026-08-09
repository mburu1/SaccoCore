import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';

import { LoanApplication } from './loan-application';

describe('LoanApplication', () => {
  let component: LoanApplication;
  let fixture: ComponentFixture<LoanApplication>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoanApplication],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(LoanApplication);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
