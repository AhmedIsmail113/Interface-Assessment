using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.AddEmployee
{
    public class AddEmployeeCommandHandler(IRepository<Employee> employeeRepository,
                                           ICurrentUserService currentUserService,
                                           ILogger<AddEmployeeCommandHandler> logger) : IRequestHandler<AddEmployeeCommand, Guid>
    {
        public async Task<Guid> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
        {
            string email = request.Email.ToLowerInvariant();
            if (await employeeRepository.GetAll().AnyAsync(employee => employee.Email == email, cancellationToken))
            {
                logger.LogWarning("Employee was not added: the email is already in use.");
                throw new AlreadyExistsException("An employee with this email already exists.");
            }

            var employee = new Employee(currentUserService.UserId,
                                        request.FullName,
                                        request.Email,
                                        request.JobTitle,
                                        request.Department,
                                        request.HireDate,
                                        request.BaseMonthlySalary,
                                        request.Status!.Value);

            await employeeRepository.AddAsync(employee, cancellationToken);

            logger.LogInformation("Employee {EmployeeId} was added.", employee.Id);
            return employee.Id;
        }
    }
}
