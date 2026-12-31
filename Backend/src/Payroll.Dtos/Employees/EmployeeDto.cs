namespace Payroll.Dtos.Employees
{
    public class EmployeeDto
    {
        public required Guid Id { get; init; }
        public required string FullName { get; init; }
        public required string Email { get; init; }
        public required string JobTitle { get; init; }
        public required string Department { get; init; }
        public required DateOnly HireDate { get; init; }
        public required decimal BaseMonthlySalary { get; init; }
        public required string Status { get; init; }
        public required IReadOnlyList<EmployeeAllowanceDto> Allowances { get; init; }
        public required IReadOnlyList<EmployeeDeductionDto> Deductions { get; init; }
        public required DateTimeOffset CreatedOn { get; init; }
        public DateTimeOffset? ModifiedOn { get; init; }
    }
}
