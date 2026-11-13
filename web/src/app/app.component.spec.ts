import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should default to Form_A', () => {
    const fixture = TestBed.createComponent(AppComponent);
    expect(fixture.componentInstance.formType).toBe('Form_A');
  });

  it('should expose field entries helper', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const entries = fixture.componentInstance.fieldEntries({ fields: { PatientName: 'Alex' } });
    expect(entries).toEqual([['PatientName', 'Alex']]);
  });
});
