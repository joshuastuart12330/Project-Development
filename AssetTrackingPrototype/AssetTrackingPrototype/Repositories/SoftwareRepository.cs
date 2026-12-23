using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;

namespace AssetTrackingPrototype.Repositories
{
    public class SoftwareRepository
    {
        private readonly string connectionString =
            Properties.Settings.Default.mssql2500520ConnectionString;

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
                    new SqlCommand(query, connection))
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
    }
}