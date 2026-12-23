namespace AssetTrackingPrototype.Models
{
    public class UserAccount
    {
        public int UserAccountID { get; set; }

        public int EmployeeID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string EmailAddress { get; set; }

        public string DepartmentName { get; set; }

        public string PasswordHash { get; set; }

        public bool IsActive { get; set; }

        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
    }
}