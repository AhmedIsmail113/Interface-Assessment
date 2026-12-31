import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import {
  Employee,
  EmployeeDetails,
  EmployeeFilters,
  EmployeeInput,
  EmployeePage,
  PayItemInput,
  PayItemKind,
} from '../models/employee';

const PAGE_SIZE = 10;
const LIST_FIELDS = 'Id,FullName,Email,JobTitle,Department,HireDate,BaseMonthlySalary,Status';

@Injectable({ providedIn: 'root' })
export class EmployeeService {
  private readonly http = inject(HttpClient);

  /** The API returns no total count, so one extra row is requested to know if there is a next page. */
  getPage(page: number, filters: EmployeeFilters): Observable<EmployeePage> {
    const params: Record<string, string | number> = {
      $select: LIST_FIELDS,
      $orderby: 'FullName,Id',
      $skip: (page - 1) * PAGE_SIZE,
      $top: PAGE_SIZE + 1,
    };
    const filter = buildFilter(filters);
    if (filter) {
      params['$filter'] = filter;
    }

    return this.http.get<Employee[]>('/api/EmployeesQuery', { params }).pipe(
      map((employees) => ({
        employees: employees.slice(0, PAGE_SIZE),
        hasNextPage: employees.length > PAGE_SIZE,
      })),
    );
  }

  /**
   * Uses the list with a filter, because the API's get-by-ID does not return the allowances and deductions.
   * Returns undefined when the employee does not exist.
   */
  getById(employeeId: string): Observable<EmployeeDetails | undefined> {
    const params = {
      $filter: `Id eq ${employeeId}`,
      $expand: 'Allowances($orderby=EffectiveFrom),Deductions($orderby=EffectiveFrom)',
    };
    return this.http
      .get<EmployeeDetails[]>('/api/EmployeesQuery', { params })
      .pipe(map((employees) => employees[0]));
  }

  /** Returns the ID of the new employee. */
  add(employee: EmployeeInput): Observable<string> {
    return this.http.post<string>('/api/EmployeeCommand/AddEmployee', employee);
  }

  update(employeeId: string, employee: EmployeeInput): Observable<unknown> {
    return this.http.post('/api/EmployeeCommand/UpdateEmployee', { employeeId, ...employee });
  }

  addPayItem(kind: PayItemKind, employeeId: string, item: PayItemInput): Observable<string> {
    return this.http.post<string>(`/api/EmployeeCommand/Add${kind}`, { employeeId, ...item });
  }

  updatePayItem(
    kind: PayItemKind,
    employeeId: string,
    itemId: string,
    item: PayItemInput,
  ): Observable<unknown> {
    return this.http.post(`/api/EmployeeCommand/Update${kind}`, {
      employeeId,
      [`${kind}Id`]: itemId,
      ...item,
    });
  }

  deletePayItem(kind: PayItemKind, employeeId: string, itemId: string): Observable<unknown> {
    return this.http.post(`/api/EmployeeCommand/Delete${kind}`, {
      employeeId,
      [`${kind}Id`]: itemId,
    });
  }

  delete(employeeId: string): Observable<unknown> {
    return this.http.post('/api/EmployeeCommand/DeleteEmployee', { EmployeeId: employeeId });
  }
}

function buildFilter({ name, department, status }: EmployeeFilters): string {
  const conditions: string[] = [];
  if (name.trim()) {
    conditions.push(contains('FullName', name));
  }
  if (department.trim()) {
    conditions.push(contains('Department', department));
  }
  if (status) {
    conditions.push(`Status eq '${status}'`);
  }
  return conditions.join(' and ');
}

/** OData writes a quote inside text as two quotes, for example 'O''Brien'. */
function contains(field: string, text: string): string {
  const value = text.trim().toLowerCase().replaceAll("'", "''");
  return `contains(tolower(${field}),'${value}')`;
}
