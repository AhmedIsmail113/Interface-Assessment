using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Application.Features.Employees.Commands.AddEmployee;
using Payroll.Application.Features.Employees.Commands.DeleteEmployee;
using Payroll.Application.Features.Employees.Commands.UpdateEmployee;
using Payroll.Domain.Entities;
using Payroll.Domain.Enums;
using Payroll.Infrastructure;
using Payroll.Infrastructure.Managers;

namespace Payroll.UnitTests.Application.Employees
{
    public sealed class EmployeeCommandHandlerTests : IDisposable
    {
        private static readonly Guid HrUserId = Guid.NewGuid();
        private static readonly DateOnly HireDate = new(2024, 1, 15);

        private readonly PayrollDbContext dbContext = new(new DbContextOptionsBuilder<PayrollDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        private readonly Repository<Employee> repository;
        private readonly ICurrentUserService currentUserService = Substitute.For<ICurrentUserService>();

        public EmployeeCommandHandlerTests()
        {
            repository = new Repository<Employee>(dbContext);
            currentUserService.UserId.Returns(HrUserId);
        }

        public void Dispose() => dbContext.Dispose();

        [Fact]
        public async Task Add_saves_the_employee_with_its_creator()
        {
            Guid id = await AddAsync("Sara@Example.com");

            Employee employee = await dbContext.Employees.SingleAsync();
            Assert.Equal(id, employee.Id);
            Assert.Equal("sara@example.com", employee.Email);
            Assert.Equal(HrUserId, employee.CreatorUserId);
        }

        [Fact]
        public async Task Add_refuses_an_email_in_use_even_with_different_casing()
        {
            await AddAsync("sara@example.com");

            await Assert.ThrowsAsync<AlreadyExistsException>(() => AddAsync("SARA@example.com"));
        }

        [Fact]
        public async Task Add_can_reuse_the_email_of_a_deleted_employee()
        {
            await DeleteAsync(await AddAsync("sara@example.com"));

            await AddAsync("sara@example.com");

            Assert.Equal(1, await dbContext.Employees.CountAsync());
        }

        [Fact]
        public async Task Update_saves_the_changes_and_can_keep_the_same_email()
        {
            Guid id = await AddAsync("sara@example.com");

            await UpdateAsync(id, "sara@example.com");

            Employee employee = await dbContext.Employees.SingleAsync();
            Assert.Equal("New Name", employee.FullName);
            Assert.Equal(EmployeeStatus.Inactive, employee.Status);
            Assert.Equal(HrUserId, employee.ModifierUserId);
        }

        [Fact]
        public async Task Update_refuses_the_email_of_another_employee()
        {
            await AddAsync("omar@example.com");
            Guid id = await AddAsync("sara@example.com");

            await Assert.ThrowsAsync<AlreadyExistsException>(() => UpdateAsync(id, "OMAR@example.com"));
        }

        [Fact]
        public async Task Delete_hides_the_employee_but_keeps_the_record()
        {
            Guid id = await AddAsync("sara@example.com");

            await DeleteAsync(id);

            Assert.Empty(await dbContext.Employees.ToListAsync());
            Employee deleted = await dbContext.Employees.IgnoreQueryFilters().SingleAsync();
            Assert.Equal(HrUserId, deleted.DeletingUserId);
        }

        [Fact]
        public async Task Update_and_delete_report_an_unknown_employee()
        {
            await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(Guid.NewGuid(), "sara@example.com"));
            await Assert.ThrowsAsync<NotFoundException>(() => DeleteAsync(Guid.NewGuid()));
        }

        private Task<Guid> AddAsync(string email)
            => new AddEmployeeCommandHandler(repository, currentUserService, NullLogger<AddEmployeeCommandHandler>.Instance)
                .Handle(new AddEmployeeCommand("Sara Ali", email, "Developer", "IT", HireDate, 5000m, EmployeeStatus.Active), CancellationToken.None);

        private Task UpdateAsync(Guid id, string email)
            => new UpdateEmployeeCommandHandler(repository, currentUserService, NullLogger<UpdateEmployeeCommandHandler>.Instance)
                .Handle(new UpdateEmployeeCommand(id, "New Name", email, "Lead", "HR", HireDate, 6000m, EmployeeStatus.Inactive), CancellationToken.None);

        private Task DeleteAsync(Guid id)
            => new DeleteEmployeeCommandHandler(repository, currentUserService, NullLogger<DeleteEmployeeCommandHandler>.Instance)
                .Handle(new DeleteEmployeeCommand(id), CancellationToken.None);
    }
}
