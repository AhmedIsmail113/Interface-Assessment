namespace Payroll.Dtos.Common
{
    public class JwtSettings
    {
        public const string SectionName = "Jwt";
        public const int SigningKeyMinLength = 32;

        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string SigningKey { get; set; } = string.Empty;
        public int AccessTokenMinutes { get; set; }
        public int RefreshTokenDays { get; set; }

        public bool IsValid()
            => !string.IsNullOrWhiteSpace(Issuer)
            && !string.IsNullOrWhiteSpace(Audience)
            && SigningKey.Length >= SigningKeyMinLength
            && AccessTokenMinutes > 0
            && RefreshTokenDays > 0;
    }
}
