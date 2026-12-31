using Microsoft.Extensions.Options;
using Payroll.Application.Services;
using Payroll.Dtos.Common;

namespace Payroll.UnitTests.Application.Payslips
{
    public class PayrollCalculatorTests
    {
        private readonly PayrollSettings settings = new()
        {
            TaxBrackets =
            [
                new TaxBracket { UpTo = 5000m, Rate = 0m },
                new TaxBracket { UpTo = 10000m, Rate = 0.10m },
                new TaxBracket { Rate = 0.20m }
            ],
            SocialInsuranceRate = 0.11m,
            SocialInsuranceCap = 10000m
        };

        /// <summary>Taxable income and the expected tax.</summary>
        public static TheoryData<decimal, decimal> TaxCases => new()
        {
            { 3000m, 0m },
            { 5000m, 0m },
            { 5001m, 0.10m },
            { 10000m, 500m },
            { 10001m, 500.20m },
            { 14500m, 1400m }
        };

        /// <summary>Base salary and the expected insurance.</summary>
        public static TheoryData<decimal, decimal> InsuranceCases => new()
        {
            { 8000m, 880m },
            { 10000m, 1100m },
            { 10001m, 1100m },
            { 50000m, 1100m }
        };

        [Fact]
        public void Full_payslip_adds_up()
        {
            PayrollResult result = Calculate(12000m, totalAllowances: 2500m, otherDeductions: 300m);

            Assert.Equal(14500m, result.GrossSalary);
            Assert.Equal(1400m, result.IncomeTax);
            Assert.Equal(1100m, result.SocialInsurance);
            Assert.Equal(2800m, result.TotalDeductions);
            Assert.Equal(11700m, result.NetSalary);
        }

        [Fact]
        public void Without_allowances_gross_is_the_base_salary()
        {
            Assert.Equal(8000m, Calculate(8000m).GrossSalary);
        }

        [Theory]
        [MemberData(nameof(TaxCases))]
        public void Each_bracket_taxes_only_its_own_part_of_the_income(decimal income, decimal expectedTax)
        {
            Assert.Equal(expectedTax, Calculate(income).IncomeTax);
        }

        [Fact]
        public void Allowances_are_taxed()
        {
            Assert.Equal(500m, Calculate(4000m, totalAllowances: 6000m).IncomeTax);
        }

        [Theory]
        [MemberData(nameof(InsuranceCases))]
        public void Insurance_stops_growing_at_the_cap(decimal baseSalary, decimal expectedInsurance)
        {
            Assert.Equal(expectedInsurance, Calculate(baseSalary).SocialInsurance);
        }

        [Fact]
        public void Without_a_cap_insurance_uses_the_full_base_salary()
        {
            settings.SocialInsuranceCap = null;

            Assert.Equal(5500m, Calculate(50000m).SocialInsurance);
        }

        [Fact]
        public void Insurance_ignores_allowances()
        {
            Assert.Equal(880m, Calculate(8000m, totalAllowances: 5000m).SocialInsurance);
        }

        [Fact]
        public void Half_a_cent_is_rounded_up()
        {
            // 0.05 x 10% = 0.005
            Assert.Equal(0.01m, Calculate(5000.05m).IncomeTax);
        }

        [Fact]
        public void Tax_is_rounded_once_and_not_per_bracket()
        {
            settings.TaxBrackets =
            [
                new TaxBracket { UpTo = 0.05m, Rate = 0.10m },
                new TaxBracket { Rate = 0.10m }
            ];

            // 0.005 + 0.005 = 0.01. Rounding each bracket first would give 0.02.
            Assert.Equal(0.01m, Calculate(0.10m).IncomeTax);
        }

        [Fact]
        public void Net_is_negative_when_deductions_exceed_gross()
        {
            Assert.Equal(-440m, Calculate(4000m, otherDeductions: 4000m).NetSalary);
        }

        private PayrollResult Calculate(decimal baseSalary, decimal totalAllowances = 0m, decimal otherDeductions = 0m)
            => new PayrollCalculator(Options.Create(settings)).Calculate(baseSalary, totalAllowances, otherDeductions);
    }
}
