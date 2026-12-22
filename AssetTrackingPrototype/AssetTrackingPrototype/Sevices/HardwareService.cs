using System;
using System.Management;
using System.Net;
using System.Net.Sockets;
using AssetTrackingPrototype.Models;

namespace AssetTrackingPrototype.Services
{
    public class HardwareService
    {
        // Retrieve hardware information from the current computer
        public HardwareAsset GetHardwareInformation()
        {
            HardwareAsset asset = new HardwareAsset();

            asset.SystemName = Environment.MachineName;

            using (ManagementObjectSearcher searcher =
                new ManagementObjectSearcher(
                    "SELECT Model, Manufacturer, SystemType " +
                    "FROM Win32_ComputerSystem"))
            {
                using (ManagementObjectCollection results =
                    searcher.Get())
                {
                    foreach (ManagementObject obj in results)
                    {
                        asset.Model =
                            obj["Model"]?.ToString() ?? "";

                        asset.Manufacturer =
                            obj["Manufacturer"]?.ToString() ?? "";

                        asset.AssetType =
                            obj["SystemType"]?.ToString() ?? "";

                        break;
                    }
                }
            }

            asset.IPAddress = GetIPAddress();

            return asset;
        }

        // Retrieve the first available non-loopback IPv4 address
        private string GetIPAddress()
        {
            try
            {
                foreach (IPAddress address in
                    Dns.GetHostAddresses(Environment.MachineName))
                {
                    if (address.AddressFamily ==
                        AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(address))
                    {
                        return address.ToString();
                    }
                }
            }
            catch (SocketException)
            {
                // Allow manual entry if network information is unavailable
                return string.Empty;
            }

            return string.Empty;
        }
    }
}