using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NSubstitute;
using Payroll.Application.Constants;
using Payroll.Application.Contracts;
using Payroll.Application.Services;
using Payroll.Dtos.Common;
using Payroll.Domain.Entities;
using Payroll.UnitTests.TestSupport;

namespace Payroll.UnitTests.Application.Users
{
    internal class AuthTestContext
    {
        public static readonly DateTimeOffset Now = new(2026, 3, 10, 9, 0, 0, TimeSpan.Zero);

        public AuthTestContext()
        {
            UserManager = Substitute.For<UserManager<ApplicationUser>>(
                Substitute.For<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null);
            UserManager.FindByEmailAsync(User.Email!).Returns(User);
            UserManager.FindByIdAsync(User.Id.ToString()).Returns(User);
            UserManager.GetRolesAsync(User).Returns([RoleNames.Employee]);

            var employee = new Employee(Guid.NewGuid(), "Sara Ali", User.Email!, "Developer", "IT", new DateOnly(2024, 1, 15), 5000m);
            EmployeeRepository.GetByIdAsync(User.EmployeeId!.Value, Arg.Any<CancellationToken>()).Returns(employee);
            RefreshTokenRepository.TrySaveChangesAsync(Arg.Any<CancellationToken>()).Returns(true);

            var jwtSettings = Options.Create(new JwtSettings { AccessTokenMinutes = 15, RefreshTokenDays = 7 });
            TokenIssuer = new AuthTokenIssuer(UserManager, EmployeeRepository, RefreshTokenRepository,
                Substitute.For<IAccessTokenGenerator>(), jwtSettings, TimeProvider);
        }

        public ApplicationUser User { get; } = new("sara@example.com", Guid.NewGuid());
        public UserManager<ApplicationUser> UserManager { get; }
        public IRepository<Employee> EmployeeRepository { get; } = Substitute.For<IRepository<Employee>>();
        public IRefreshTokenRepository RefreshTokenRepository { get; } = Substitute.For<IRefreshTokenRepository>();
        public TimeProvider TimeProvider { get; } = new FixedTimeProvider(Now);
        public AuthTokenIssuer TokenIssuer { get; }

        public RefreshToken StoreToken(string value, DateTimeOffset? expiresOn = null)
        {
            var token = new RefreshToken(User.Id, RefreshTokenValue.Hash(value), Now.AddDays(-1), expiresOn ?? Now.AddDays(6));
            RefreshTokenRepository.FindByHashAsync(token.TokenHash, Arg.Any<CancellationToken>()).Returns(token);
            return token;
        }
    }
}
