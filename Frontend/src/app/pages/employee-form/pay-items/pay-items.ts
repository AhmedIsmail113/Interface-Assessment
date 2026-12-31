import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject, input, output, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { getErrorMessage } from '../../../core/error-message';
import { FieldError } from '../../../core/field-error/field-error';
import { MONTH_PATTERN, showFieldErrors } from '../../../core/validation';
import { PayItem, PayItemInput, PayItemKind } from '../../../models/employee';
import { EmployeeService } from '../../../services/employee.service';

/** The allowances or the deductions of one employee. Every change is saved immediately. */
@Component({
  selector: 'app-pay-items',
  imports: [DatePipe, DecimalPipe, FieldError, ReactiveFormsModule],
  templateUrl: './pay-items.html',
  styleUrl: './pay-items.scss',
})
export class PayItems {
  private readonly employeeService = inject(EmployeeService);

  readonly kind = input.required<PayItemKind>();
  readonly employeeId = input.required<string>();
  readonly items = input.required<PayItem[]>();
  readonly changed = output<void>();

  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    amount: [null as number | null, [Validators.required, Validators.min(0.01)]],
    effectiveFrom: ['', [Validators.required, Validators.pattern(MONTH_PATTERN)]],
    effectiveTo: ['', Validators.pattern(MONTH_PATTERN)],
  });
  /** The item in the form, or null when the form adds a new one. */
  protected readonly editedItem = signal<PayItem | null>(null);
  protected readonly isSaving = signal(false);
  protected readonly errorMessage = signal('');

  protected edit(item: PayItem): void {
    this.editedItem.set(item);
    this.form.reset({
      name: item.Name,
      amount: item.Amount,
      effectiveFrom: toMonth(item.EffectiveFrom),
      effectiveTo: item.EffectiveTo ? toMonth(item.EffectiveTo) : '',
    });
  }

  protected stopEditing(): void {
    this.editedItem.set(null);
    this.form.reset();
  }

  protected save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isSaving()) {
      return;
    }

    const { name, amount, effectiveFrom, effectiveTo } = this.form.getRawValue();
    const values: PayItemInput = {
      name,
      amount,
      effectiveFrom: toDate(effectiveFrom),
      effectiveTo: effectiveTo ? toDate(effectiveTo) : null,
    };
    const editedItem = this.editedItem();
    this.send(
      editedItem
        ? this.employeeService.updatePayItem(this.kind(), this.employeeId(), editedItem.Id, values)
        : this.employeeService.addPayItem(this.kind(), this.employeeId(), values),
    );
  }

  protected delete(item: PayItem): void {
    if (confirm(`Delete ${item.Name}? It is removed from past payslips too.`)) {
      this.send(this.employeeService.deletePayItem(this.kind(), this.employeeId(), item.Id));
    }
  }

  protected isInvalid(field: keyof typeof this.form.controls): boolean {
    const control = this.form.controls[field];
    return control.touched && control.invalid;
  }

  private send(request: Observable<unknown>): void {
    this.isSaving.set(true);
    this.errorMessage.set('');
    request.subscribe({
      next: () => {
        this.stopEditing();
        this.isSaving.set(false);
        this.changed.emit();
      },
      error: (error: unknown) => {
        if (!showFieldErrors(this.form, error)) {
          this.errorMessage.set(getErrorMessage(error));
        }
        this.isSaving.set(false);
      },
    });
  }
}

/** 2026-03-01 becomes 2026-03. */
function toMonth(date: string): string {
  return date.slice(0, 7);
}

/** 2026-03 becomes 2026-03-01. */
function toDate(month: string): string {
  return `${month}-01`;
}
