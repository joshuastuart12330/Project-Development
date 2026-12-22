using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AssetTrackingPrototype.Repositories
{
    public class HardwareRepository
    {
        private readonly string connectionString =
            Properties.Settings.Default.mssql2500520ConnectionString;

        // Retrieve hardware assets with employee and department details
        public async Task<DataTable> GetAllHardwareAsync()
        {
            const string query = @"
                SELECT
                    a.AssetID,
                    a.SystemName,
                    a.Model,
                    a.Manufacturer,
                    a.AssetType,
                    a.IPAddress,
                    a.PurchaseDate,
                    a.Notes,
                    a.EmployeeID,
                    e.FirstName + ' ' + e.LastName
                        AS ResponsibleEmployee,
                    d.DepartmentName
                FROM dbo.Assets a
                INNER JOIN dbo.Employees e
                    ON a.EmployeeID = e.EmployeeID
                INNER JOIN dbo.Departments d
                    ON e.DepartmentID = d.DepartmentID
                ORDER BY a.SystemName";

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
                        DataTable hardwareTable = new DataTable();

                        hardwareTable.Load(reader);

                        return hardwareTable;
                    }
                }
            }
        }
    }
}