import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { environment } from '../environments/environment';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  formType = 'Form_A';
  fileName = 'outreach-clinic.png';
  payload = 'patient: Alex Morgan; clinic: North Outreach Clinic';
  job: any = null;
  jobs: any[] = [];
  busy = signal(false);
  error = signal('');
  apiOnline = signal<boolean | null>(null);
  constructor(private http: HttpClient) {}
  ngOnInit() {
    this.http.get(environment.apiBaseUrl + '/health', { responseType: 'text' }).subscribe({
      next: () => this.apiOnline.set(true), error: () => this.apiOnline.set(false)
    });
    this.refresh();
  }
  refresh() { this.http.get<any[]>(environment.apiBaseUrl + '/api/forms').subscribe(j => this.jobs = j); }
  process() {
    this.busy.set(true); this.error.set('');
    this.http.post(environment.apiBaseUrl + '/api/forms/process', { formType: this.formType, fileName: this.fileName, payload: this.payload }).subscribe({
      next: j => { this.job = j; this.busy.set(false); this.refresh(); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
  charge() {
    if (!this.job) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/forms/${this.job.id}/charge`, {}).subscribe({
      next: (r: any) => { this.job = { ...this.job, paymentId: r.payment?.paymentId, paymentStatus: r.payment?.status }; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
  confirm() {
    if (!this.job) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/forms/${this.job.id}/confirm-payment`, {}).subscribe({
      next: j => { this.job = j; this.busy.set(false); this.refresh(); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
  fieldEntries(job: any): [string, string][] { return Object.entries(job?.fields || {}); }
}
