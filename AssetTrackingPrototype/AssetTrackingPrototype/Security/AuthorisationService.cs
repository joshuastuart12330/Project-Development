using System;
using System.Data;
using System.Data.SqlClient;

namespace AssetTrackingPrototype.Security
{
    public static class AuthorisationService
    {
        // Ensure a user has authenticated
        public static UserSession RequireAuthenticatedUser()
        {
            UserSession session = SessionManager.CurrentUser;

            if (session == null)
            {
                throw new UnauthorizedAccessException(
                    "Authentication is required.");
            }

            return session;
        }

        // Ensure the authenticated employee is an administrator
        public static UserSession RequireAdministrator()
        {
            UserSession session = RequireAuthenticatedUser();

            if (!session.IsAdministrator)
            {
                throw new UnauthorizedAccessException(
                    "Administrator privileges are required.");
            }

            return session;
        }

        // Create a database command with an administrator check
        public static SqlCommand CreateAdminCommand(
            string query,
            SqlConnection connection)
        {
            UserSession session = RequireAdministrator();

            const string permissionCheck = @"
                IF NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.UserAccounts u

                    INNER JOIN dbo.Employees e
                        ON u.EmployeeID = e.EmployeeID

                    INNER JOIN dbo.Departments d
                        ON e.DepartmentID = d.DepartmentID

                    WHERE u.UserAccountID = @CurrentAccountID
                    AND u.EmployeeID = @CurrentEmployeeID
                    AND u.IsActive = 1
                    AND d.DepartmentName =
                        N'Information Technology'
                )
                BEGIN
                    THROW 51001,
                        'Administrator access denied.',
                        1;
                END;
            ";

            SqlCommand command = new SqlCommand(
                permissionCheck + Environment.NewLine + query,
                connection);

            command.CommandTimeout = 15;

            command.Parameters.Add(
                "@CurrentAccountID",
                SqlDbType.Int).Value =
                session.UserAccountID;

            command.Parameters.Add(
                "@CurrentEmployeeID",
                SqlDbType.Int).Value =
                session.EmployeeID;

            return command;
        }
    }
}