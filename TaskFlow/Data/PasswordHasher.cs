using System;
using System.Security.Cryptography;

namespace TaskFlow
{
    /// <summary>
    /// Hashes passwords before they are saved to USERS.encrypted_password.
    /// Format: PBKDF2$iterations$salt$hash (about 90 characters, fits VARCHAR(255)).
    /// </summary>
    public static class PasswordHasher
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = kdf.GetBytes(HashSize);
                return "PBKDF2$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
            }
        }

        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;

            string[] parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != "PBKDF2") return false;

            int iterations;
            if (!int.TryParse(parts[1], out iterations)) return false;

            byte[] salt, expected;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] actual = kdf.GetBytes(expected.Length);

                // Compare every byte so the check always takes the same time.
                int diff = 0;
                for (int i = 0; i < expected.Length; i++)
                {
                    diff |= actual[i] ^ expected[i];
                }
                return diff == 0;
            }
        }
    }
}
