import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { SavingsList } from './savings-list';

describe('SavingsList', () => {
  let component: SavingsList;
  let fixture: ComponentFixture<SavingsList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SavingsList],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(SavingsList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
