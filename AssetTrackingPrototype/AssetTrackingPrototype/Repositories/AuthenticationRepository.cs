using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Repositories
{
    public class AuthenticationRepository
    {
        private string connectionString =>
            DatabaseConfig.GetConnectionString();

        // Retrieve account information using an employee email
        public async Task<UserAccount> GetAccountByEmailAsync(
            string emailAddress)
        {
            const string query = @"
                SELECT
                    u.UserAccountID,
                    u.EmployeeID,
                    e.FirstName,
                    e.LastName,
                    e.EmailAddress,
                    d.DepartmentName,
                    u.PasswordHash,
                    u.IsActive

                FROM dbo.UserAccounts u

                INNER JOIN dbo.Employees e
                    ON u.EmployeeID = e.EmployeeID

                INNER JOIN dbo.Departments d
                    ON e.DepartmentID = d.DepartmentID

                WHERE e.EmailAddress = @EmailAddress";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@EmailAddress",
                        SqlDbType.NVarChar, 254).Value =
                        emailAddress;

                    await connection.OpenAsync();

                    using (SqlDataReader reader =
                        await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new UserAccount
                            {
                                UserAccountID =
                                    reader.GetInt32(0),

                                EmployeeID =
                                    reader.GetInt32(1),

                                FirstName =
                                    reader.GetString(2),

                                LastName =
                                    reader.GetString(3),

                                EmailAddress =
                                    reader.GetString(4),

                                DepartmentName =
                                    reader.GetString(5),

                                PasswordHash =
                                    reader.GetString(6),

                                IsActive =
                                    reader.GetBoolean(7)
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}