using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Payroll.Application.Constants;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Seeding
{
    public class DatabaseInitializer(PayrollDbContext dbContext,
                                     UserManager<ApplicationUser> userManager,
                                     RoleManager<IdentityRole<Guid>> roleManager,
                                     IOptions<SeedDataOptions> seedDataOptions,
                                     ILogger<DatabaseInitializer> logger)
    {
        private const string HrEmail = "hr@example.com";

        private readonly SeedDataOptions _seedData = seedDataOptions.Value;

        public async Task InitializeAsync()
        {
            await dbContext.Database.MigrateAsync();
            await EnsureRoleAsync(RoleNames.Hr);
            await EnsureRoleAsync(RoleNames.Employee);

            if (_seedData.Enabled)
            {
                await SeedDemoDataAsync();
            }
        }

        private async Task SeedDemoDataAsync()
        {
            ApplicationUser hrUser = await EnsureUserAsync(HrEmail, _seedData.HrPassword, RoleNames.Hr);

            if (!await dbContext.Employees.IgnoreQueryFilters().AnyAsync())
            {
                IReadOnlyList<Employee> employees = SeedEmployees.Create(hrUser.Id);
                dbContext.Employees.AddRange(employees);
                await dbContext.SaveChangesAsync();
                logger.LogInformation("Seeded {EmployeeCount} employees.", employees.Count);
            }

            await EnsureEmployeeUserAsync(SeedEmployees.SaraEmail);
            await EnsureEmployeeUserAsync(SeedEmployees.OmarEmail);
        }

        private async Task EnsureEmployeeUserAsync(string email)
        {
            Employee? employee = await dbContext.Employees.FirstOrDefaultAsync(employee => employee.Email == email);
            if (employee is not null)
            {
                await EnsureUserAsync(email, _seedData.EmployeePassword, RoleNames.Employee, employee.Id);
            }
        }

        private async Task EnsureRoleAsync(string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole<Guid>(roleName)), $"create role {roleName}");
            }
        }

        private async Task<ApplicationUser> EnsureUserAsync(string email, string password, string roleName, Guid? employeeId = null)
        {
            ApplicationUser? user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new ApplicationUser(email, employeeId);
                EnsureSucceeded(await userManager.CreateAsync(user, password), $"create user {email}");
                logger.LogInformation("Seeded user {UserId} with role {RoleName}.", user.Id, roleName);
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                EnsureSucceeded(await userManager.AddToRoleAsync(user, roleName), $"add user {email} to role {roleName}");
            }

            return user;
        }

        private static void EnsureSucceeded(IdentityResult result, string action)
        {
            if (!result.Succeeded)
            {
                string errors = string.Join(" ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not {action}: {errors}");
            }
        }
    }
}
