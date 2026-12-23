using System;
using System.Management;
using Microsoft.Win32;
using AssetTrackingPrototype.Models;

namespace AssetTrackingPrototype.Services
{
    public class SoftwareService
    {
        // Retrieve operating system information from Windows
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
                        using (os)
                        {
                            SoftwareAsset software = new SoftwareAsset
                            {
                                OperatingSystemName =
                                    os["Caption"]?.ToString().Trim() ?? "",

                                Version =
                                    os["Version"]?.ToString().Trim() ?? "",

                                Manufacturer =
                                    os["Manufacturer"]?.ToString().Trim() ?? ""
                            };

                            // WMI omits the update revision, which NVD needs
                            object revision = Registry.GetValue(
                                @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion",
                                "UBR", null);

                            if (revision != null)
                                software.Version += "." + revision;

                            return software;
                        }
                    }
                }
            }

            throw new InvalidOperationException(
                "Operating system information is unavailable.");
        }
    }
}