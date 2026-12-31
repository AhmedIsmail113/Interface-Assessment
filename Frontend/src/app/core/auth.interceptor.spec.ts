import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { createTokens, storeTokens } from '../testing/tokens';
import { authInterceptor } from './auth.interceptor';
import { AuthService } from './auth.service';

const unauthorized = { status: 401, statusText: 'Unauthorized' };

describe('authInterceptor', () => {
  const oldTokens = createTokens('HR', undefined, 'refresh-1');
  const newTokens = createTokens('HR', undefined, 'refresh-2');
  let http: HttpClient;
  let api: HttpTestingController;

  beforeEach(() => {
    storeTokens(oldTokens);
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    http = TestBed.inject(HttpClient);
    api = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    api.verify();
    sessionStorage.clear();
  });

  it('sends the token', () => {
    http.get('/api/test').subscribe();

    const request = api.expectOne('/api/test').request;
    expect(request.headers.get('Authorization')).toBe(`Bearer ${oldTokens.Token}`);
  });

  it('refreshes once for requests that fail together, then repeats them', () => {
    const results: unknown[] = [];
    http.get('/api/a').subscribe((result) => results.push(result));
    http.get('/api/b').subscribe((result) => results.push(result));
    api.expectOne('/api/a').flush(null, unauthorized);
    api.expectOne('/api/b').flush(null, unauthorized);

    const refresh = api.expectOne('/api/auth/refresh');
    expect(refresh.request.body).toEqual({ RefreshToken: 'refresh-1' });
    refresh.flush(newTokens);

    for (const url of ['/api/a', '/api/b']) {
      const retry = api.expectOne(url);
      expect(retry.request.headers.get('Authorization')).toBe(`Bearer ${newTokens.Token}`);
      retry.flush(url);
    }
    expect(results).toEqual(['/api/a', '/api/b']);
  });

  it('goes to the login page when the refresh is refused', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    http.get('/api/test').subscribe({ error: () => undefined });
    api.expectOne('/api/test').flush(null, unauthorized);
    api.expectOne('/api/auth/refresh').flush(null, unauthorized);

    expect(navigate).toHaveBeenCalledWith('/login');
    expect(TestBed.inject(AuthService).user()).toBeNull();
  });

  it('does not refresh for other errors', () => {
    let status = 0;
    http.get('/api/test').subscribe({ error: (error) => (status = error.status) });
    api.expectOne('/api/test').flush(null, { status: 403, statusText: 'Forbidden' });

    expect(status).toBe(403);
  });
});
