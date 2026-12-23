namespace AssetTrackingPrototype.Models
{
    public class SoftwareAsset
    {
        public int SoftwareAssetID { get; set; }

        public string OperatingSystemName { get; set; }

        public string Version { get; set; }

        public string Manufacturer { get; set; }

        public int EmployeeID { get; set; }

        public string ResponsibleEmployee { get; set; }

        public string DepartmentName { get; set; }

        public int InstallationCount { get; set; }
    }
}