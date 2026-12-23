using System;

namespace AssetTrackingPrototype.Models
{
    public class Installation
    {
        public int InstallationID { get; set; }

        public int AssetID { get; set; }

        public int SoftwareAssetID { get; set; }

        public string SystemName { get; set; }

        public string OperatingSystemName { get; set; }

        public string Version { get; set; }

        public string Manufacturer { get; set; }

        public string ResponsibleEmployee { get; set; }

        public DateTime DateLinked { get; set; }
    }
}