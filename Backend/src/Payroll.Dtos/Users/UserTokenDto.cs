namespace Payroll.Dtos.Users
{
    public class UserTokenDto
    {
        public required Guid Id { get; init; }
        public required string Email { get; init; }
        public required string Role { get; init; }
        public Guid? EmployeeId { get; init; }
        public required string Token { get; init; }
        public required string RefreshToken { get; init; }
        public required DateTimeOffset ExpiryDate { get; init; }
    }
}
