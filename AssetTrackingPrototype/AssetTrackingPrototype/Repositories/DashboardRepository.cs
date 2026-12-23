using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Repositories
{
    public class DashboardRepository
    {
        private string connectionString =>
    DatabaseConfig.GetConnectionString();

        // Retrieve dashboard totals in a single database request
        public async Task<DashboardStatistics> GetStatisticsAsync()
        {
            const string query = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Assets)
                        AS HardwareCount,

                    (SELECT COUNT(*) FROM dbo.SoftwareAssets)
                        AS SoftwareCount,

                    (SELECT COUNT(*) FROM dbo.Employees)
                        AS EmployeeCount,

                    (SELECT COUNT(*) FROM dbo.Installations)
                        AS InstallationCount";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    await connection.OpenAsync();

                    using (SqlDataReader reader =
                        await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new DashboardStatistics
                            {
                                HardwareCount = reader.GetInt32(0),
                                SoftwareCount = reader.GetInt32(1),
                                EmployeeCount = reader.GetInt32(2),
                                InstallationCount = reader.GetInt32(3)
                            };
                        }

                        throw new System.InvalidOperationException(
                            "Dashboard statistics unavailable.");
                    }
                }
            }
        }
    }
}