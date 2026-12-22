using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;

namespace AssetTrackingPrototype.Repositories
{
    public class EmployeeRepository
    {
        private readonly string connectionString =
            Properties.Settings.Default.mssql2500520ConnectionString;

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
                    new SqlCommand(query, connection))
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
                    new SqlCommand(query, connection))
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
    }
}