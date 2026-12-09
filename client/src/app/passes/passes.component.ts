import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../core/auth.service';
import { toSignal } from '@angular/core/rxjs-interop';

interface Pass {
  id: number;
  satelliteId: number;
  satelliteName: string;
  groundStationId: number;
  groundStationName: string;
  startTime: string;
  endTime: string;
  status: string;
}

interface Option {
  id: number;
  name: string;
}

@Component({
  selector: 'app-passes',
  imports: [DatePipe, ReactiveFormsModule],
  template: `
    <h1>Passes</h1>

    @if (auth.isOperator()) {
      <section class="schedule">
        <h2>Schedule a pass</h2>
        <form [formGroup]="form" (ngSubmit)="schedule()">
          <label>
            Satellite
            <select formControlName="satelliteId">
              <option [ngValue]="0" disabled>Select a satellite</option>
              @for (s of satellites(); track s.id) {
                <option [ngValue]="s.id">{{ s.name }}</option>
              }
            </select>
          </label>
          <label>
            Ground station
            <select formControlName="groundStationId">
              <option [ngValue]="0" disabled>Select a station</option>
              @for (gs of stations(); track gs.id) {
                <option [ngValue]="gs.id">{{ gs.name }}</option>
              }
            </select>
          </label>
          <label>
            Start (UTC)
            <input type="datetime-local" formControlName="startTime" />
          </label>
          <label>
            End (UTC)
            <input type="datetime-local" formControlName="endTime" />
          </label>
          <button type="submit" [disabled]="form.invalid || saving()">
            {{ saving() ? 'Scheduling...' : 'Schedule' }}
          </button>
        </form>
      </section>
    }

    @if (error()) {
      <p class="error" role="alert">{{ error() }}</p>
    }

    <label>
      Ground station
      <select (change)="stationId.set(+$any($event.target).value)">
        <option value="0">All stations</option>
        @for (gs of stations(); track gs.id) {
          <option [value]="gs.id">{{ gs.name }}</option>
        }
      </select>
    </label>

    <table>
      <thead>
        <tr>
          <th>Satellite</th>
          <th>Ground Station</th>
          <th>Start (UTC)</th>
          <th>End (UTC)</th>
          <th>Status</th>
          @if (auth.isOperator()) {
            <th>Actions</th>
          }
        </tr>
      </thead>
      <tbody>
        @for (p of filtered(); track p.id) {
          <tr>
            <td>{{ p.satelliteName }}</td>
            <td>{{ p.groundStationName }}</td>
            <td>{{ p.startTime | date: 'MMM d, y, HH:mm' : 'UTC' }}</td>
            <td>{{ p.endTime | date: 'MMM d, y, HH:mm' : 'UTC' }}</td>
            <td>{{ p.status }}</td>
            @if (auth.isOperator()) {
              <td>
                @if (p.status === 'Scheduled') {
                  <button type="button" (click)="cancel(p)">Cancel</button>
                }
              </td>
            }
          </tr>
        } @empty {
          <tr><td colspan="auth.isOperator() ? 6 : 5">No passes found.</td></tr>
        }
      </tbody>
    </table>
  `,
  styles: `
    .schedule form { display: flex; flex-wrap: wrap; gap: 0.75rem; align-items: end; margin-bottom: 1rem; }
    .schedule label { display: flex; flex-direction: column; font-size: 0.875rem; }
    .error { color: #b91c1c; }
    table { border-collapse: collapse; width: 100%; margin-top: 1rem; }
    th, td { padding: 0.5rem 0.75rem; border-bottom: 1px solid #ddd; text-align: left; }
`
})
export class PassesComponent {
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);
  protected auth = inject(AuthService);

  passes = signal<Pass[]>([]);
  stations = signal<Option[]>([]);
  satellites = signal<Option[]>([]);
  stationId = signal(0);
  error = signal('');
  saving = signal(false);

  filtered = computed(() => {
    const id = this.stationId();
    return id === 0 ? this.passes() : this.passes().filter(p => p.groundStationId === id);
  });

  form = this.fb.nonNullable.group({
    satelliteId: [0, Validators.min(1)],
    groundStationId: [0, Validators.min(1)],
    startTime: ['', Validators.required],
    endTime: ['', Validators.required]
  });

  constructor() {
    this.loadPasses();
    this.http.get<Option[]>('/api/groundstations').subscribe(s => this.stations.set(s));
    this.http.get<Option[]>('/api/satellites').subscribe(s => this.satellites.set(s));
  }

  loadPasses(): void {
    this.http.get<Pass[]>('/api/passes').subscribe(p => this.passes.set(p));
  }

  schedule(): void {
    if (this.form.invalid) return;

    const v = this.form.getRawValue();
    this.saving.set(true);
    this.error.set('');

    this.http.post('/api/passes', {
      satelliteId: v.satelliteId,
      groundStationId: v.groundStationId,
      startTime: `${v.startTime}:00Z`,
      endTime: `${v.endTime}:00Z`,
    }).subscribe({
      next: () => {
        this.saving.set(false);
        this.form.reset();
        this.loadPasses();
      },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.error.set(this.messageFrom(err));
      }
    });
  }

  cancel(pass: Pass): void {
    this.error.set('')
    this.http.post(`/api/passes/${pass.id}/cancel`, {}).subscribe({
      next: () => this.loadPasses(),
      error: (err: HttpErrorResponse) => this.error.set(this.messageFrom(err))
    });
  }

  private messageFrom(err: HttpErrorResponse): string {
    if (err.error?.error) return err.error.error;
    if (err.error?.errors) {
      return Object.values(err.error?.errors as Record<string, string[]>).flat().join(' ');
    }
    if (err.status === 403) return 'You do not have permission to do that.';
    return 'Something went wrong. Please try again.';
  }
}
