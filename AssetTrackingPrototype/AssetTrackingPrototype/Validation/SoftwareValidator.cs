namespace AssetTrackingPrototype.Validation
{
    public static class SoftwareValidator
    {
        // Validate the operating system name
        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name)
                && name.Trim().Length <= 150;
        }

        // Validate the software version
        public static bool IsValidVersion(string version)
        {
            return !string.IsNullOrWhiteSpace(version)
                && version.Trim().Length <= 100;
        }

        // Validate the software manufacturer
        public static bool IsValidManufacturer(string manufacturer)
        {
            return !string.IsNullOrWhiteSpace(manufacturer)
                && manufacturer.Trim().Length <= 100;
        }

        // Ensure a responsible employee has been selected
        public static bool IsValidEmployee(int employeeID)
        {
            return employeeID > 0;
        }
    }
}