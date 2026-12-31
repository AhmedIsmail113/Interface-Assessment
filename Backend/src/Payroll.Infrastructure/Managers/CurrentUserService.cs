using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Payroll.Application.Constants;
using Payroll.Application.Contracts;

namespace Payroll.Infrastructure.Managers
{
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

        public Guid UserId => Guid.Parse(GetRequiredClaim(ClaimNames.UserId));

        public string Email => GetRequiredClaim(ClaimNames.Email);

        public string Role => GetRequiredClaim(ClaimNames.Role);

        public Guid? EmployeeId => User?.FindFirstValue(ClaimNames.EmployeeId) is string employeeId ? Guid.Parse(employeeId) : null;

        private string GetRequiredClaim(string claimName)
            => User?.FindFirstValue(claimName) ?? throw new UnauthorizedAccessException("User is not authenticated.");
    }
}
