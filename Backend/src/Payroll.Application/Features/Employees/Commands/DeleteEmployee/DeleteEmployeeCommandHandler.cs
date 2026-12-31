using MediatR;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.DeleteEmployee
{
    public class DeleteEmployeeCommandHandler(IRepository<Employee> employeeRepository,
                                              ICurrentUserService currentUserService,
                                              ILogger<DeleteEmployeeCommandHandler> logger) : IRequestHandler<DeleteEmployeeCommand>
    {
        public async Task Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Employee {EmployeeId} was not deleted: not found.", request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            employee.Delete(currentUserService.UserId);
            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Employee {EmployeeId} was deleted.", employee.Id);
        }
    }
}
