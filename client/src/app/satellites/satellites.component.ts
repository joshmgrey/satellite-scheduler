import { Component, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { toSignal } from '@angular/core/rxjs-interop';

interface Satellite {
  id: number;
  name: string;
  noradId: number;
  orbitType: string;
  status: string;
}

@Component({
  selector: 'app-satellites',
  template: `
    <h1>Satellites</h1>
    @for (s of satellites(); track s.id) {
      <p>{{ s.name }} (NORAD {{ s.noradId }}), {{ s.orbitType }}, {{ s.status }}</p>
    } @empty {
      <p>No satellites found.</p>
    }
  `
})
export class SatellitesComponent {
  private http = inject(HttpClient);
  satellites = toSignal(this.http.get<Satellite[]>('/api/satellites'), { initialValue: [] });
}
