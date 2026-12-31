import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { EmployeeDetails } from '../../models/employee';
import { EmployeeService } from '../../services/employee.service';
import { button, type } from '../../testing/forms';
import { EmployeeForm } from './employee-form';

const sara: EmployeeDetails = {
  Id: '1',
  FullName: 'Sara Ali',
  Email: 'sara@example.com',
  JobTitle: 'Developer',
  Department: 'IT',
  HireDate: '2024-01-15',
  BaseMonthlySalary: 12000,
  Status: 'Active',
  Allowances: [],
  Deductions: [],
};
const saraInput = {
  fullName: 'Sara Ali',
  email: 'sara@example.com',
  jobTitle: 'Developer',
  department: 'IT',
  hireDate: '2024-01-15',
  baseMonthlySalary: 12000,
  status: 'Active',
};

describe('EmployeeForm', () => {
  const service = { getById: vi.fn(), add: vi.fn(), update: vi.fn(), addPayItem: vi.fn() };
  let fixture: ComponentFixture<EmployeeForm>;
  let page: HTMLElement;

  beforeEach(() => {
    vi.resetAllMocks();
    service.getById.mockReturnValue(of(sara));
  });

  async function open(id: string | null): Promise<void> {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: EmployeeService, useValue: service },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: convertToParamMap(id ? { id } : {}) } },
        },
      ],
    });
    fixture = TestBed.createComponent(EmployeeForm);
    page = fixture.nativeElement;
    await fixture.whenStable();
  }

  async function save(): Promise<void> {
    button(page, 'Save').click();
    await fixture.whenStable();
  }

  function fillForm(): void {
    for (const [field, value] of Object.entries(saraInput)) {
      if (field !== 'status') {
        type(page, `#${field}`, `${value}`);
      }
    }
  }

  function errorResponse(status: number, body: unknown) {
    return throwError(() => new HttpErrorResponse({ status, error: body }));
  }

  it('shows the missing fields and does not call the API', async () => {
    await open(null);
    await save();

    for (const label of [
      'Full name',
      'Email',
      'Job title',
      'Department',
      'Hire date',
      'Base monthly salary',
    ]) {
      expect(page.textContent).toContain(`${label} is required.`);
    }
    expect(service.add).not.toHaveBeenCalled();
  });

  it('checks the limits of the fields', async () => {
    await open(null);
    fillForm();
    type(page, '#fullName', 'a'.repeat(101));
    type(page, '#email', 'not-an-email');
    type(page, '#baseMonthlySalary', '0');
    await save();

    expect(page.textContent).toContain('Full name cannot exceed 100 characters.');
    expect(page.textContent).toContain('Email is not in a valid format.');
    expect(page.textContent).toContain('Base monthly salary must be greater than 0.');
  });

  it('adds an employee and opens it', async () => {
    service.add.mockReturnValue(of('new-id'));
    await open(null);
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    fillForm();
    await save();

    expect(service.add).toHaveBeenCalledWith(saraInput);
    expect(navigate).toHaveBeenCalledWith(['/employees', 'new-id', 'edit']);
  });

  it('shows the validation errors of the API under the fields', async () => {
    service.add.mockReturnValue(
      errorResponse(400, { errors: { hireDate: ['Hire date cannot be in the future.'] } }),
    );
    await open(null);
    fillForm();
    await save();

    expect(page.querySelector('#hireDate-error')?.textContent).toBe(
      'Hire date cannot be in the future.',
    );
    expect(page.querySelector('[role=alert]')).toBeNull();
    expect(button(page, 'Save').disabled).toBe(false);
  });

  it('shows other errors at the top', async () => {
    service.add.mockReturnValue(errorResponse(409, { detail: 'The email is already used.' }));
    await open(null);
    fillForm();
    await save();

    expect(page.querySelector('[role=alert]')?.textContent).toBe('The email is already used.');
  });

  it('loads and updates an employee', async () => {
    service.update.mockReturnValue(of(null));
    await open('1');
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    type(page, '#fullName', 'Sara Hassan');
    await save();

    expect(service.update).toHaveBeenCalledWith('1', { ...saraInput, fullName: 'Sara Hassan' });
    expect(navigate).toHaveBeenCalledWith('/employees');
  });

  it('has no form when the employee does not exist', async () => {
    service.getById.mockReturnValue(of(undefined));
    await open('1');

    expect(page.querySelector('[role=alert]')?.textContent).toBe('Employee was not found.');
    expect(page.querySelector('form')).toBeNull();
  });

  it('keeps unsaved changes when an allowance is added', async () => {
    service.addPayItem.mockReturnValue(of('item-id'));
    await open('1');
    type(page, '#fullName', 'Unsaved name');
    type(page, '#Allowance-name', 'Housing');
    type(page, '#Allowance-amount', '2000');
    type(page, '#Allowance-effectiveFrom', '2026-03');
    button(page, 'Add').click();
    await fixture.whenStable();

    expect(service.getById).toHaveBeenCalledTimes(2);
    expect(page.querySelector<HTMLInputElement>('#fullName')!.value).toBe('Unsaved name');
  });
});
