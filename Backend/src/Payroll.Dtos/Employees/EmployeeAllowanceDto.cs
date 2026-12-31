using Payroll.Dtos.Common;

namespace Payroll.Dtos.Employees
{
    public class EmployeeAllowanceDto : ModifiableEntityDto
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public decimal? Amount { get; set; }
        public DateOnly? EffectiveFrom { get; set; }
        public DateOnly? EffectiveTo { get; set; }
    }
}
