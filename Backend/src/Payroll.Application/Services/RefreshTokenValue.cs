using System.Security.Cryptography;
using System.Text;

namespace Payroll.Application.Services
{
    public static class RefreshTokenValue
    {
        private const int SizeInBytes = 32;

        public static string Create() => Convert.ToHexString(RandomNumberGenerator.GetBytes(SizeInBytes));

        // A fast hash is safe here because the value is random, unlike a password.
        public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
