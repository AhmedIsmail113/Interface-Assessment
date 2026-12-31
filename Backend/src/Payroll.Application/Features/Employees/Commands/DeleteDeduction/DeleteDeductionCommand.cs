using MediatR;

namespace Payroll.Application.Features.Employees.Commands.DeleteDeduction
{
    public class DeleteDeductionCommand(Guid employeeId, Guid deductionId) : IRequest
    {
        public Guid EmployeeId { get; } = employeeId;
        public Guid DeductionId { get; } = deductionId;
    }
}
