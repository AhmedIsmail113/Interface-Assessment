namespace Payroll.Application.Services
{
    public class PayrollResult
    {
        public required decimal GrossSalary { get; init; }
        public required decimal IncomeTax { get; init; }
        public required decimal SocialInsurance { get; init; }
        public required decimal TotalDeductions { get; init; }
        public required decimal NetSalary { get; init; }
    }
}
