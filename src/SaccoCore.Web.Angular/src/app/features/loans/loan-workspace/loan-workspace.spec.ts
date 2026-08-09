import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';

import { LoanWorkspace } from './loan-workspace';

describe('LoanWorkspace', () => {
  let component: LoanWorkspace;
  let fixture: ComponentFixture<LoanWorkspace>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoanWorkspace],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: 'test-loan-id' }) } },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(LoanWorkspace);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
