import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { GuarantorCapacity } from './guarantor-capacity';

describe('GuarantorCapacity', () => {
  let component: GuarantorCapacity;
  let fixture: ComponentFixture<GuarantorCapacity>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GuarantorCapacity],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(GuarantorCapacity);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
