using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.AddDeduction
{
    public class AddDeductionCommandHandler(IRepository<Employee> employeeRepository,
                                            ICurrentUserService currentUserService,
                                            ILogger<AddDeductionCommandHandler> logger) : IRequestHandler<AddDeductionCommand, Guid>
    {
        public async Task<Guid> Handle(AddDeductionCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetAll()
                .Include(employee => employee.Deductions)
                .FirstOrDefaultAsync(employee => employee.Id == request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Deduction was not added: employee {EmployeeId} was not found.", request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            EmployeeDeduction deduction = employee.AddDeduction(currentUserService.UserId, request.Name, request.Amount, request.EffectiveFrom, request.EffectiveTo);
            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Deduction {DeductionId} was added to employee {EmployeeId}.", deduction.Id, employee.Id);
            return deduction.Id;
        }
    }
}
