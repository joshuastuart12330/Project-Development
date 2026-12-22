using System.Drawing;
using System.Windows.Forms;

namespace AssetTrackingPrototype.Helpers
{
    public static class GridStyleHelper
    {
        // Apply consistent styling across management screens
        public static void ApplyStyle(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(24, 39, 58);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.ColumnHeadersHeight = 45;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 120, 160);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 240, 245);

            grid.RowTemplate.Height = 35;

            grid.GridColor = Color.Gainsboro;

            grid.BackgroundColor = Color.White;

            grid.BorderStyle = BorderStyle.None;

            grid.ReadOnly = true;

            grid.AllowUserToAddRows = false;

            grid.AllowUserToDeleteRows = false;

            grid.AllowUserToResizeRows = false;

            grid.RowHeadersVisible = false;

            grid.MultiSelect = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }
    }
}