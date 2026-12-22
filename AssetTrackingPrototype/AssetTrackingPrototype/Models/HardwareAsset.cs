using System;

namespace AssetTrackingPrototype.Models
{
    public class HardwareAsset
    {
        public int AssetID { get; set; }

        public string SystemName { get; set; }

        public string Model { get; set; }

        public string Manufacturer { get; set; }

        public string AssetType { get; set; }

        public string IPAddress { get; set; }

        public DateTime? PurchaseDate { get; set; }

        public string Notes { get; set; }

        public int EmployeeID { get; set; }
    }
}