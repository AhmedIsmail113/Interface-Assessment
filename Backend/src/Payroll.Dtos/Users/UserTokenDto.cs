namespace Payroll.Dtos.Users
{
    public class UserTokenDto
    {
        public required string Token { get; init; }
        public required string RefreshToken { get; init; }
        public required DateTimeOffset ExpiryDate { get; init; }
    }
}
