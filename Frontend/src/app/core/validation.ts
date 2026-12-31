import { HttpErrorResponse } from '@angular/common/http';
import { FormGroup } from '@angular/forms';

/** Same pattern as the API. */
export const EMAIL_PATTERN = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;

/** Browsers without a month picker show a text box, so the format is checked. */
export const MONTH_PATTERN = /^\d{4}-(0[1-9]|1[0-2])$/;

/**
 * Puts the validation errors of the API on the form fields with the same name.
 * Returns false when there is something else to show, so the caller can show a general message.
 */
export function showFieldErrors(form: FormGroup, error: unknown): boolean {
  if (!(error instanceof HttpErrorResponse) || !error.error?.errors) {
    return false;
  }

  const errors = Object.entries(error.error.errors as Record<string, string[]>);
  for (const [field, messages] of errors) {
    form.get(field)?.setErrors({ server: messages[0] });
  }
  return errors.every(([field]) => form.get(field) !== null);
}
