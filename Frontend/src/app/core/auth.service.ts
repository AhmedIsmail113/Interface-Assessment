import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { finalize, Observable, shareReplay, tap } from 'rxjs';
import { CurrentUser, UserToken } from '../models/user';

const STORAGE_KEY = 'payroll-tokens';
const HR_ROLE = 'HR';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokens = signal<UserToken | null>(readStoredTokens());
  private refreshInProgress: Observable<UserToken> | null = null;

  readonly user = computed(() => readUser(this.tokens()));
  readonly isHr = computed(() => this.user()?.role === HR_ROLE);

  /** The first page for this user, or the login page when nobody is logged in. */
  readonly homeUrl = computed(() => {
    const employeeId = this.user()?.employeeId;
    if (this.isHr()) {
      return '/employees';
    }
    return employeeId ? `/employees/${employeeId}/payslip` : '/login';
  });

  get token(): string | null {
    return this.tokens()?.Token ?? null;
  }

  login(email: string, password: string): Observable<UserToken> {
    return this.http
      .post<UserToken>('/api/auth/login', { Email: email, Password: password })
      .pipe(tap((tokens) => this.save(tokens)));
  }

  /**
   * A refresh token works only once. Requests that fail at the same time share one refresh,
   * otherwise the second one would reuse the token and the API would end the session.
   */
  refresh(): Observable<UserToken> {
    this.refreshInProgress ??= this.http
      .post<UserToken>('/api/auth/refresh', { RefreshToken: this.tokens()?.RefreshToken })
      .pipe(
        tap((tokens) => this.save(tokens)),
        finalize(() => (this.refreshInProgress = null)),
        shareReplay(1),
      );
    return this.refreshInProgress;
  }

  logout(): void {
    const refreshToken = this.tokens()?.RefreshToken;
    this.clear();
    // The user is already logged out here, so a failed request changes nothing for them.
    this.http
      .post('/api/auth/logout', { RefreshToken: refreshToken })
      .subscribe({ error: () => undefined });
  }

  clear(): void {
    sessionStorage.removeItem(STORAGE_KEY);
    this.tokens.set(null);
  }

  private save(tokens: UserToken): void {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(tokens));
    this.tokens.set(tokens);
  }
}

function readStoredTokens(): UserToken | null {
  const stored = sessionStorage.getItem(STORAGE_KEY);
  return stored ? (JSON.parse(stored) as UserToken) : null;
}

/** Reads the claims inside the token. The API checks the signature on every request, not the UI. */
function readUser(tokens: UserToken | null): CurrentUser | null {
  if (!tokens) {
    return null;
  }
  const payload = tokens.Token.split('.')[1].replaceAll('-', '+').replaceAll('_', '/');
  const claims = JSON.parse(atob(payload)) as { email: string; role: string; employee_id?: string };
  return { email: claims.email, role: claims.role, employeeId: claims.employee_id ?? null };
}
