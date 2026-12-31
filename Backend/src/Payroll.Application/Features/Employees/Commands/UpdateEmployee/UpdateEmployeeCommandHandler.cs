using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler(IRepository<Employee> employeeRepository,
                                              ICurrentUserService currentUserService,
                                              ILogger<UpdateEmployeeCommandHandler> logger) : IRequestHandler<UpdateEmployeeCommand>
    {
        public async Task Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Employee {EmployeeId} was not updated: not found.", request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            string email = request.Email.ToLowerInvariant();
            if (await employeeRepository.GetAll().AnyAsync(other => other.Email == email && other.Id != request.EmployeeId, cancellationToken))
            {
                logger.LogWarning("Employee {EmployeeId} was not updated: the email is already in use.", request.EmployeeId);
                throw new AlreadyExistsException("An employee with this email already exists.");
            }

            employee.Update(currentUserService.UserId,
                            request.FullName,
                            request.Email,
                            request.JobTitle,
                            request.Department,
                            request.HireDate,
                            request.BaseMonthlySalary,
                            request.Status!.Value);

            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Employee {EmployeeId} was updated.", employee.Id);
        }
    }
}
