namespace Payroll.Dtos.Payslips
{
    public class PayslipDto
    {
        public required Guid EmployeeId { get; init; }
        public required string EmployeeFullName { get; init; }
        public required string JobTitle { get; init; }
        public required string Department { get; init; }

        /// <summary>The payslip month, as the first day of that month.</summary>
        public required DateOnly Month { get; init; }

        public required decimal BaseSalary { get; init; }
        public required IReadOnlyList<PayslipLineDto> Allowances { get; init; }
        public required decimal GrossSalary { get; init; }

        /// <summary>Income tax, social insurance and the employee's other deductions.</summary>
        public required IReadOnlyList<PayslipLineDto> Deductions { get; init; }

        public required decimal TotalDeductions { get; init; }
        public required decimal NetSalary { get; init; }
    }
}
