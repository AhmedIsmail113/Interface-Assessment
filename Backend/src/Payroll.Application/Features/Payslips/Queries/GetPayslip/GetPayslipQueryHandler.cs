using System.Globalization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Payroll.Application.Constants;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Application.Services;
using Payroll.Domain.Entities;
using Payroll.Domain.Enums;
using Payroll.Dtos.Payslips;

namespace Payroll.Application.Features.Payslips.Queries.GetPayslip
{
    public class GetPayslipQueryHandler(IRepository<Employee> employeeRepository,
                                        ICurrentUserService currentUserService,
                                        PayrollCalculator payrollCalculator,
                                        TimeProvider timeProvider,
                                        ILogger<GetPayslipQueryHandler> logger) : IRequestHandler<GetPayslipQuery, PayslipDto>
    {
        public async Task<PayslipDto> Handle(GetPayslipQuery request, CancellationToken cancellationToken)
        {
            if (currentUserService.Role != RoleNames.Hr && currentUserService.EmployeeId != request.EmployeeId)
            {
                logger.LogWarning("User {UserId} is not allowed to see the payslip of employee {EmployeeId}.", currentUserService.UserId, request.EmployeeId);
                throw new ForbiddenException("You can only see your own payslips.");
            }

            Employee? employee = await employeeRepository.GetAll()
                .Include(employee => employee.Allowances)
                .Include(employee => employee.Deductions)
                .FirstOrDefaultAsync(employee => employee.Id == request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                logger.LogWarning("Payslip was not created: employee {EmployeeId} was not found.", request.EmployeeId);
                throw new NotFoundException("Employee was not found.");
            }

            // The first day of the requested month.
            DateOnly month = DateOnly.ParseExact(request.Month, GetPayslipQuery.MonthFormat, CultureInfo.InvariantCulture);
            CheckPayslipIsAllowed(employee, month);

            List<PayslipLineDto> allowances = employee.Allowances
                .Where(allowance => allowance.IsEffectiveIn(month))
                .Select(allowance => NewLine(allowance.Name, allowance.Amount))
                .ToList();
            List<PayslipLineDto> otherDeductions = employee.Deductions
                .Where(deduction => deduction.IsEffectiveIn(month))
                .Select(deduction => NewLine(deduction.Name, deduction.Amount))
                .ToList();

            PayrollResult payroll = payrollCalculator.Calculate(employee.BaseMonthlySalary,
                                                                allowances.Sum(line => line.Amount),
                                                                otherDeductions.Sum(line => line.Amount));
            if (payroll.NetSalary < 0)
            {
                logger.LogWarning("Payslip of employee {EmployeeId} for {Month} was not created: deductions exceed the gross salary.", employee.Id, request.Month);
                throw new BusinessRuleException("The deductions for this month are more than the gross salary.");
            }

            return new PayslipDto
            {
                EmployeeId = employee.Id,
                EmployeeFullName = employee.FullName,
                JobTitle = employee.JobTitle,
                Department = employee.Department,
                Month = month,
                BaseSalary = employee.BaseMonthlySalary,
                Allowances = allowances,
                GrossSalary = payroll.GrossSalary,
                Deductions =
                [
                    NewLine("Income tax", payroll.IncomeTax),
                    NewLine("Social insurance", payroll.SocialInsurance),
                    .. otherDeductions
                ],
                TotalDeductions = payroll.TotalDeductions,
                NetSalary = payroll.NetSalary
            };
        }

        private void CheckPayslipIsAllowed(Employee employee, DateOnly month)
        {
            if (employee.Status != EmployeeStatus.Active)
            {
                throw new BusinessRuleException("Payslips are not available for inactive employees.");
            }

            // The month of hiring is allowed and paid in full.
            if (month < FirstDayOfMonth(employee.HireDate))
            {
                throw new BusinessRuleException("The month is before the employee was hired.");
            }

            if (month > FirstDayOfMonth(DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)))
            {
                throw new BusinessRuleException("The month cannot be in the future.");
            }
        }

        private static DateOnly FirstDayOfMonth(DateOnly date) => new(date.Year, date.Month, 1);

        private static PayslipLineDto NewLine(string name, decimal amount) => new() { Name = name, Amount = amount };
    }
}
