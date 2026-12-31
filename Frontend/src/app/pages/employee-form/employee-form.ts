import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { getErrorMessage } from '../../core/error-message';
import { FieldError } from '../../core/field-error/field-error';
import { EMAIL_PATTERN, showFieldErrors } from '../../core/validation';
import { EmployeeDetails, EmployeeStatus } from '../../models/employee';
import { EmployeeService } from '../../services/employee.service';
import { PayItems } from './pay-items/pay-items';

/** Adds an employee, or edits one when the URL contains an ID. */
@Component({
  selector: 'app-employee-form',
  imports: [FieldError, PayItems, ReactiveFormsModule, RouterLink],
  templateUrl: './employee-form.html',
})
export class EmployeeForm {
  private readonly employeeService = inject(EmployeeService);
  private readonly router = inject(Router);

  protected readonly employeeId = inject(ActivatedRoute).snapshot.paramMap.get('id');
  protected readonly form = inject(NonNullableFormBuilder).group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: [
      '',
      [Validators.required, Validators.maxLength(256), Validators.pattern(EMAIL_PATTERN)],
    ],
    jobTitle: ['', [Validators.required, Validators.maxLength(100)]],
    department: ['', [Validators.required, Validators.maxLength(100)]],
    hireDate: ['', Validators.required],
    baseMonthlySalary: [null as number | null, [Validators.required, Validators.min(0.01)]],
    status: ['Active' as EmployeeStatus],
  });
  protected readonly employee = signal<EmployeeDetails | null>(null);
  protected readonly isSaving = signal(false);
  protected readonly errorMessage = signal('');

  constructor() {
    if (this.employeeId) {
      this.load(this.employeeId);
    }
  }

  /** Also called after an allowance or deduction changes. The form keeps what the user typed then. */
  protected load(employeeId: string): void {
    this.employeeService.getById(employeeId).subscribe({
      next: (employee) => {
        if (!employee) {
          this.errorMessage.set('Employee was not found.');
          return;
        }
        if (!this.employee()) {
          this.fillForm(employee);
        }
        this.employee.set(employee);
      },
      error: (error: unknown) => this.errorMessage.set(getErrorMessage(error)),
    });
  }

  protected save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isSaving()) {
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');
    const values = this.form.getRawValue();
    if (this.employeeId) {
      this.employeeService.update(this.employeeId, values).subscribe({
        next: () => this.router.navigateByUrl('/employees'),
        error: (error: unknown) => this.showError(error),
      });
    } else {
      // Opens the new employee, so allowances and deductions can be added next.
      this.employeeService.add(values).subscribe({
        next: (id) => this.router.navigate(['/employees', id, 'edit']),
        error: (error: unknown) => this.showError(error),
      });
    }
  }

  protected isInvalid(field: keyof typeof this.form.controls): boolean {
    const control = this.form.controls[field];
    return control.touched && control.invalid;
  }

  private fillForm(employee: EmployeeDetails): void {
    this.form.setValue({
      fullName: employee.FullName,
      email: employee.Email,
      jobTitle: employee.JobTitle,
      department: employee.Department,
      hireDate: employee.HireDate,
      baseMonthlySalary: employee.BaseMonthlySalary,
      status: employee.Status,
    });
  }

  private showError(error: unknown): void {
    if (!showFieldErrors(this.form, error)) {
      this.errorMessage.set(getErrorMessage(error));
    }
    this.isSaving.set(false);
  }
}
