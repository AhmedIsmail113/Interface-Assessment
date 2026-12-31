using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Payroll.Application.Features.Users.Commands.RefreshTokens;
using Payroll.Domain.Entities;
using Payroll.Dtos.Users;

namespace Payroll.UnitTests.Application.Users
{
    public class RefreshTokenCommandHandlerTests
    {
        private const string TokenValue = "current-token";

        private readonly AuthTestContext context = new();
        private readonly RefreshTokenCommandHandler handler;

        public RefreshTokenCommandHandlerTests()
        {
            handler = new RefreshTokenCommandHandler(context.UserManager, context.TokenIssuer, context.RefreshTokenRepository,
                context.TimeProvider, NullLogger<RefreshTokenCommandHandler>.Instance);
        }

        [Fact]
        public async Task Valid_token_is_revoked_and_replaced()
        {
            RefreshToken current = context.StoreToken(TokenValue);

            UserTokenDto tokens = await RefreshAsync(TokenValue);

            Assert.Equal(AuthTestContext.Now, current.RevokedOn);
            Assert.NotEqual(TokenValue, tokens.RefreshToken);
            context.RefreshTokenRepository.Received(1).Add(Arg.Any<RefreshToken>());
        }

        [Fact]
        public async Task Reused_token_ends_every_session_of_the_user()
        {
            context.StoreToken(TokenValue).Revoke(AuthTestContext.Now.AddMinutes(-5));

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => RefreshAsync(TokenValue));

            await context.RefreshTokenRepository.Received(1).RevokeAllForUserAsync(context.User.Id, AuthTestContext.Now, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Token_is_refused_at_its_exact_expiry_time()
        {
            context.StoreToken(TokenValue, expiresOn: AuthTestContext.Now);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => RefreshAsync(TokenValue));

            await context.RefreshTokenRepository.DidNotReceiveWithAnyArgs().RevokeAllForUserAsync(default, default, default);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("unknown-token")]
        public async Task Missing_or_unknown_token_is_refused(string? value)
        {
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => RefreshAsync(value));
        }

        [Fact]
        public async Task Second_of_two_simultaneous_refreshes_is_refused()
        {
            context.StoreToken(TokenValue);
            context.RefreshTokenRepository.TrySaveChangesAsync(Arg.Any<CancellationToken>()).Returns(false);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => RefreshAsync(TokenValue));
        }

        private Task<UserTokenDto> RefreshAsync(string? value)
            => handler.Handle(new RefreshTokenCommand(value), CancellationToken.None);
    }
}
