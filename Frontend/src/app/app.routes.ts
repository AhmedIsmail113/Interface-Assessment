import { inject } from '@angular/core';
import { Routes } from '@angular/router';
import { hrGuard, loginGuard, payslipGuard } from './core/auth.guards';
import { AuthService } from './core/auth.service';
import { EmployeeForm } from './pages/employee-form/employee-form';
import { EmployeeList } from './pages/employee-list/employee-list';
import { Login } from './pages/login/login';
import { PayslipPage } from './pages/payslip/payslip';

export const routes: Routes = [
  { path: 'login', component: Login, canActivate: [loginGuard] },
  { path: 'employees', component: EmployeeList, canActivate: [hrGuard] },
  { path: 'employees/new', component: EmployeeForm, canActivate: [hrGuard] },
  { path: 'employees/:id/edit', component: EmployeeForm, canActivate: [hrGuard] },
  { path: 'employees/:id/payslip', component: PayslipPage, canActivate: [payslipGuard] },
  { path: '**', redirectTo: () => inject(AuthService).homeUrl() },
];
