using MediatR;
using Payroll.Application.Contracts;
using Payroll.Application.Services;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Users.Commands.Logout
{
    public class LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository, TimeProvider timeProvider)
        : IRequestHandler<LogoutCommand>
    {
        public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return;
            }

            RefreshToken? token = await refreshTokenRepository.FindByHashAsync(RefreshTokenValue.Hash(request.RefreshToken), cancellationToken);
            if (token is not null)
            {
                token.Revoke(timeProvider.GetUtcNow());
                await refreshTokenRepository.TrySaveChangesAsync(cancellationToken);
            }
        }
    }
}
