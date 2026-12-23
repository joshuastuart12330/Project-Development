using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Repositories
{
    public class InstallationRepository
    {
        private string connectionString =>
    DatabaseConfig.GetConnectionString();

        // Retrieve all hardware and software installation links
        public async Task<List<Installation>>
            GetAllInstallationsAsync()
        {
            List<Installation> installations =
                new List<Installation>();

            const string query = @"
                SELECT
                    i.InstallationID,
                    i.AssetID,
                    i.SoftwareAssetID,
                    a.SystemName,
                    s.OperatingSystemName,
                    s.Version,
                    s.Manufacturer,

                    e.FirstName + ' ' + e.LastName
                        AS ResponsibleEmployee,

                    i.DateLinked

                FROM dbo.Installations i

                INNER JOIN dbo.Assets a
                    ON i.AssetID = a.AssetID

                INNER JOIN dbo.SoftwareAssets s
                    ON i.SoftwareAssetID = s.SoftwareAssetID

                INNER JOIN dbo.Employees e
                    ON a.EmployeeID = e.EmployeeID

                ORDER BY i.DateLinked DESC,
                         i.InstallationID DESC";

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
                        while (await reader.ReadAsync())
                        {
                            Installation installation =
                                new Installation
                                {
                                    InstallationID =
                                        reader.GetInt32(0),

                                    AssetID =
                                        reader.GetInt32(1),

                                    SoftwareAssetID =
                                        reader.GetInt32(2),

                                    SystemName =
                                        reader.GetString(3),

                                    OperatingSystemName =
                                        reader.GetString(4),

                                    Version =
                                        reader.GetString(5),

                                    Manufacturer =
                                        reader.GetString(6),

                                    ResponsibleEmployee =
                                        reader.GetString(7),

                                    DateLinked =
                                        DateTime.SpecifyKind(
                                            reader.GetDateTime(8),
                                            DateTimeKind.Utc)
                                            .ToLocalTime()
                                };

                            installations.Add(installation);
                        }
                    }
                }
            }

            return installations;
        }

        // Check whether the selected installation already exists
        public async Task<bool> InstallationExistsAsync(
            int assetID, int softwareAssetID)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM dbo.Installations
                WHERE AssetID = @AssetID
                AND SoftwareAssetID = @SoftwareAssetID";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@AssetID",
                        SqlDbType.Int).Value = assetID;

                    command.Parameters.Add(
                        "@SoftwareAssetID",
                        SqlDbType.Int).Value = softwareAssetID;

                    await connection.OpenAsync();

                    int count = Convert.ToInt32(
                        await command.ExecuteScalarAsync());

                    return count > 0;
                }
            }
        }

        // Create a new installation relationship
        public async Task<bool> AddInstallationAsync(
            int assetID, int softwareAssetID)
        {
            const string query = @"
                INSERT INTO dbo.Installations
                (
                    AssetID,
                    SoftwareAssetID
                )
                VALUES
                (
                    @AssetID,
                    @SoftwareAssetID
                )";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@AssetID",
                        SqlDbType.Int).Value = assetID;

                    command.Parameters.Add(
                        "@SoftwareAssetID",
                        SqlDbType.Int).Value = softwareAssetID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Remove an installation without deleting either asset
        public async Task<bool> RemoveInstallationAsync(int installationID)
        {
            const string query = @"
        DELETE FROM dbo.Installations
        WHERE InstallationID = @InstallationID";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@InstallationID",
                        SqlDbType.Int).Value = installationID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }
    }
}