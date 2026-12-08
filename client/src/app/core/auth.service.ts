import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

export interface AuthResponse {
  token: string;
  expiresAt: string;
  username: string;
  role: 'Viewer' | 'Operator';
}

const STORAGE_KEY = 'satellite-scheduler.auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private session = signal<AuthResponse | null>(this.loadSession());

  readonly isLoggedIn = computed(() => this.session() !== null);
  readonly isOperator = computed(() => this.session()?.role === 'Operator');
  readonly username = computed(() => this.session()?.username ?? '');

  get token() : string | null {
    return this.session()?.token ?? null;
  }

  login(username: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>('/api/auth/login', { username, password }).pipe(
      tap(res => {
        localStorage.setItem(STORAGE_KEY, JSON.stringify(res));
        this.session.set(res);
      })
    );
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
  }

  private loadSession(): AuthResponse | null {
    const raw = localStorage.getItem(STORAGE_KEY)
    if (!raw) return null;
    try {
      const session = JSON.parse(raw) as AuthResponse;
      return new Date(session.expiresAt) > new Date() ? session : null;
    } catch {
      return null;
    }
  }
}
