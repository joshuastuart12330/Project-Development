using System;
using Isopoh.Cryptography.Argon2;

namespace AssetTrackingPrototype.Security
{
    public static class PasswordService
    {
        // Generate a salted Argon2id password hash
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "A password is required.");
            }

            return Argon2.Hash(
                password,
                timeCost: 3,
                memoryCost: 65536,
                parallelism: 1,
                type: Argon2Type.HybridAddressing,
                hashLength: 32);
        }

        // Verify an entered password against the stored hash
        public static bool VerifyPassword(
            string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            return Argon2.Verify(storedHash, password);
        }
    }
}