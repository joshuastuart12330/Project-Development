using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;
using System;
using System.Data;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Repositories
{
    public class EmployeeRepository
    {
        private string connectionString =>
    DatabaseConfig.GetConnectionString();

        // Retrieve all employees and their departments
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = new List<Employee>();

            const string query = @"
                SELECT
                    e.EmployeeID,
                    e.FirstName,
                    e.LastName,
                    e.EmailAddress,
                    e.DepartmentID,
                    d.DepartmentName
                FROM dbo.Employees e
                INNER JOIN dbo.Departments d
                    ON e.DepartmentID = d.DepartmentID
                ORDER BY e.LastName, e.FirstName";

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
                            Employee employee = new Employee
                            {
                                EmployeeID = reader.GetInt32(0),

                                FirstName = reader.GetString(1),

                                LastName = reader.GetString(2),

                                EmailAddress = reader.GetString(3),

                                DepartmentID = reader.GetInt32(4),

                                DepartmentName = reader.GetString(5)
                            };

                            employees.Add(employee);
                        }
                    }
                }
            }

            return employees;
        }

        // Retrieve the existing fixed departments
        public async Task<List<Department>> GetDepartmentsAsync()
        {
            List<Department> departments = new List<Department>();

            const string query = @"
                SELECT
                    DepartmentID,
                    DepartmentName
                FROM dbo.Departments
                ORDER BY DepartmentName";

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
                            departments.Add(new Department
                            {
                                DepartmentID = reader.GetInt32(0),

                                DepartmentName = reader.GetString(1)
                            });
                        }
                    }
                }
            }

            return departments;
        }

        // Check whether an employee has associated records
        public async Task<EmployeeDependencies>
            GetEmployeeDependenciesAsync(int employeeID)
        {
            const string query = @"
        SELECT
            (SELECT COUNT(*)
             FROM dbo.Assets
             WHERE EmployeeID = @EmployeeID)
             AS HardwareCount,

            (SELECT COUNT(*)
             FROM dbo.SoftwareAssets
             WHERE EmployeeID = @EmployeeID)
             AS SoftwareCount,

            (SELECT COUNT(*)
             FROM dbo.UserAccounts
             WHERE EmployeeID = @EmployeeID)
             AS AccountCount";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@EmployeeID",
                        SqlDbType.Int).Value = employeeID;

                    await connection.OpenAsync();

                    using (SqlDataReader reader =
                        await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new EmployeeDependencies
                            {
                                HardwareCount = reader.GetInt32(0),

                                SoftwareCount = reader.GetInt32(1),

                                AccountCount = reader.GetInt32(2)
                            };
                        }

                        throw new InvalidOperationException(
                            "Unable to retrieve employee dependencies.");
                    }
                }
            }
        }

        // Delete an employee without associated records
        public async Task<bool> DeleteEmployeeAsync(int employeeID)
        {
            const string query = @"
        DELETE FROM dbo.Employees
        WHERE EmployeeID = @EmployeeID

        AND NOT EXISTS
        (
            SELECT 1 FROM dbo.Assets
            WHERE EmployeeID = @EmployeeID
        )

        AND NOT EXISTS
        (
            SELECT 1 FROM dbo.SoftwareAssets
            WHERE EmployeeID = @EmployeeID
        )

        AND NOT EXISTS
        (
            SELECT 1 FROM dbo.UserAccounts
            WHERE EmployeeID = @EmployeeID
        )";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@EmployeeID",
                        SqlDbType.Int).Value = employeeID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Determine whether another employee uses this email address
        public async Task<bool> EmailExistsAsync(
            string emailAddress, int employeeID = 0)
        {
            const string query = @"
        SELECT COUNT(*)
        FROM dbo.Employees
        WHERE EmailAddress = @EmailAddress
        AND EmployeeID <> @EmployeeID";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    command.Parameters.Add(
                        "@EmailAddress",
                        SqlDbType.NVarChar, 254).Value =
                        emailAddress;

                    command.Parameters.Add(
                        "@EmployeeID",
                        SqlDbType.Int).Value =
                        employeeID;

                    await connection.OpenAsync();

                    int count = Convert.ToInt32(
                        await command.ExecuteScalarAsync());

                    return count > 0;
                }
            }
        }

        // Insert a new employee into the database
        public async Task<bool> AddEmployeeAsync(Employee employee)
        {
            const string query = @"
        INSERT INTO dbo.Employees
        (
            FirstName,
            LastName,
            EmailAddress,
            DepartmentID
        )
        VALUES
        (
            @FirstName,
            @LastName,
            @EmailAddress,
            @DepartmentID
        )";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    AddEmployeeParameters(command, employee);

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Update an existing employee
        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            const string query = @"
        UPDATE dbo.Employees
        SET
            FirstName = @FirstName,
            LastName = @LastName,
            EmailAddress = @EmailAddress,
            DepartmentID = @DepartmentID
        WHERE EmployeeID = @EmployeeID";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    AuthorisationService.CreateAdminCommand(query, connection))
                {
                    command.CommandTimeout = 15;

                    AddEmployeeParameters(command, employee);

                    command.Parameters.Add(
                        "@EmployeeID",
                        SqlDbType.Int).Value =
                        employee.EmployeeID;

                    await connection.OpenAsync();

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }

        // Share SQL parameters between insert and update operations
        private void AddEmployeeParameters(
            SqlCommand command, Employee employee)
        {
            command.Parameters.Add(
                "@FirstName",
                SqlDbType.NVarChar, 100).Value =
                employee.FirstName;

            command.Parameters.Add(
                "@LastName",
                SqlDbType.NVarChar, 100).Value =
                employee.LastName;

            command.Parameters.Add(
                "@EmailAddress",
                SqlDbType.NVarChar, 254).Value =
                employee.EmailAddress;

            command.Parameters.Add(
                "@DepartmentID",
                SqlDbType.Int).Value =
                employee.DepartmentID;
        }
    }
}