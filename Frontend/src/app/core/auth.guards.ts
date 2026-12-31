import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

// These guards only decide which pages are shown. The API checks access to the data itself.

/** The login page is only for users who are not logged in. */
export const loginGuard: CanActivateFn = () => {
  const homeUrl = inject(AuthService).homeUrl();
  return homeUrl === '/login' || inject(Router).parseUrl(homeUrl);
};

export const hrGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  return auth.isHr() || inject(Router).parseUrl(auth.homeUrl());
};

/** HR can open every payslip, an employee only their own. */
export const payslipGuard: CanActivateFn = (route) => {
  const auth = inject(AuthService);
  const isOwnPayslip = auth.user()?.employeeId === route.paramMap.get('id');
  return auth.isHr() || isOwnPayslip || inject(Router).parseUrl(auth.homeUrl());
};
