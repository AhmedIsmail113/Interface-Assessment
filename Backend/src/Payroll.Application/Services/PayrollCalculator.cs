using Microsoft.Extensions.Options;
using Payroll.Dtos.Common;

namespace Payroll.Application.Services
{
    public class PayrollCalculator(IOptions<PayrollSettings> options)
    {
        private readonly PayrollSettings settings = options.Value;

        public PayrollResult Calculate(decimal baseSalary, decimal totalAllowances, decimal otherDeductions)
        {
            decimal grossSalary = baseSalary + totalAllowances;
            decimal incomeTax = CalculateIncomeTax(grossSalary);
            decimal socialInsurance = CalculateSocialInsurance(baseSalary);
            decimal totalDeductions = incomeTax + socialInsurance + otherDeductions;

            return new PayrollResult
            {
                GrossSalary = grossSalary,
                IncomeTax = incomeTax,
                SocialInsurance = socialInsurance,
                TotalDeductions = totalDeductions,
                NetSalary = grossSalary - totalDeductions
            };
        }

        // Each bracket taxes only the part of the income that falls inside it.
        private decimal CalculateIncomeTax(decimal taxableIncome)
        {
            decimal tax = 0;
            decimal lowerLimit = 0;

            foreach (TaxBracket bracket in settings.TaxBrackets)
            {
                if (taxableIncome <= lowerLimit)
                {
                    break;
                }

                decimal upperLimit = Math.Min(taxableIncome, bracket.UpTo ?? taxableIncome);
                tax += (upperLimit - lowerLimit) * bracket.Rate;
                lowerLimit = upperLimit;
            }

            return RoundMoney(tax);
        }

        // Insurance is based on the base salary only, not on the allowances.
        private decimal CalculateSocialInsurance(decimal baseSalary)
        {
            decimal insurableSalary = Math.Min(baseSalary, settings.SocialInsuranceCap ?? baseSalary);
            return RoundMoney(insurableSalary * settings.SocialInsuranceRate);
        }

        private static decimal RoundMoney(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }
}
