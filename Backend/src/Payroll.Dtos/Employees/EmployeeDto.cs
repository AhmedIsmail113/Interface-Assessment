using Payroll.Dtos.Common;

namespace Payroll.Dtos.Employees
{
    public class EmployeeDto : ModifiableEntityDto
    {
        public Guid? Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public DateOnly? HireDate { get; set; }
        public decimal? BaseMonthlySalary { get; set; }
        public string? Status { get; set; }
        public virtual List<EmployeeAllowanceDto>? Allowances { get; set; }
        public virtual List<EmployeeDeductionDto>? Deductions { get; set; }
    }
}
