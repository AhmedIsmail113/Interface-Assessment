using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.DeleteDeduction
{
    public class DeleteDeductionCommandHandler(IRepository<Employee> employeeRepository,
                                               ICurrentUserService currentUserService,
                                               ILogger<DeleteDeductionCommandHandler> logger) : IRequestHandler<DeleteDeductionCommand>
    {
        public async Task Handle(DeleteDeductionCommand request, CancellationToken cancellationToken)
        {
            Employee? employee = await employeeRepository.GetAll()
                .Include(employee => employee.Deductions)
                .FirstOrDefaultAsync(employee => employee.Id == request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Deduction {DeductionId} was not deleted: employee {EmployeeId} was not found.", request.DeductionId, request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            if (!employee.RemoveDeduction(currentUserService.UserId, request.DeductionId))
            {
                logger.LogWarning("Deduction {DeductionId} was not deleted: employee {EmployeeId} does not have it.", request.DeductionId, request.EmployeeId);
                throw new NotFoundException("Deduction was not found.");
            }

            await employeeRepository.UpdateAsync(employee, cancellationToken);

            logger.LogInformation("Deduction {DeductionId} of employee {EmployeeId} was deleted.", request.DeductionId, employee.Id);
        }
    }
}
