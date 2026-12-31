import { HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { Payslip } from '../../models/payslip';
import { PayslipService } from '../../services/payslip.service';
import { type } from '../../testing/forms';
import { createTokens, storeTokens } from '../../testing/tokens';
import { PayslipPage } from './payslip';

const payslip: Payslip = {
  EmployeeId: '1',
  EmployeeFullName: 'Sara Ali',
  JobTitle: 'Developer',
  Department: 'IT',
  Month: '2026-03-01',
  BaseSalary: 12000,
  Allowances: [{ Name: 'Housing', Amount: 2500 }],
  GrossSalary: 14500,
  Deductions: [
    { Name: 'Income tax', Amount: 1400 },
    { Name: 'Social insurance', Amount: 1100 },
  ],
  TotalDeductions: 2500,
  NetSalary: 12000,
};

describe('PayslipPage', () => {
  const service = { get: vi.fn() };
  let fixture: ComponentFixture<PayslipPage>;
  let page: HTMLElement;

  beforeEach(() => {
    vi.resetAllMocks();
    service.get.mockReturnValue(of(payslip));
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  async function open(role: string): Promise<void> {
    storeTokens(createTokens(role, '1'));
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(),
        { provide: PayslipService, useValue: service },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap({ id: '1' }) } },
        },
      ],
    });
    fixture = TestBed.createComponent(PayslipPage);
    page = fixture.nativeElement;
    await fixture.whenStable();
  }

  async function chooseMonth(month: string): Promise<void> {
    type(page, '#month', month);
    await fixture.whenStable();
  }

  it('starts with the current month in UTC', async () => {
    vi.useFakeTimers({ now: new Date('2026-05-31T23:30:00Z'), toFake: ['Date'] });
    await open('Employee');

    expect(service.get).toHaveBeenCalledWith('1', '2026-05');
  });

  it('shows every line of the payslip', async () => {
    await open('Employee');

    const rows = [...page.querySelectorAll('tr')].map((row) =>
      [...row.children].map((cell) => cell.textContent?.trim()).join(': '),
    );
    expect(rows).toEqual([
      'Base salary: 12,000.00',
      'Housing: 2,500.00',
      'Gross salary: 14,500.00',
      'Income tax: 1,400.00',
      'Social insurance: 1,100.00',
      'Total deductions: 2,500.00',
      'Net salary: 12,000.00',
    ]);
    expect(page.textContent).toContain('March 2026');
  });

  it('shows the reason when there is no payslip, then loads another month', async () => {
    const detail = 'The month is before the employee was hired.';
    service.get.mockReturnValueOnce(
      throwError(() => new HttpErrorResponse({ status: 422, error: { detail } })),
    );
    await open('Employee');
    expect(page.querySelector('[role=alert]')?.textContent).toBe(detail);
    expect(page.querySelector('table')).toBeNull();

    await chooseMonth('2026-03');
    expect(page.querySelector('[role=alert]')).toBeNull();
    expect(page.querySelector('table')).not.toBeNull();
  });

  it('does not call the API without a month', async () => {
    await open('Employee');
    service.get.mockClear();
    await chooseMonth('');

    expect(page.textContent).toContain('Month is required.');
    expect(service.get).not.toHaveBeenCalled();
  });

  it('links to the employees only for HR', async () => {
    await open('Employee');
    expect(page.querySelector('a')).toBeNull();

    TestBed.resetTestingModule();
    await open('HR');
    expect(page.querySelector('a')?.getAttribute('href')).toBe('/employees');
  });
});
