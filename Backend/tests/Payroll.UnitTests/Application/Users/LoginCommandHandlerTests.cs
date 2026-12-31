using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Payroll.Application.Constants;
using Payroll.Application.Features.Users.Commands.Login;
using Payroll.Application.Services;
using Payroll.Domain.Entities;
using Payroll.Dtos.Users;

namespace Payroll.UnitTests.Application.Users
{
    public class LoginCommandHandlerTests
    {
        private const string Password = "correct";

        private readonly AuthTestContext context = new();
        private readonly LoginCommandHandler handler;

        public LoginCommandHandlerTests()
        {
            context.UserManager.CheckPasswordAsync(context.User, Password).Returns(true);
            handler = new LoginCommandHandler(context.UserManager, context.TokenIssuer, context.RefreshTokenRepository, NullLogger<LoginCommandHandler>.Instance);
        }

        [Fact]
        public async Task Correct_password_returns_tokens_and_stores_only_the_hash()
        {
            UserTokenDto tokens = await LoginAsync(Password);

            Assert.Equal(RoleNames.Employee, tokens.Role);
            Assert.Equal(context.User.EmployeeId, tokens.EmployeeId);
            Assert.Equal(AuthTestContext.Now.AddMinutes(15), tokens.ExpiryDate);
            context.RefreshTokenRepository.Received(1).Add(Arg.Is<RefreshToken>(token =>
                token.TokenHash == RefreshTokenValue.Hash(tokens.RefreshToken) && token.TokenHash != tokens.RefreshToken &&
                token.ExpiresOn == AuthTestContext.Now.AddDays(7)));
            await context.UserManager.Received(1).ResetAccessFailedCountAsync(context.User);
        }

        [Fact]
        public async Task Wrong_password_is_refused_and_counted()
        {
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LoginAsync("wrong"));

            await context.UserManager.Received(1).AccessFailedAsync(context.User);
            context.RefreshTokenRepository.DidNotReceiveWithAnyArgs().Add(default!);
        }

        [Fact]
        public async Task Locked_out_user_is_refused_even_with_the_correct_password()
        {
            context.UserManager.IsLockedOutAsync(context.User).Returns(true);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LoginAsync(Password));
        }

        [Fact]
        public async Task Unknown_email_gives_the_same_message_as_a_wrong_password()
        {
            var unknownEmail = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                handler.Handle(new LoginCommand("nobody@example.com", Password), CancellationToken.None));
            var wrongPassword = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LoginAsync("wrong"));

            Assert.Equal(wrongPassword.Message, unknownEmail.Message);
        }

        [Fact]
        public async Task User_of_a_deleted_employee_is_refused()
        {
            context.EmployeeRepository.GetByIdAsync(context.User.EmployeeId!.Value, Arg.Any<CancellationToken>()).Returns((Employee?)null);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LoginAsync(Password));
        }

        private Task<UserTokenDto> LoginAsync(string password)
            => handler.Handle(new LoginCommand(context.User.Email!, password), CancellationToken.None);
    }
}
