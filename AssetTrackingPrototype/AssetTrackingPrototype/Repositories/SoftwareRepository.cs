using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;
using System.Data;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Repositories
{
    public class SoftwareRepository
    {
        private string connectionString =>
    DatabaseConfig.GetConnectionString();

        // Retrieve software assets, ownership and installation counts
        public async Task<List<SoftwareAsset>> GetAllSoftwareAsync()
        {
            List<SoftwareAsset> softwareAssets =
                new List<SoftwareAsset>();

            const string query = @"
                SELECT
                    s.SoftwareAssetID,
                    s.OperatingSystemName,
                    s.Version,
                    s.Manufacturer,
                    s.EmployeeID,

                    e.FirstName + ' ' + e.LastName
                        AS ResponsibleEmployee,

                    d.DepartmentName,

                    (
                        SELECT COUNT(*)
                        FROM dbo.Installations i
                        WHERE i.SoftwareAssetID = s.SoftwareAssetID
                    ) AS InstallationCount

                FROM dbo.SoftwareAssets s

                INNER JOIN dbo.Employees e
                    ON s.EmployeeID = e.EmployeeID

                INNER JOIN dbo.Departments d
                    ON e.DepartmentID = d.DepartmentID

                ORDER BY s.OperatingSystemName, s.Version";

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
                            SoftwareAsset software =
                                new SoftwareAsset
                                {
                                    SoftwareAssetID =
                                        reader.GetInt32(0),

                                    OperatingSystemName =
                                        reader.GetString(1),

                                    Version =
                                        reader.GetString(2),

                                    Manufacturer =
                                        reader.GetString(3),

                                    EmployeeID =
                                        reader.GetInt32(4),

                                    ResponsibleEmployee =
                                        reader.GetString(5),

                                    DepartmentName =
                                        reader.GetString(6),

                                    InstallationCount =
                                        reader.GetInt32(7)
                                };

                            softwareAssets.Add(software);
                        }
                    }
                }
            }

            return softwareAssets;
        }

        // Register a new software asset
        public async Task<bool> AddSoftwareAsync(SoftwareAsset software)
        {
            const string query = @"
        INSERT INTO dbo.SoftwareAssets
        (
            OperatingSystemName,
            Version,
            Manufacturer,
            EmployeeID
        )
        VALUES
        (
            @OperatingSystemName,
            @Version,
            @Manufacturer,
            @EmployeeID
        )";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    AddSoftwareParameters(command, software);

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Update an existing software asset
        public async Task<bool> UpdateSoftwareAsync(SoftwareAsset software)
        {
            const string query = @"
        UPDATE dbo.SoftwareAssets
        SET
            OperatingSystemName = @OperatingSystemName,
            Version = @Version,
            Manufacturer = @Manufacturer,
            EmployeeID = @EmployeeID
        WHERE SoftwareAssetID = @SoftwareAssetID";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    AddSoftwareParameters(command, software);

                    command.Parameters.Add(
                        "@SoftwareAssetID",
                        SqlDbType.Int).Value =
                        software.SoftwareAssetID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Delete software only when no installations exist
        public async Task<bool> DeleteSoftwareAsync(int softwareAssetID)
        {
            const string query = @"
        DELETE FROM dbo.SoftwareAssets
        WHERE SoftwareAssetID = @SoftwareAssetID

        AND NOT EXISTS
        (
            SELECT 1
            FROM dbo.Installations
            WHERE SoftwareAssetID = @SoftwareAssetID
        )";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@SoftwareAssetID",
                        SqlDbType.Int).Value =
                        softwareAssetID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Reuse SQL parameters for software registration and editing
        private void AddSoftwareParameters(
            SqlCommand command, SoftwareAsset software)
        {
            command.Parameters.Add(
                "@OperatingSystemName",
                SqlDbType.NVarChar, 150).Value =
                software.OperatingSystemName;

            command.Parameters.Add(
                "@Version",
                SqlDbType.NVarChar, 100).Value =
                software.Version;

            command.Parameters.Add(
                "@Manufacturer",
                SqlDbType.NVarChar, 100).Value =
                software.Manufacturer;

            command.Parameters.Add(
                "@EmployeeID",
                SqlDbType.Int).Value =
                software.EmployeeID;
        }
    }
}