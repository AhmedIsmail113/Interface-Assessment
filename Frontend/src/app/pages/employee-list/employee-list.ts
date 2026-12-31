import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, debounceTime, EMPTY, startWith, Subject, switchMap } from 'rxjs';
import { getErrorMessage } from '../../core/error-message';
import { Employee, EmployeeStatus } from '../../models/employee';
import { EmployeeService } from '../../services/employee.service';

@Component({
  selector: 'app-employee-list',
  imports: [DatePipe, DecimalPipe, ReactiveFormsModule, RouterLink],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.scss',
})
export class EmployeeList {
  private readonly employeeService = inject(EmployeeService);
  private readonly reload = new Subject<void>();

  protected readonly filters = inject(NonNullableFormBuilder).group({
    name: '',
    department: '',
    status: '' as EmployeeStatus | '',
  });
  protected readonly employees = signal<Employee[]>([]);
  protected readonly page = signal(1);
  protected readonly hasNextPage = signal(false);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');

  constructor() {
    // Waits until the user stops typing, then shows the first page of the new results.
    this.filters.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed())
      .subscribe(() => this.goToPage(1));

    // switchMap drops an older request when a newer one starts, so late answers are ignored.
    this.reload
      .pipe(
        startWith(undefined),
        switchMap(() => this.loadPage()),
        takeUntilDestroyed(),
      )
      .subscribe(({ employees, hasNextPage }) => {
        this.employees.set(employees);
        this.hasNextPage.set(hasNextPage);
        this.isLoading.set(false);
      });
  }

  protected goToPage(page: number): void {
    this.page.set(page);
    this.reload.next();
  }

  protected delete(employee: Employee): void {
    if (!confirm(`Delete ${employee.FullName}?`)) {
      return;
    }

    this.isLoading.set(true);
    this.employeeService.delete(employee.Id).subscribe({
      next: () => {
        // The page is empty after deleting its only employee, so the previous one is shown.
        const isPageEmpty = this.employees().length === 1 && this.page() > 1;
        this.goToPage(isPageEmpty ? this.page() - 1 : this.page());
      },
      error: (error: unknown) => this.showError(error),
    });
  }

  private loadPage() {
    this.isLoading.set(true);
    this.errorMessage.set('');
    return this.employeeService.getPage(this.page(), this.filters.getRawValue()).pipe(
      catchError((error: unknown) => {
        this.showError(error);
        return EMPTY;
      }),
    );
  }

  private showError(error: unknown): void {
    this.errorMessage.set(getErrorMessage(error));
    this.isLoading.set(false);
  }
}
