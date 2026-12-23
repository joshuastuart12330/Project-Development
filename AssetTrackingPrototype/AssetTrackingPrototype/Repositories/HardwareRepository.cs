using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;
using System;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Repositories
{
    public class HardwareRepository
    {
        private string connectionString =>
    DatabaseConfig.GetConnectionString();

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
                    AuthorisationService.CreateAdminCommand(query, connection))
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

        // Register hardware using an authorised database command
        public async Task<bool> AddHardwareAsync(HardwareAsset asset)
        {
            const string query = @"
        INSERT INTO dbo.Assets
        (
            SystemName,
            Model,
            Manufacturer,
            AssetType,
            IPAddress,
            PurchaseDate,
            Notes,
            EmployeeID
        )
        VALUES
        (
            @SystemName,
            @Model,
            @Manufacturer,
            @AssetType,
            @IPAddress,
            @PurchaseDate,
            @Notes,
            @EmployeeID
        )";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(
                        query, connection))
                {
                    command.Parameters.Add(
                        "@SystemName",
                        SqlDbType.NVarChar, 255).Value =
                        asset.SystemName;

                    command.Parameters.Add(
                        "@Model",
                        SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(asset.Model)
                            ? (object)DBNull.Value
                            : asset.Model;

                    command.Parameters.Add(
                        "@Manufacturer",
                        SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(asset.Manufacturer)
                            ? (object)DBNull.Value
                            : asset.Manufacturer;

                    command.Parameters.Add(
                        "@AssetType",
                        SqlDbType.NVarChar, 100).Value =
                        asset.AssetType;

                    command.Parameters.Add(
                        "@IPAddress",
                        SqlDbType.VarChar, 45).Value =
                        string.IsNullOrWhiteSpace(asset.IPAddress)
                            ? (object)DBNull.Value
                            : asset.IPAddress;

                    command.Parameters.Add(
                        "@PurchaseDate",
                        SqlDbType.Date).Value =
                        (object)asset.PurchaseDate ?? DBNull.Value;

                    command.Parameters.Add(
                        "@Notes",
                        SqlDbType.NVarChar, -1).Value =
                        string.IsNullOrWhiteSpace(asset.Notes)
                            ? (object)DBNull.Value
                            : asset.Notes;

                    command.Parameters.Add(
                        "@EmployeeID",
                        SqlDbType.Int).Value =
                        asset.EmployeeID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Update an existing hardware asset
        public async Task<bool> UpdateHardwareAsync(HardwareAsset asset)
        {
            const string query = @"
        UPDATE dbo.Assets
        SET
            SystemName = @SystemName,
            Model = @Model,
            Manufacturer = @Manufacturer,
            AssetType = @AssetType,
            IPAddress = @IPAddress,
            PurchaseDate = @PurchaseDate,
            Notes = @Notes,
            EmployeeID = @EmployeeID
        WHERE AssetID = @AssetID";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@AssetID", SqlDbType.Int).Value =
                        asset.AssetID;

                    command.Parameters.Add(
                        "@SystemName", SqlDbType.NVarChar, 255).Value =
                        asset.SystemName;

                    command.Parameters.Add(
                        "@Model", SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(asset.Model)
                            ? (object)DBNull.Value
                            : asset.Model;

                    command.Parameters.Add(
                        "@Manufacturer", SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(asset.Manufacturer)
                            ? (object)DBNull.Value
                            : asset.Manufacturer;

                    command.Parameters.Add(
                        "@AssetType", SqlDbType.NVarChar, 100).Value =
                        asset.AssetType;

                    command.Parameters.Add(
                        "@IPAddress", SqlDbType.VarChar, 45).Value =
                        string.IsNullOrWhiteSpace(asset.IPAddress)
                            ? (object)DBNull.Value
                            : asset.IPAddress;

                    command.Parameters.Add(
                        "@PurchaseDate", SqlDbType.Date).Value =
                        (object)asset.PurchaseDate ?? DBNull.Value;

                    command.Parameters.Add(
                        "@Notes", SqlDbType.NVarChar, -1).Value =
                        string.IsNullOrWhiteSpace(asset.Notes)
                            ? (object)DBNull.Value
                            : asset.Notes;

                    command.Parameters.Add(
                        "@EmployeeID", SqlDbType.Int).Value =
                        asset.EmployeeID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Delete an existing hardware asset
        public async Task<bool> DeleteHardwareAsync(int assetID)
        {
            const string query = @"
        DELETE FROM dbo.Assets
        WHERE AssetID = @AssetID";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@AssetID", SqlDbType.Int).Value = assetID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

    }
}