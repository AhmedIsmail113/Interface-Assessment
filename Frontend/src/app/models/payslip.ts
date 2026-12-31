export interface PayslipLine {
  Name: string;
  Amount: number;
}

export interface Payslip {
  EmployeeId: string;
  EmployeeFullName: string;
  JobTitle: string;
  Department: string;
  /** The first day of the month. */
  Month: string;
  BaseSalary: number;
  Allowances: PayslipLine[];
  GrossSalary: number;
  Deductions: PayslipLine[];
  TotalDeductions: number;
  NetSalary: number;
}
