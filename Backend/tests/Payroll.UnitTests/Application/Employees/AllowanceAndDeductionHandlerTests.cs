using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Payroll.Application.Contracts;
using Payroll.Application.Exceptions;
using Payroll.Application.Features.Employees.Commands.AddAllowance;
using Payroll.Application.Features.Employees.Commands.AddDeduction;
using Payroll.Application.Features.Employees.Commands.DeleteAllowance;
using Payroll.Application.Features.Employees.Commands.DeleteDeduction;
using Payroll.Application.Features.Employees.Commands.UpdateAllowance;
using Payroll.Application.Features.Employees.Commands.UpdateDeduction;
using Payroll.Domain.Entities;
using Payroll.Infrastructure;
using Payroll.Infrastructure.Managers;

namespace Payroll.UnitTests.Application.Employees
{
    public sealed class AllowanceAndDeductionHandlerTests : IDisposable
    {
        private static readonly Guid HrUserId = Guid.NewGuid();
        private static readonly DateOnly March = new(2026, 3, 1);

        private readonly PayrollDbContext dbContext = new(new DbContextOptionsBuilder<PayrollDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        private readonly Repository<Employee> repository;
        private readonly ICurrentUserService currentUserService = Substitute.For<ICurrentUserService>();
        private readonly Employee employee = NewEmployee("sara@example.com");
        private readonly Employee otherEmployee = NewEmployee("omar@example.com");

        public AllowanceAndDeductionHandlerTests()
        {
            repository = new Repository<Employee>(dbContext);
            currentUserService.UserId.Returns(HrUserId);
            dbContext.Employees.AddRange(employee, otherEmployee);
            dbContext.SaveChanges();
        }

        public void Dispose() => dbContext.Dispose();

        [Fact]
        public async Task Allowance_is_added_updated_and_deleted()
        {
            Guid id = await new AddAllowanceCommandHandler(repository, currentUserService, NullLogger<AddAllowanceCommandHandler>.Instance)
                .Handle(new AddAllowanceCommand(employee.Id, "Old", 100m, March, null), CancellationToken.None);
            dbContext.ChangeTracker.Clear();
            EmployeeAllowance added = await dbContext.Set<EmployeeAllowance>().SingleAsync();
            Assert.Equal((id, employee.Id, HrUserId), (added.Id, added.EmployeeId, added.CreatorUserId));

            dbContext.ChangeTracker.Clear();
            await UpdateAllowanceAsync(employee.Id, id);
            dbContext.ChangeTracker.Clear();
            EmployeeAllowance updated = await dbContext.Set<EmployeeAllowance>().SingleAsync();
            Assert.Equal(("New", 250m, March.AddMonths(2)), (updated.Name, updated.Amount, updated.EffectiveTo));
            Assert.Equal(HrUserId, updated.ModifierUserId);

            dbContext.ChangeTracker.Clear();
            await DeleteAllowanceAsync(employee.Id, id);
            dbContext.ChangeTracker.Clear();
            Assert.Empty(await dbContext.Set<EmployeeAllowance>().ToListAsync());
            EmployeeAllowance deleted = await dbContext.Set<EmployeeAllowance>().IgnoreQueryFilters().SingleAsync();
            Assert.Equal(HrUserId, deleted.DeletingUserId);
        }

        [Fact]
        public async Task Allowance_of_another_or_unknown_employee_is_not_found()
        {
            Guid id = employee.AddAllowance(HrUserId, "Old", 100m, March).Id;
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();

            await Assert.ThrowsAsync<NotFoundException>(() => UpdateAllowanceAsync(otherEmployee.Id, id));
            await Assert.ThrowsAsync<NotFoundException>(() => DeleteAllowanceAsync(otherEmployee.Id, id));
            await Assert.ThrowsAsync<NotFoundException>(() => UpdateAllowanceAsync(Guid.NewGuid(), id));
            await Assert.ThrowsAsync<NotFoundException>(() => DeleteAllowanceAsync(Guid.NewGuid(), id));
            await Assert.ThrowsAsync<NotFoundException>(() => new AddAllowanceCommandHandler(repository, currentUserService, NullLogger<AddAllowanceCommandHandler>.Instance)
                .Handle(new AddAllowanceCommand(Guid.NewGuid(), "Old", 100m, March, null), CancellationToken.None));
        }

        [Fact]
        public async Task Deduction_is_added_updated_and_deleted()
        {
            Guid id = await new AddDeductionCommandHandler(repository, currentUserService, NullLogger<AddDeductionCommandHandler>.Instance)
                .Handle(new AddDeductionCommand(employee.Id, "Old", 100m, March, null), CancellationToken.None);
            dbContext.ChangeTracker.Clear();
            EmployeeDeduction added = await dbContext.Set<EmployeeDeduction>().SingleAsync();
            Assert.Equal((id, employee.Id, HrUserId), (added.Id, added.EmployeeId, added.CreatorUserId));

            dbContext.ChangeTracker.Clear();
            await UpdateDeductionAsync(employee.Id, id);
            dbContext.ChangeTracker.Clear();
            EmployeeDeduction updated = await dbContext.Set<EmployeeDeduction>().SingleAsync();
            Assert.Equal(("New", 250m, March.AddMonths(2)), (updated.Name, updated.Amount, updated.EffectiveTo));
            Assert.Equal(HrUserId, updated.ModifierUserId);

            dbContext.ChangeTracker.Clear();
            await DeleteDeductionAsync(employee.Id, id);
            dbContext.ChangeTracker.Clear();
            Assert.Empty(await dbContext.Set<EmployeeDeduction>().ToListAsync());
            EmployeeDeduction deleted = await dbContext.Set<EmployeeDeduction>().IgnoreQueryFilters().SingleAsync();
            Assert.Equal(HrUserId, deleted.DeletingUserId);
        }

        [Fact]
        public async Task Deduction_of_another_or_unknown_employee_is_not_found()
        {
            Guid id = employee.AddDeduction(HrUserId, "Old", 100m, March).Id;
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();

            await Assert.ThrowsAsync<NotFoundException>(() => UpdateDeductionAsync(otherEmployee.Id, id));
            await Assert.ThrowsAsync<NotFoundException>(() => DeleteDeductionAsync(otherEmployee.Id, id));
            await Assert.ThrowsAsync<NotFoundException>(() => UpdateDeductionAsync(Guid.NewGuid(), id));
            await Assert.ThrowsAsync<NotFoundException>(() => DeleteDeductionAsync(Guid.NewGuid(), id));
            await Assert.ThrowsAsync<NotFoundException>(() => new AddDeductionCommandHandler(repository, currentUserService, NullLogger<AddDeductionCommandHandler>.Instance)
                .Handle(new AddDeductionCommand(Guid.NewGuid(), "Old", 100m, March, null), CancellationToken.None));
        }

        private Task UpdateAllowanceAsync(Guid employeeId, Guid id)
            => new UpdateAllowanceCommandHandler(repository, currentUserService, NullLogger<UpdateAllowanceCommandHandler>.Instance)
                .Handle(new UpdateAllowanceCommand(employeeId, id, "New", 250m, March, March.AddMonths(2)), CancellationToken.None);

        private Task DeleteAllowanceAsync(Guid employeeId, Guid id)
            => new DeleteAllowanceCommandHandler(repository, currentUserService, NullLogger<DeleteAllowanceCommandHandler>.Instance)
                .Handle(new DeleteAllowanceCommand(employeeId, id), CancellationToken.None);

        private Task UpdateDeductionAsync(Guid employeeId, Guid id)
            => new UpdateDeductionCommandHandler(repository, currentUserService, NullLogger<UpdateDeductionCommandHandler>.Instance)
                .Handle(new UpdateDeductionCommand(employeeId, id, "New", 250m, March, March.AddMonths(2)), CancellationToken.None);

        private Task DeleteDeductionAsync(Guid employeeId, Guid id)
            => new DeleteDeductionCommandHandler(repository, currentUserService, NullLogger<DeleteDeductionCommandHandler>.Instance)
                .Handle(new DeleteDeductionCommand(employeeId, id), CancellationToken.None);

        private static Employee NewEmployee(string email)
            => new(HrUserId, "Test Employee", email, "Developer", "IT", new DateOnly(2024, 1, 15), 5000m);
    }
}
