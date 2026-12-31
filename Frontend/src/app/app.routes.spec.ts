import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from './app.routes';
import { createTokens, storeTokens } from './testing/tokens';

describe('page access', () => {
  afterEach(() => sessionStorage.clear());

  async function open(url: string): Promise<string> {
    TestBed.configureTestingModule({
      providers: [provideRouter(routes), provideHttpClient(), provideHttpClientTesting()],
    });
    await RouterTestingHarness.create(url);
    return TestBed.inject(Router).url;
  }

  it.each(['/', '/employees', '/employees/new', '/employees/1/payslip'])(
    'sends a visitor from %s to the login page',
    async (url) => {
      expect(await open(url)).toBe('/login');
    },
  );

  it.each([
    ['/', '/employees'],
    ['/login', '/employees'],
    ['/employees', '/employees'],
    ['/employees/1/payslip', '/employees/1/payslip'],
  ])('sends HR from %s to %s', async (url, expected) => {
    storeTokens(createTokens('HR'));
    expect(await open(url)).toBe(expected);
  });

  it.each([
    '/',
    '/login',
    '/employees',
    '/employees/1/edit',
    '/employees/2/payslip',
    '/employees/1/payslip',
  ])('sends an employee from %s to their own payslip', async (url) => {
    storeTokens(createTokens('Employee', '1'));
    expect(await open(url)).toBe('/employees/1/payslip');
  });
});
