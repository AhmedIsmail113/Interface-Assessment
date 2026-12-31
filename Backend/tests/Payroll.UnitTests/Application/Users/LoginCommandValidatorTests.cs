using FluentValidation.Results;
using Payroll.Application.Features.Users.Commands.Login;

namespace Payroll.UnitTests.Application.Users
{
    public class LoginCommandValidatorTests
    {
        private readonly LoginCommandValidator validator = new();

        [Fact]
        public void Valid_login_is_accepted()
        {
            Assert.True(validator.Validate(new LoginCommand("sara@example.com", "secret")).IsValid);
        }

        [Theory]
        [InlineData(null, "secret", "Email is required.")]
        [InlineData("", "secret", "Email is required.")]
        [InlineData("not-an-email", "secret", "Email is not in a valid format.")]
        [InlineData("sara@example", "secret", "Email is not in a valid format.")]
        [InlineData("sara@example.com", "", "Password is required.")]
        [InlineData("sara@example.com", null, "Password is required.")]
        public void Invalid_login_gives_one_clear_message(string? email, string? password, string expectedMessage)
        {
            ValidationResult result = validator.Validate(new LoginCommand(email!, password!));

            Assert.Equal(expectedMessage, Assert.Single(result.Errors).ErrorMessage);
        }
    }
}
