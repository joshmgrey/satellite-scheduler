import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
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

interface GroundStation {
  id: number;
  name: string;
}

@Component({
  selector: 'app-passes',
  imports: [DatePipe],
  template: `
    <h1>Passes</h1>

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
          </tr>
        } @empty {
          <tr><td colspan="5">No passes found.</td></tr>
        }
      </tbody>
    </table>
  `
})
export class PassesComponent {
  private http = inject(HttpClient);

  passes = toSignal(this.http.get<Pass[]>('/api/passes'), { initialValue: [] });
  stations = toSignal(this.http.get<GroundStation[]>('/api/groundstations'), { initialValue: [] });
  stationId = signal(0);

  filtered = computed(() => {
    const id = this.stationId();
    return id === 0 ? this.passes() : this.passes().filter(p => p.groundStationId === id);
  });
}
