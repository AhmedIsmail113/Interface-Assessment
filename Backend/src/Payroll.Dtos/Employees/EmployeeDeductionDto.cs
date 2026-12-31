namespace Payroll.Dtos.Employees
{
    public class EmployeeDeductionDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required decimal Amount { get; init; }
        public required DateOnly EffectiveFrom { get; init; }
        public DateOnly? EffectiveTo { get; init; }
    }
}
