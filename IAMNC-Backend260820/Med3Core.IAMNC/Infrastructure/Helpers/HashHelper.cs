using System.Security.Cryptography;
using System.Text;

namespace Med3Core.IAMNC.Infrastructure.Helpers
{
    public static class HashHelper
    {
        // 產生 Base64 字串型態的隨機鹽
        public static string GenerateSalt(int size = 16)
        {
            var salt = new byte[size];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return Convert.ToBase64String(salt);
        }

        // SHA256 加鹽雜湊，鹽為 string（Base64）
        public static string ComputeSha256Hash(string input, string salt)
        {
            var saltBytes = Convert.FromBase64String(salt);
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var inputWithSalt = new byte[inputBytes.Length + saltBytes.Length];
            Buffer.BlockCopy(inputBytes, 0, inputWithSalt, 0, inputBytes.Length);
            Buffer.BlockCopy(saltBytes, 0, inputWithSalt, inputBytes.Length, saltBytes.Length);

            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(inputWithSalt);
            return Convert.ToBase64String(hashBytes);
        }
    }
}
