using System;
using System.Windows.Forms;
using AssetTrackingPrototype.Forms;

namespace AssetTrackingPrototype
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new DashboardForm());
        }
    }
}