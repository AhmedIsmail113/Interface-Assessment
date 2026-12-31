using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Services;
using Payroll.Domain.Entities;
using Payroll.Dtos.Users;

namespace Payroll.Application.Features.Users.Commands.Login
{
    public class LoginCommandHandler(UserManager<ApplicationUser> userManager,
                                     AuthTokenIssuer authTokenIssuer,
                                     IRefreshTokenRepository refreshTokenRepository,
                                     ILogger<LoginCommandHandler> logger) : IRequestHandler<LoginCommand, UserTokenDto>
    {
        // The same message for every failure, so callers cannot find out which emails exist or are locked.
        private const string LoginFailedMessage = "Email or password is incorrect.";

        public async Task<UserTokenDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            ApplicationUser? user = await userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                logger.LogWarning("Login failed: unknown email.");
                throw new UnauthorizedAccessException(LoginFailedMessage);
            }

            if (await userManager.IsLockedOutAsync(user))
            {
                logger.LogWarning("Login refused: user {UserId} is locked out.", user.Id);
                throw new UnauthorizedAccessException(LoginFailedMessage);
            }

            if (!await userManager.CheckPasswordAsync(user, request.Password))
            {
                await userManager.AccessFailedAsync(user);
                logger.LogWarning("Login failed: wrong password for user {UserId}.", user.Id);
                throw new UnauthorizedAccessException(LoginFailedMessage);
            }

            await userManager.ResetAccessFailedCountAsync(user);
            UserTokenDto tokens = await authTokenIssuer.IssueAsync(user, cancellationToken);
            await refreshTokenRepository.TrySaveChangesAsync(cancellationToken);

            logger.LogInformation("User {UserId} logged in.", user.Id);
            return tokens;
        }
    }
}
