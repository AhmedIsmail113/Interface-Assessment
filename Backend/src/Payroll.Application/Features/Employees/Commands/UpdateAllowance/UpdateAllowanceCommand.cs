using MediatR;

namespace Payroll.Application.Features.Employees.Commands.UpdateAllowance
{
    public class UpdateAllowanceCommand(Guid employeeId,
                                        Guid allowanceId,
                                        string name,
                                        decimal amount,
                                        DateOnly effectiveFrom,
                                        DateOnly? effectiveTo) : IRequest
    {
        public Guid EmployeeId { get; } = employeeId;
        public Guid AllowanceId { get; } = allowanceId;
        public string Name { get; } = name;
        public decimal Amount { get; } = amount;

        /// <summary>First month it applies. The day is ignored.</summary>
        public DateOnly EffectiveFrom { get; } = effectiveFrom;

        /// <summary>Last month it applies (inclusive), or empty while it is ongoing. The day is ignored.</summary>
        public DateOnly? EffectiveTo { get; } = effectiveTo;
    }
}
