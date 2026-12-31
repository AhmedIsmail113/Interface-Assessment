import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Payslip } from '../models/payslip';

@Injectable({ providedIn: 'root' })
export class PayslipService {
  private readonly http = inject(HttpClient);

  /** The month has the format yyyy-MM. */
  get(employeeId: string, month: string): Observable<Payslip> {
    return this.http.get<Payslip>(`/api/employees/${employeeId}/payslip`, { params: { month } });
  }
}
