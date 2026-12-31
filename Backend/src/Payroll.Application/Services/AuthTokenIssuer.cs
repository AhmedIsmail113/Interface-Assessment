using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Payroll.Application.Contracts;
using Payroll.Dtos.Common;
using Payroll.Domain.Entities;
using Payroll.Dtos.Users;

namespace Payroll.Application.Services
{
    /// <summary>Creates an access token and registers a new refresh token. The caller saves the changes.</summary>
    public class AuthTokenIssuer(UserManager<ApplicationUser> userManager,
                                 IRepository<Employee> employeeRepository,
                                 IRefreshTokenRepository refreshTokenRepository,
                                 IAccessTokenGenerator accessTokenGenerator,
                                 IOptions<JwtSettings> jwtSettings,
                                 TimeProvider timeProvider)
    {
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;

        public async Task<UserTokenDto> IssueAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            if (user.EmployeeId is Guid employeeId && await employeeRepository.GetByIdAsync(employeeId, cancellationToken) is null)
            {
                throw new UnauthorizedAccessException("This account is no longer active.");
            }

            string role = (await userManager.GetRolesAsync(user)).Single();
            DateTimeOffset now = timeProvider.GetUtcNow();
            DateTimeOffset accessTokenExpiresAt = now.AddMinutes(_jwtSettings.AccessTokenMinutes);
            DateTimeOffset refreshTokenExpiresAt = now.AddDays(_jwtSettings.RefreshTokenDays);

            string refreshToken = RefreshTokenValue.Create();
            refreshTokenRepository.Add(new RefreshToken(user.Id, RefreshTokenValue.Hash(refreshToken), now, refreshTokenExpiresAt));

            return new UserTokenDto
            {
                Id = user.Id,
                Email = user.Email!,
                Role = role,
                EmployeeId = user.EmployeeId,
                Token = accessTokenGenerator.Generate(user, role, now, accessTokenExpiresAt),
                RefreshToken = refreshToken,
                ExpiryDate = accessTokenExpiresAt
            };
        }
    }
}
