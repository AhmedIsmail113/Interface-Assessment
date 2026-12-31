using MediatR;

namespace Payroll.Application.Features.Employees.Commands.DeleteAllowance
{
    public class DeleteAllowanceCommand(Guid employeeId, Guid allowanceId) : IRequest
    {
        public Guid EmployeeId { get; } = employeeId;
        public Guid AllowanceId { get; } = allowanceId;
    }
}
