namespace Payroll.Dtos.Payslips
{
    public class PayslipLineDto
    {
        public required string Name { get; init; }
        public required decimal Amount { get; init; }
    }
}
