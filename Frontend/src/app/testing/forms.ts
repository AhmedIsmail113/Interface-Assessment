/** Types a value into a field, the way a user would. */
export function type(page: HTMLElement, selector: string, value: string): void {
  const field = page.querySelector<HTMLInputElement>(selector)!;
  field.value = value;
  field.dispatchEvent(new Event('input'));
}

export function button(page: HTMLElement, text: string): HTMLButtonElement {
  return [...page.querySelectorAll('button')].find((item) => item.textContent?.trim() === text)!;
}
