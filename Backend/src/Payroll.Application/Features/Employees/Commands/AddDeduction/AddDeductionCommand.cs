using MediatR;

namespace Payroll.Application.Features.Employees.Commands.AddDeduction
{
    public class AddDeductionCommand(Guid employeeId,
                                     string name,
                                     decimal amount,
                                     DateOnly effectiveFrom,
                                     DateOnly? effectiveTo) : IRequest<Guid>
    {
        public Guid EmployeeId { get; } = employeeId;
        public string Name { get; } = name;
        public decimal Amount { get; } = amount;

        /// <summary>First month it applies. The day is ignored.</summary>
        public DateOnly EffectiveFrom { get; } = effectiveFrom;

        /// <summary>Last month it applies (inclusive), or empty while it is ongoing. The day is ignored.</summary>
        public DateOnly? EffectiveTo { get; } = effectiveTo;
    }
}
