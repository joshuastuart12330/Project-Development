using System;
using System.Management;
using AssetTrackingPrototype.Models;

namespace AssetTrackingPrototype.Services
{
    public class SoftwareService
    {
        public SoftwareAsset GetOperatingSystem()
        {
            using (ManagementObjectSearcher searcher =
                new ManagementObjectSearcher(
                    "SELECT Caption, Version, Manufacturer " +
                    "FROM Win32_OperatingSystem"))
            {
                using (ManagementObjectCollection results =
                    searcher.Get())
                {
                    foreach (ManagementObject os in results)
                    {
                        return new SoftwareAsset
                        {
                            OperatingSystemName =
                                os["Caption"]?.ToString() ?? "",

                            Version =
                                os["Version"]?.ToString() ?? "",

                            Manufacturer =
                                os["Manufacturer"]?.ToString() ?? ""
                        };
                    }
                }
            }

            throw new InvalidOperationException(
                "Operating system information is unavailable.");
        }
    }
}