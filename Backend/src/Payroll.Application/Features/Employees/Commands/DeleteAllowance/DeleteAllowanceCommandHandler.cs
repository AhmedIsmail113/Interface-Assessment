using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.DeleteAllowance
{
    public class DeleteAllowanceCommandHandler(IRepository<Employee> employeeRepository,
                                               ICurrentUserService currentUserService,
                                               ILogger<DeleteAllowanceCommandHandler> logger) : IRequestHandler<DeleteAllowanceCommand>
    {
        public async Task Handle(DeleteAllowanceCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetAll()
                .Include(employee => employee.Allowances)
                .FirstOrDefaultAsync(employee => employee.Id == request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Allowance {AllowanceId} was not deleted: employee {EmployeeId} was not found.", request.AllowanceId, request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            if (!employee.RemoveAllowance(currentUserService.UserId, request.AllowanceId))
            {
                logger.LogWarning("Allowance {AllowanceId} was not deleted: employee {EmployeeId} does not have it.", request.AllowanceId, request.EmployeeId);
                throw new NotFoundException("Allowance was not found.");
            }

            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Allowance {AllowanceId} of employee {EmployeeId} was deleted.", request.AllowanceId, employee.Id);
        }
    }
}
