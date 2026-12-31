using MediatR;

namespace Payroll.Application.Features.Employees.Commands.UpdateDeduction
{
    public class UpdateDeductionCommand(Guid employeeId,
                                        Guid deductionId,
                                        string name,
                                        decimal amount,
                                        DateOnly effectiveFrom,
                                        DateOnly? effectiveTo) : IRequest
    {
        public Guid EmployeeId { get; } = employeeId;
        public Guid DeductionId { get; } = deductionId;
        public string Name { get; } = name;
        public decimal Amount { get; } = amount;

        /// <summary>First month it applies. The day is ignored.</summary>
        public DateOnly EffectiveFrom { get; } = effectiveFrom;

        /// <summary>Last month it applies (inclusive), or empty while it is ongoing. The day is ignored.</summary>
        public DateOnly? EffectiveTo { get; } = effectiveTo;
    }
}
