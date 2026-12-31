export type EmployeeStatus = 'Active' | 'Inactive';

export interface Employee {
  Id: string;
  FullName: string;
  Email: string;
  JobTitle: string;
  Department: string;
  /** A date without time, for example 2026-03-01. */
  HireDate: string;
  BaseMonthlySalary: number;
  Status: EmployeeStatus;
}

export interface EmployeeDetails extends Employee {
  Allowances: PayItem[];
  Deductions: PayItem[];
}

/** The values of the employee form. The names match the field names in the API's validation errors. */
export interface EmployeeInput {
  fullName: string;
  email: string;
  jobTitle: string;
  department: string;
  hireDate: string;
  baseMonthlySalary: number | null;
  status: EmployeeStatus;
}

export type PayItemKind = 'Allowance' | 'Deduction';

/** An allowance or a deduction. */
export interface PayItem {
  Id: string;
  Name: string;
  Amount: number;
  /** The first day of the first month it applies. */
  EffectiveFrom: string;
  /** The first day of the last month it applies, or null while it is ongoing. */
  EffectiveTo: string | null;
}

export interface PayItemInput {
  name: string;
  amount: number | null;
  effectiveFrom: string;
  effectiveTo: string | null;
}

export interface EmployeeFilters {
  name: string;
  department: string;
  status: EmployeeStatus | '';
}

export interface EmployeePage {
  employees: Employee[];
  hasNextPage: boolean;
}
