using MediatR;

namespace Payroll.Application.Features.Employees.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommand(Guid employeeId) : IRequest
    {
        public Guid EmployeeId { get; } = employeeId;
    }
}
