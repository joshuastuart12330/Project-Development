using System;
using System.Net.Mail;

namespace AssetTrackingPrototype.Validation
{
    public static class EmployeeValidator
    {
        // Validate employee first and last names
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            if (name.Trim().Length > 100)
                return false;

            return true;
        }

        // Validate employee email address
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim();

            if (email.Length > 254)
                return false;

            try
            {
                MailAddress address = new MailAddress(email);

                return address.Address == email &&
                       address.Host.Contains(".") &&
                       !address.Host.EndsWith(".");
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // Ensure a department has been selected
        public static bool IsValidDepartment(int departmentID)
        {
            return departmentID > 0;
        }
    }
}