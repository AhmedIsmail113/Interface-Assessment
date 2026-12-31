using System.Globalization;
using FluentValidation;

namespace Payroll.Application.Features.Payslips.Queries.GetPayslip
{
    public class GetPayslipQueryValidator : AbstractValidator<GetPayslipQuery>
    {
        public GetPayslipQueryValidator()
        {
            RuleFor(query => query.Month)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Month is required.")
                .Must(month => DateOnly.TryParseExact(month, GetPayslipQuery.MonthFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                .WithMessage("Month must have the format yyyy-MM, for example 2026-03.");
        }
    }
}
