using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Payroll.Api.Controllers;
using Payroll.Domain.Entities;
using Payroll.Domain.Enums;
using Payroll.Infrastructure;
using Payroll.Infrastructure.Managers;

namespace Payroll.UnitTests.Api
{
    public sealed class EmployeesQueryControllerTests : IDisposable
    {
        private static readonly Guid UserId = Guid.NewGuid();
        private static readonly DateOnly March = new(2026, 3, 1);

        private readonly PayrollDbContext dbContext = new(new DbContextOptionsBuilder<PayrollDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        private readonly EmployeesQueryController controller;
        private readonly Employee sara = NewEmployee("Sara Ali");
        private readonly Employee deleted = NewEmployee("Deleted Employee");

        public EmployeesQueryControllerTests()
        {
            controller = new EmployeesQueryController(new Repository<Employee>(dbContext), NullLogger<EmployeesQueryController>.Instance);

            sara.AddAllowance(UserId, "Housing", 2000m, March);
            sara.RemoveAllowance(UserId, sara.AddAllowance(UserId, "Removed", 1m, March).Id);
            sara.AddDeduction(UserId, "Loan", 750m, March, March.AddMonths(5));
            deleted.Delete(UserId);

            dbContext.Employees.AddRange(sara, deleted);
            dbContext.SaveChanges();
            dbContext.ChangeTracker.Clear();
        }

        public void Dispose() => dbContext.Dispose();

        [Fact]
        public void List_leaves_out_deleted_employees()
        {
            Employee employee = Assert.Single(controller.Get());

            Assert.Equal("Sara Ali", employee.FullName);
            Assert.Equal(EmployeeStatus.Active, employee.Status);
        }

        [Fact]
        public void Expanded_employee_has_only_allowances_and_deductions_that_were_not_removed()
        {
            Employee employee = controller.Get()
                .Include(entity => entity.Allowances)
                .Include(entity => entity.Deductions)
                .Single();

            Assert.Equal("Housing", Assert.Single(employee.Allowances).Name);
            Assert.Equal(750m, Assert.Single(employee.Deductions).Amount);
        }

        [Fact]
        public async Task Employee_is_found_by_id()
        {
            var result = Assert.IsType<OkObjectResult>(await controller.Get(sara.Id));

            Assert.Equal(sara.Id, Assert.IsType<Employee>(result.Value).Id);
        }

        [Fact]
        public async Task Deleted_or_unknown_employee_is_not_found()
        {
            Assert.IsType<NotFoundODataResult>(await controller.Get(deleted.Id));
            Assert.IsType<NotFoundODataResult>(await controller.Get(Guid.NewGuid()));
        }

        private static Employee NewEmployee(string fullName)
            => new(UserId, fullName, $"{Guid.NewGuid()}@example.com", "Developer", "IT", new DateOnly(2024, 1, 15), 5000m);
    }
}
