using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Payroll.Application.Contracts;
using Payroll.Application.Services;
using Payroll.Domain.Entities;
using Payroll.Dtos.Users;

namespace Payroll.Application.Features.Users.Commands.RefreshTokens
{
    public class RefreshTokenCommandHandler(UserManager<ApplicationUser> userManager,
                                             AuthTokenIssuer authTokenIssuer,
                                             IRefreshTokenRepository refreshTokenRepository,
                                             TimeProvider timeProvider,
                                             ILogger<RefreshTokenCommandHandler> logger) : IRequestHandler<RefreshTokenCommand, UserTokenDto>
    {
        private const string SessionExpiredMessage = "Your session has expired. Please log in again.";

        public async Task<UserTokenDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            RefreshToken currentToken = await FindUsableTokenAsync(request.RefreshToken, cancellationToken);

            ApplicationUser user = await userManager.FindByIdAsync(currentToken.UserId.ToString())
                ?? throw new UnauthorizedAccessException(SessionExpiredMessage);

            currentToken.Revoke(timeProvider.GetUtcNow());
            UserTokenDto tokens = await authTokenIssuer.IssueAsync(user, cancellationToken);

            if (!await refreshTokenRepository.TrySaveChangesAsync(cancellationToken))
            {
                logger.LogWarning("Refresh token {RefreshTokenId} was used by two requests at once.", currentToken.Id);
                throw new UnauthorizedAccessException(SessionExpiredMessage);
            }

            return tokens;
        }

        private async Task<RefreshToken> FindUsableTokenAsync(string? value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new UnauthorizedAccessException(SessionExpiredMessage);
            }

            RefreshToken? token = await refreshTokenRepository.FindByHashAsync(RefreshTokenValue.Hash(value), cancellationToken);
            DateTimeOffset now = timeProvider.GetUtcNow();

            if (token is { IsRevoked: true })
            {
                // A token works once. Seeing it again may mean it was stolen, so every session of the user is ended.
                logger.LogWarning("Revoked refresh token {RefreshTokenId} was reused by user {UserId}.", token.Id, token.UserId);
                await refreshTokenRepository.RevokeAllForUserAsync(token.UserId, now, cancellationToken);
                throw new UnauthorizedAccessException(SessionExpiredMessage);
            }

            if (token is null || token.IsExpired(now))
            {
                throw new UnauthorizedAccessException(SessionExpiredMessage);
            }

            return token;
        }
    }
}
