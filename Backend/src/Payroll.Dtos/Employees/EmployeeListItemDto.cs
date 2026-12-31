namespace Payroll.Dtos.Employees
{
    public class EmployeeListItemDto
    {
        public required Guid Id { get; init; }
        public required string FullName { get; init; }
        public required string Email { get; init; }
        public required string JobTitle { get; init; }
        public required string Department { get; init; }
        public required DateOnly HireDate { get; init; }
        public required decimal BaseMonthlySalary { get; init; }
        public required string Status { get; init; }
    }
}
