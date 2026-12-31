import { Component, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';

/** The validation message of one form field, shown after the user has visited it. */
@Component({
  selector: 'app-field-error',
  template: '{{ message }}',
  host: { class: 'error' },
})
export class FieldError {
  readonly control = input.required<AbstractControl>();
  readonly label = input.required<string>();

  protected get message(): string {
    const { errors, touched } = this.control();
    if (!errors || !touched) {
      return '';
    }
    if (errors['server']) {
      return errors['server'];
    }
    if (errors['required']) {
      return `${this.label()} is required.`;
    }
    if (errors['maxlength']) {
      return `${this.label()} cannot exceed ${errors['maxlength'].requiredLength} characters.`;
    }
    if (errors['min']) {
      return `${this.label()} must be greater than 0.`;
    }
    return `${this.label()} is not in a valid format.`;
  }
}
