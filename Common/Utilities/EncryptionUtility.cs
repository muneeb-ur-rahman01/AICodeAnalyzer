using System.Security.Cryptography;
using System.Text;


namespace AICodeAnalyzer.Common.Utilities
{
    public static  class EncryptionUtility
    {
        public static string ComputeSha256Hash(string rawdData)
        {
            using var sha256 = SHA256.Create();

            byte[] bytes = sha256.ComputeHash(
                Encoding.UTF8.GetBytes(rawdData));

            StringBuilder builder = new();

            foreach (var b in bytes)
            {
                builder.Append(b.ToString("x2"));

            }
            return builder.ToString();
        }

        public static string GenerateRandomToken(int length = 32)
        {
            var bytes = RandomNumberGenerator.GetBytes(length);

            return Convert.ToBase64String(bytes);
        }
    }
}
