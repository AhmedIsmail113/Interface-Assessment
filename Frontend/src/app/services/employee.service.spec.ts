import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { EmployeePage } from '../models/employee';
import { EmployeeService } from './employee.service';

describe('EmployeeService', () => {
  const noFilters = { name: '', department: '', status: '' } as const;
  let service: EmployeeService;
  let api: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(EmployeeService);
    api = TestBed.inject(HttpTestingController);
  });

  function expectListRequest() {
    return api.expectOne((request) => request.url === '/api/EmployeesQuery');
  }

  it('asks for one extra row and hides it', () => {
    let result: EmployeePage | undefined;
    service.getPage(2, noFilters).subscribe((page) => (result = page));

    const list = expectListRequest();
    expect(list.request.params.get('$skip')).toBe('10');
    expect(list.request.params.get('$top')).toBe('11');
    expect(list.request.params.has('$filter')).toBe(false);
    list.flush(Array.from({ length: 11 }, (_, index) => ({ Id: `${index}` })));

    expect(result?.employees.length).toBe(10);
    expect(result?.hasNextPage).toBe(true);
  });

  it('has no next page when the extra row is missing', () => {
    let result: EmployeePage | undefined;
    service.getPage(1, noFilters).subscribe((page) => (result = page));
    expectListRequest().flush(Array.from({ length: 10 }, (_, index) => ({ Id: `${index}` })));

    expect(result?.employees.length).toBe(10);
    expect(result?.hasNextPage).toBe(false);
  });

  it('combines the filters and escapes quotes', () => {
    service.getPage(1, { name: " O'Brien ", department: 'Sales', status: 'Active' }).subscribe();

    expect(expectListRequest().request.params.get('$filter')).toBe(
      "contains(tolower(FullName),'o''brien') and contains(tolower(Department),'sales') and Status eq 'Active'",
    );
  });

  it('gets one employee with the allowances and deductions', () => {
    let result: unknown = 'none';
    service.getById('1').subscribe((employee) => (result = employee));
    const request = expectListRequest();
    expect(request.request.params.get('$filter')).toBe('Id eq 1');
    expect(request.request.params.get('$expand')).toContain('Allowances');
    request.flush([]);

    expect(result).toBeUndefined();
  });

  it('sends the ID under the name of the kind', () => {
    const item = { name: 'Loan', amount: 1, effectiveFrom: '2026-03-01', effectiveTo: null };
    service.updatePayItem('Deduction', '1', '2', item).subscribe();
    service.deletePayItem('Allowance', '1', '3').subscribe();

    expect(api.expectOne('/api/EmployeeCommand/UpdateDeduction').request.body).toEqual({
      employeeId: '1',
      DeductionId: '2',
      ...item,
    });
    expect(api.expectOne('/api/EmployeeCommand/DeleteAllowance').request.body).toEqual({
      employeeId: '1',
      AllowanceId: '3',
    });
  });
});
