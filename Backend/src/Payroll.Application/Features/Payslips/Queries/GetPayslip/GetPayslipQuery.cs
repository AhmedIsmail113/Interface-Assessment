using MediatR;
using Payroll.Dtos.Payslips;

namespace Payroll.Application.Features.Payslips.Queries.GetPayslip
{
    public class GetPayslipQuery(Guid employeeId, string month) : IRequest<PayslipDto>
    {
        public const string MonthFormat = "yyyy-MM";

        public Guid EmployeeId { get; } = employeeId;
        public string Month { get; } = month;
    }
}
