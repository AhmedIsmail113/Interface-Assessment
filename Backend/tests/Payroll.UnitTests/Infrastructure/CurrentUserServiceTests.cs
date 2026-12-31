using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Payroll.Application.Constants;
using Payroll.Infrastructure.Managers;

namespace Payroll.UnitTests.Infrastructure
{
    public class CurrentUserServiceTests
    {
        private static readonly Guid UserId = Guid.NewGuid();
        private static readonly Guid EmployeeId = Guid.NewGuid();

        [Fact]
        public void Reads_the_user_from_the_token_claims()
        {
            CurrentUserService service = CreateService(
                new(ClaimNames.UserId, UserId.ToString()),
                new(ClaimNames.Email, "sara@example.com"),
                new(ClaimNames.Role, RoleNames.Employee),
                new(ClaimNames.EmployeeId, EmployeeId.ToString()));

            Assert.True(service.IsAuthenticated);
            Assert.Equal(UserId, service.UserId);
            Assert.Equal("sara@example.com", service.Email);
            Assert.Equal(RoleNames.Employee, service.Role);
            Assert.Equal(EmployeeId, service.EmployeeId);
        }

        [Fact]
        public void Employee_id_is_null_for_a_user_who_is_not_on_the_payroll()
        {
            Assert.Null(CreateService(new Claim(ClaimNames.UserId, UserId.ToString())).EmployeeId);
        }

        [Fact]
        public void Reading_the_user_without_a_login_is_refused()
        {
            var service = new CurrentUserService(new HttpContextAccessor { HttpContext = new DefaultHttpContext() });

            Assert.False(service.IsAuthenticated);
            Assert.Throws<UnauthorizedAccessException>(() => service.UserId);
        }

        private static CurrentUserService CreateService(params Claim[] claims)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
            return new CurrentUserService(new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = user } });
        }
    }
}
