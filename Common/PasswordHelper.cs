using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace GraduateEmploymentManagementSystem.Common
{
    /// <summary>密码哈希与旧版 MD5 登录兼容。</summary>
    public static class PasswordHelper
    {
        private const int Iterations = 120000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string Prefix = "PBKDF2$";

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var derive = new Rfc2898DeriveBytes(password ?? string.Empty, salt, Iterations))
            {
                return Prefix + Iterations.ToString(CultureInfo.InvariantCulture) + "$" +
                    Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(derive.GetBytes(HashSize));
            }
        }

        public static bool Verify(string password, string storedHash, out bool needsUpgrade)
        {
            needsUpgrade = false;
            if (string.IsNullOrEmpty(storedHash)) return false;
            if (!storedHash.StartsWith(Prefix, StringComparison.Ordinal))
            {
                bool matches = FixedTimeEquals(Encrypt(password).ToLowerInvariant(), storedHash.ToLowerInvariant());
                needsUpgrade = matches;
                return matches;
            }

            string[] parts = storedHash.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) || iterations < 1)
                return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                using (var derive = new Rfc2898DeriveBytes(password ?? string.Empty, salt, iterations))
                    return FixedTimeEquals(derive.GetBytes(expected.Length), expected);
            }
            catch (FormatException) { return false; }
        }

        public static string Encrypt(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input ?? string.Empty);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length) return false;
            int diff = 0;
            for (int i = 0; i < left.Length; i++) diff |= left[i] ^ right[i];
            return diff == 0;
        }

        private static bool FixedTimeEquals(string left, string right)
        {
            if (left == null || right == null) return false;
            return FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(left), System.Text.Encoding.UTF8.GetBytes(right));
        }
    }
}
