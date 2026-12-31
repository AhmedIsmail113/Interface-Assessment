using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.AddAllowance
{
    public class AddAllowanceCommandHandler(IRepository<Employee> employeeRepository,
                                            ICurrentUserService currentUserService,
                                            ILogger<AddAllowanceCommandHandler> logger) : IRequestHandler<AddAllowanceCommand, Guid>
    {
        public async Task<Guid> Handle(AddAllowanceCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetAll()
                .Include(employee => employee.Allowances)
                .FirstOrDefaultAsync(employee => employee.Id == request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Allowance was not added: employee {EmployeeId} was not found.", request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            EmployeeAllowance allowance = employee.AddAllowance(currentUserService.UserId, request.Name, request.Amount, request.EffectiveFrom, request.EffectiveTo);
            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Allowance {AllowanceId} was added to employee {EmployeeId}.", allowance.Id, employee.Id);
            return allowance.Id;
        }
    }
}
