using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Repositories
{
    public class EmployeeAssetRepository
    {
        private readonly UserSession currentUser;

        private string connectionString =>
            DatabaseConfig.GetConnectionString();

        public EmployeeAssetRepository(UserSession session)
        {
            currentUser = session ??
                throw new ArgumentNullException(nameof(session));
        }

        // Retrieve hardware assigned to the authenticated employee
        public async Task<DataTable> GetMyHardwareAsync()
        {
            const string query = @"
                SELECT
                    a.SystemName,
                    a.Model,
                    a.Manufacturer,
                    a.AssetType,
                    a.IPAddress,
                    a.PurchaseDate

                FROM dbo.Assets a

                INNER JOIN dbo.UserAccounts u
                    ON a.EmployeeID = u.EmployeeID

                WHERE a.EmployeeID = @EmployeeID
                AND u.UserAccountID = @UserAccountID
                AND u.IsActive = 1

                ORDER BY a.SystemName";

            return await ExecuteAssetQueryAsync(query);
        }

        // Retrieve software assigned to the authenticated employee
        public async Task<DataTable> GetMySoftwareAsync()
        {
            const string query = @"
                SELECT
                    s.OperatingSystemName,
                    s.Version,
                    s.Manufacturer

                FROM dbo.SoftwareAssets s

                INNER JOIN dbo.UserAccounts u
                    ON s.EmployeeID = u.EmployeeID

                WHERE s.EmployeeID = @EmployeeID
                AND u.UserAccountID = @UserAccountID
                AND u.IsActive = 1

                ORDER BY s.OperatingSystemName, s.Version";

            return await ExecuteAssetQueryAsync(query);
        }

        // Execute a query restricted to the authenticated employee
        private async Task<DataTable> ExecuteAssetQueryAsync(
            string query)
        {
            UserSession activeSession =AuthorisationService.RequireAuthenticatedUser();

            if (!ReferenceEquals(activeSession, currentUser))
            {
                throw new UnauthorizedAccessException(
                    "The current session is no longer valid.");
            }
            const string accountCheck = @"
                    IF NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.UserAccounts

                        WHERE UserAccountID = @UserAccountID
                        AND EmployeeID = @EmployeeID
                        AND IsActive = 1
                    )
                    BEGIN
                        THROW 51002, 'User account is inactive.', 1;
                    END;
                ";
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(accountCheck + Environment.NewLine + query,connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@EmployeeID",
                        SqlDbType.Int).Value =
                        currentUser.EmployeeID;

                    command.Parameters.Add(
                        "@UserAccountID",
                        SqlDbType.Int).Value =
                        currentUser.UserAccountID;

                    await connection.OpenAsync();

                    using (SqlDataReader reader =
                        await command.ExecuteReaderAsync())
                    {
                        DataTable results = new DataTable();

                        results.Load(reader);

                        return results;
                    }
                }
            }
        }
    }
}