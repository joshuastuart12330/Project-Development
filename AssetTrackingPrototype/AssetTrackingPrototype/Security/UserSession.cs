using System;
using AssetTrackingPrototype.Models;

namespace AssetTrackingPrototype.Security
{
    public sealed class UserSession
    {
        public int UserAccountID { get; }

        public int EmployeeID { get; }

        public string FullName { get; }

        public string EmailAddress { get; }

        public string DepartmentName { get; }

        public bool IsAdministrator
        {
            get
            {
                return string.Equals(
                    DepartmentName,
                    "Information Technology",
                    StringComparison.OrdinalIgnoreCase);
            }
        }

        internal UserSession(UserAccount account)
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account));

            UserAccountID = account.UserAccountID;

            EmployeeID = account.EmployeeID;

            FullName = account.FullName;

            EmailAddress = account.EmailAddress;

            DepartmentName = account.DepartmentName;
        }
    }
}