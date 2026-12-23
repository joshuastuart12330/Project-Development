using System.Net;

namespace AssetTrackingPrototype.Validation
{
    public static class HardwareValidator
    {
        public static bool IsValidSystemName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   name.Trim().Length <= 255;
        }

        public static bool IsValidAssetType(string assetType)
        {
            return !string.IsNullOrWhiteSpace(assetType) &&
                   assetType.Trim().Length <= 100;
        }

        public static bool IsValidModel(string model)
        {
            return string.IsNullOrWhiteSpace(model) ||
                   model.Trim().Length <= 255;
        }

        public static bool IsValidManufacturer(
            string manufacturer)
        {
            return string.IsNullOrWhiteSpace(manufacturer) ||
                   manufacturer.Trim().Length <= 255;
        }

        public static bool IsValidIPAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return true;

            address = address.Trim();

            if (address.Length > 45)
                return false;

            if (!IPAddress.TryParse(address, out IPAddress ip))
                return false;

            // Require standard four-part IPv4 notation
            if (ip.AddressFamily ==
                System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return ip.ToString() == address;
            }

            return true;
        }

        public static bool IsValidPurchaseDate(
            System.DateTime? purchaseDate)
        {
            return !purchaseDate.HasValue ||
                purchaseDate.Value.Date <= System.DateTime.Today;
        }

        public static bool IsValidEmployee(int employeeID)
        {
            return employeeID > 0;
        }
    }
}