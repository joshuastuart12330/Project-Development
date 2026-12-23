using System;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AssetTrackingPrototype.Security
{
    public static class DatabaseConfig
    {
        // Retrieve the protected database credential
        public static string GetConnectionString()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ScottishGlen");

            string filePath = Path.Combine(
                folder, "database.dat");

            if (!File.Exists(filePath))
            {
                throw new InvalidOperationException(
                    "Database credentials have not been configured.");
            }

            byte[] encryptedPassword =
                File.ReadAllBytes(filePath);

            byte[] passwordBytes = ProtectedData.Unprotect(
                encryptedPassword,
                null,
                DataProtectionScope.CurrentUser);

            try
            {
                SqlConnectionStringBuilder builder =
                    new SqlConnectionStringBuilder(
                        Properties.Settings.Default
                            .mssql2500520ConnectionString);

                builder.Password =
                    Encoding.Unicode.GetString(passwordBytes);

                builder.Encrypt = true;

                builder.TrustServerCertificate = true;

                builder.PersistSecurityInfo = false;

                return builder.ConnectionString;
            }
            finally
            {
                Array.Clear(
                    passwordBytes, 0, passwordBytes.Length);
            }
        }
    }
}