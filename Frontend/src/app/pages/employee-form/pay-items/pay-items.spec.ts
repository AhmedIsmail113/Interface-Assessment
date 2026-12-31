import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { PayItem } from '../../../models/employee';
import { EmployeeService } from '../../../services/employee.service';
import { button, type } from '../../../testing/forms';
import { PayItems } from './pay-items';

const loan: PayItem = {
  Id: 'loan-id',
  Name: 'Loan',
  Amount: 750,
  EffectiveFrom: '2026-03-01',
  EffectiveTo: '2026-08-01',
};

describe('PayItems', () => {
  const service = { addPayItem: vi.fn(), updatePayItem: vi.fn(), deletePayItem: vi.fn() };
  let fixture: ComponentFixture<PayItems>;
  let page: HTMLElement;
  let changes: number;

  beforeEach(async () => {
    vi.resetAllMocks();
    TestBed.configureTestingModule({
      providers: [{ provide: EmployeeService, useValue: service }],
    });
    fixture = TestBed.createComponent(PayItems);
    fixture.componentRef.setInput('kind', 'Deduction');
    fixture.componentRef.setInput('employeeId', '1');
    fixture.componentRef.setInput('items', [loan]);
    changes = 0;
    fixture.componentInstance.changed.subscribe(() => changes++);
    page = fixture.nativeElement;
    await fixture.whenStable();
  });

  async function click(text: string): Promise<void> {
    button(page, text).click();
    await fixture.whenStable();
  }

  it('shows the items', () => {
    const row = page.querySelector('tbody tr')!.textContent;
    expect(row).toContain('Loan');
    expect(row).toContain('750.00');
    expect(row).toContain('Mar 2026');
    expect(row).toContain('Aug 2026');
  });

  it('adds an ongoing item', async () => {
    service.addPayItem.mockReturnValue(of('new-id'));
    type(page, '#Deduction-name', 'Damage');
    type(page, '#Deduction-amount', '300');
    type(page, '#Deduction-effectiveFrom', '2026-05');
    await click('Add');

    expect(service.addPayItem).toHaveBeenCalledWith('Deduction', '1', {
      name: 'Damage',
      amount: 300,
      effectiveFrom: '2026-05-01',
      effectiveTo: null,
    });
    expect(changes).toBe(1);
    expect(page.querySelector<HTMLInputElement>('#Deduction-name')!.value).toBe('');
  });

  it('edits an item', async () => {
    service.updatePayItem.mockReturnValue(of(null));
    await click('Edit');
    type(page, '#Deduction-amount', '800');
    await click('Save');

    expect(service.updatePayItem).toHaveBeenCalledWith('Deduction', '1', 'loan-id', {
      name: 'Loan',
      amount: 800,
      effectiveFrom: '2026-03-01',
      effectiveTo: '2026-08-01',
    });
    expect(changes).toBe(1);
  });

  it('deletes only after confirmation', async () => {
    service.deletePayItem.mockReturnValue(of(null));
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
    await click('Delete');
    expect(service.deletePayItem).not.toHaveBeenCalled();

    confirm.mockReturnValue(true);
    await click('Delete');
    expect(service.deletePayItem).toHaveBeenCalledWith('Deduction', '1', 'loan-id');
    expect(changes).toBe(1);
  });

  it('checks the fields and shows errors from the API', async () => {
    await click('Add');
    expect(page.textContent).toContain('Name is required.');
    expect(page.textContent).toContain('Effective from is required.');

    const message = 'Effective to cannot be before effective from.';
    service.updatePayItem.mockReturnValue(
      throwError(
        () => new HttpErrorResponse({ status: 400, error: { errors: { effectiveTo: [message] } } }),
      ),
    );
    await click('Edit');
    await click('Save');
    expect(page.querySelector('#Deduction-effectiveTo-error')?.textContent).toBe(message);
    expect(changes).toBe(0);
  });
});
