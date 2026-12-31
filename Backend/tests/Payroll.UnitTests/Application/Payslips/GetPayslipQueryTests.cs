using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Payroll.Application.Constants;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Application.Features.Payslips.Queries.GetPayslip;
using Payroll.Application.Services;
using Payroll.Domain.Entities;
using Payroll.Domain.Enums;
using Payroll.Dtos.Common;
using Payroll.Dtos.Payslips;
using Payroll.Infrastructure;
using Payroll.Infrastructure.Managers;
using Payroll.UnitTests.TestSupport;

namespace Payroll.UnitTests.Application.Payslips
{
    public sealed class GetPayslipQueryTests : IDisposable
    {
        private static readonly Guid UserId = Guid.NewGuid();
        private static readonly DateTimeOffset Now = new(2026, 5, 10, 9, 0, 0, TimeSpan.Zero);

        private readonly PayrollDbContext dbContext = new(new DbContextOptionsBuilder<PayrollDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        private readonly ICurrentUserService currentUserService = Substitute.For<ICurrentUserService>();

        public GetPayslipQueryTests() => currentUserService.Role.Returns(RoleNames.Hr);

        public void Dispose() => dbContext.Dispose();

        [Fact]
        public async Task Payslip_shows_every_line_and_adds_up()
        {
            Employee employee = NewEmployee();
            employee.AddAllowance(UserId, "Housing", 2500m, new DateOnly(2026, 1, 1));
            employee.AddDeduction(UserId, "Loan", 750m, new DateOnly(2026, 3, 1));

            PayslipDto payslip = await GetPayslipAsync(await SaveAsync(employee), "2026-03");

            Assert.Equal(new DateOnly(2026, 3, 1), payslip.Month);
            Assert.Equal(12000m, payslip.BaseSalary);
            Assert.Equal([("Housing", 2500m)], LinesOf(payslip.Allowances));
            Assert.Equal(14500m, payslip.GrossSalary);
            Assert.Equal([("Income tax", 1400m), ("Social insurance", 1100m), ("Loan", 750m)], LinesOf(payslip.Deductions));
            Assert.Equal(3250m, payslip.TotalDeductions);
            Assert.Equal(11250m, payslip.NetSalary);
        }

        [Theory]
        [InlineData("2026-01", 0)]
        [InlineData("2026-02", 1)]
        [InlineData("2026-03", 1)]
        [InlineData("2026-04", 0)]
        public async Task Allowances_and_deductions_count_only_in_their_months(string month, int expectedCount)
        {
            Employee employee = NewEmployee();
            employee.AddAllowance(UserId, "Bonus", 1000m, new DateOnly(2026, 2, 1), new DateOnly(2026, 3, 1));
            employee.AddDeduction(UserId, "Loan", 500m, new DateOnly(2026, 2, 1), new DateOnly(2026, 3, 1));

            PayslipDto payslip = await GetPayslipAsync(await SaveAsync(employee), month);

            Assert.Equal(expectedCount, payslip.Allowances.Count);
            Assert.Equal(expectedCount, payslip.Deductions.Count(line => line.Name == "Loan"));
        }

        [Fact]
        public async Task Employee_can_see_only_their_own_payslip()
        {
            Guid ownId = await SaveAsync(NewEmployee());
            Guid otherId = await SaveAsync(NewEmployee());
            currentUserService.Role.Returns(RoleNames.Employee);
            currentUserService.EmployeeId.Returns(ownId);

            Assert.Equal(ownId, (await GetPayslipAsync(ownId, "2026-03")).EmployeeId);
            await Assert.ThrowsAsync<ForbiddenException>(() => GetPayslipAsync(otherId, "2026-03"));
        }

        [Fact]
        public async Task User_without_an_employee_cannot_see_payslips()
        {
            Guid id = await SaveAsync(NewEmployee());
            currentUserService.Role.Returns(RoleNames.Employee);
            currentUserService.EmployeeId.Returns((Guid?)null);

            await Assert.ThrowsAsync<ForbiddenException>(() => GetPayslipAsync(id, "2026-03"));
        }

        [Fact]
        public async Task Unknown_employee_is_not_found()
        {
            await Assert.ThrowsAsync<NotFoundException>(() => GetPayslipAsync(Guid.NewGuid(), "2026-03"));
        }

        [Fact]
        public async Task Inactive_employee_has_no_payslip()
        {
            Guid id = await SaveAsync(NewEmployee(status: EmployeeStatus.Inactive));

            await Assert.ThrowsAsync<BusinessRuleException>(() => GetPayslipAsync(id, "2026-03"));
        }

        [Fact]
        public async Task Month_of_hiring_is_paid_in_full_but_not_the_month_before()
        {
            Guid id = await SaveAsync(NewEmployee(hireDate: new DateOnly(2026, 2, 20)));

            Assert.Equal(12000m, (await GetPayslipAsync(id, "2026-02")).GrossSalary);
            await Assert.ThrowsAsync<BusinessRuleException>(() => GetPayslipAsync(id, "2026-01"));
        }

        [Fact]
        public async Task Current_month_is_allowed_but_not_the_next_one()
        {
            Guid id = await SaveAsync(NewEmployee());

            Assert.Equal(12000m, (await GetPayslipAsync(id, "2026-05")).GrossSalary);
            await Assert.ThrowsAsync<BusinessRuleException>(() => GetPayslipAsync(id, "2026-06"));
        }

        [Fact]
        public async Task Deductions_can_use_the_whole_salary_but_not_more()
        {
            // 12000 gross - 900 tax - 1100 insurance leaves 10000.
            Employee employee = NewEmployee();
            employee.AddDeduction(UserId, "Loan", 10000m, new DateOnly(2026, 3, 1));
            employee.AddDeduction(UserId, "Damage", 0.01m, new DateOnly(2026, 4, 1));
            Guid id = await SaveAsync(employee);

            Assert.Equal(0m, (await GetPayslipAsync(id, "2026-03")).NetSalary);
            await Assert.ThrowsAsync<BusinessRuleException>(() => GetPayslipAsync(id, "2026-04"));
        }

        [Theory]
        [InlineData("2026-03", true)]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("2026-13", false)]
        [InlineData("2026-3", false)]
        [InlineData("03-2026", false)]
        [InlineData("2026-03-15", false)]
        public void Month_must_have_the_right_format(string? month, bool isValid)
        {
            Assert.Equal(isValid, new GetPayslipQueryValidator().Validate(new GetPayslipQuery(Guid.NewGuid(), month!)).IsValid);
        }

        private Task<PayslipDto> GetPayslipAsync(Guid employeeId, string month)
        {
            var settings = new PayrollSettings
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
            var handler = new GetPayslipQueryHandler(new Repository<Employee>(dbContext),
                                                     currentUserService,
                                                     new PayrollCalculator(Options.Create(settings)),
                                                     new FixedTimeProvider(Now),
                                                     NullLogger<GetPayslipQueryHandler>.Instance);

            return handler.Handle(new GetPayslipQuery(employeeId, month), CancellationToken.None);
        }

        private async Task<Guid> SaveAsync(Employee employee)
        {
            dbContext.Employees.Add(employee);
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();
            return employee.Id;
        }

        private static Employee NewEmployee(DateOnly? hireDate = null, EmployeeStatus status = EmployeeStatus.Active)
            => new(UserId, "Sara Ali", $"{Guid.NewGuid()}@example.com", "Developer", "IT", hireDate ?? new DateOnly(2024, 1, 15), 12000m, status);

        private static IEnumerable<(string, decimal)> LinesOf(IEnumerable<PayslipLineDto> lines) => lines.Select(line => (line.Name, line.Amount));
    }
}
