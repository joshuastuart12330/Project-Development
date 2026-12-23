namespace AssetTrackingPrototype.Models
{
    public class EmployeeDependencies
    {
        public int HardwareCount { get; set; }

        public int SoftwareCount { get; set; }

        public int AccountCount { get; set; }

        public bool HasDependencies
        {
            get
            {
                return HardwareCount > 0 ||
                       SoftwareCount > 0 ||
                       AccountCount > 0;
            }
        }
    }
}