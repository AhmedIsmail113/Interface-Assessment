using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.UpdateAllowance
{
    public class UpdateAllowanceCommandHandler(IRepository<Employee> employeeRepository,
                                               ICurrentUserService currentUserService,
                                               ILogger<UpdateAllowanceCommandHandler> logger) : IRequestHandler<UpdateAllowanceCommand>
    {
        public async Task Handle(UpdateAllowanceCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetAll()
                .Include(employee => employee.Allowances)
                .FirstOrDefaultAsync(employee => employee.Id == request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Allowance {AllowanceId} was not updated: employee {EmployeeId} was not found.", request.AllowanceId, request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            if (!employee.UpdateAllowance(currentUserService.UserId, request.AllowanceId, request.Name, request.Amount, request.EffectiveFrom, request.EffectiveTo))
            {
                logger.LogWarning("Allowance {AllowanceId} was not updated: employee {EmployeeId} does not have it.", request.AllowanceId, request.EmployeeId);
                throw new NotFoundException("Allowance was not found.");
            }

            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Allowance {AllowanceId} of employee {EmployeeId} was updated.", request.AllowanceId, employee.Id);
        }
    }
}
