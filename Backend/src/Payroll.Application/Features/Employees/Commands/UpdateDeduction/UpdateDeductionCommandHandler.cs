using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.UpdateDeduction
{
    public class UpdateDeductionCommandHandler(IRepository<Employee> employeeRepository,
                                               ICurrentUserService currentUserService,
                                               ILogger<UpdateDeductionCommandHandler> logger) : IRequestHandler<UpdateDeductionCommand>
    {
        public async Task Handle(UpdateDeductionCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetAll()
                .Include(employee => employee.Deductions)
                .FirstOrDefaultAsync(employee => employee.Id == request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Deduction {DeductionId} was not updated: employee {EmployeeId} was not found.", request.DeductionId, request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            if (!employee.UpdateDeduction(currentUserService.UserId, request.DeductionId, request.Name, request.Amount, request.EffectiveFrom, request.EffectiveTo))
            {
                logger.LogWarning("Deduction {DeductionId} was not updated: employee {EmployeeId} does not have it.", request.DeductionId, request.EmployeeId);
                throw new NotFoundException("Deduction was not found.");
            }

            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Deduction {DeductionId} of employee {EmployeeId} was updated.", request.DeductionId, employee.Id);
        }
    }
}
