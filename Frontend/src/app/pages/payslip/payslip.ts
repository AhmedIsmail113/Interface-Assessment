import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { catchError, EMPTY, startWith, switchMap } from 'rxjs';
import { AuthService } from '../../core/auth.service';
import { getErrorMessage } from '../../core/error-message';
import { FieldError } from '../../core/field-error/field-error';
import { MONTH_PATTERN } from '../../core/validation';
import { Payslip } from '../../models/payslip';
import { PayslipService } from '../../services/payslip.service';

@Component({
  selector: 'app-payslip',
  imports: [DatePipe, DecimalPipe, FieldError, ReactiveFormsModule, RouterLink],
  templateUrl: './payslip.html',
  styleUrl: './payslip.scss',
})
export class PayslipPage {
  private readonly payslipService = inject(PayslipService);
  private readonly employeeId = inject(ActivatedRoute).snapshot.paramMap.get('id')!;

  protected readonly isHr = inject(AuthService).isHr;
  // The API decides what the current month is in UTC, so the default uses UTC too.
  protected readonly month = new FormControl(new Date().toISOString().slice(0, 7), {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(MONTH_PATTERN)],
  });
  protected readonly payslip = signal<Payslip | null>(null);
  protected readonly errorMessage = signal('');

  constructor() {
    this.month.markAsTouched();
    this.month.valueChanges
      .pipe(
        startWith(this.month.value),
        switchMap(() => this.loadPayslip()),
        takeUntilDestroyed(),
      )
      .subscribe((payslip) => this.payslip.set(payslip));
  }

  private loadPayslip() {
    this.payslip.set(null);
    this.errorMessage.set('');
    if (this.month.invalid) {
      return EMPTY;
    }

    return this.payslipService.get(this.employeeId, this.month.value).pipe(
      catchError((error: unknown) => {
        this.errorMessage.set(getErrorMessage(error));
        return EMPTY;
      }),
    );
  }
}
