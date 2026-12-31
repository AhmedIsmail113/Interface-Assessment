import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { createTokens, storeTokens } from './testing/tokens';

describe('App', () => {
  afterEach(() => sessionStorage.clear());

  async function createApp(): Promise<HTMLElement> {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    return fixture.nativeElement;
  }

  it('has no logout button before login', async () => {
    const page = await createApp();

    expect(page.textContent).toContain('Employee Payroll');
    expect(page.querySelector('button')).toBeNull();
  });

  it('logs out and tells the API', async () => {
    storeTokens(createTokens('HR'));
    const page = await createApp();
    expect(page.textContent).toContain('user@example.com');

    page.querySelector('button')!.click();

    const logout = TestBed.inject(HttpTestingController).expectOne('/api/auth/logout');
    expect(logout.request.body).toEqual({ RefreshToken: 'refresh-1' });
    expect(sessionStorage.length).toBe(0);
  });
});
