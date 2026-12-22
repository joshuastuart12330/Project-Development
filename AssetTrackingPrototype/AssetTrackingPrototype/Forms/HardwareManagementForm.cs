using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Models;

namespace AssetTrackingPrototype.Forms
{
    public partial class HardwareManagementForm : Form
    {
        private readonly HardwareRepository hardwareRepository =
            new HardwareRepository();

        private DataTable hardwareTable;

        private bool isLoading;

        public HardwareManagementForm()
        {
            InitializeComponent();

            ConfigureGrid();

            Shown += HardwareManagementForm_Shown;

            txtSearch.TextChanged += txtSearch_TextChanged;

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnClose.Click += btnClose_Click;
        }

        // Convert the selected database row into a hardware object
        private HardwareAsset GetSelectedAsset()
        {
            if (dgvHardware.SelectedRows.Count == 0)
            {
                return null;
            }

            DataGridViewRow selectedRow =
                dgvHardware.SelectedRows[0];

            DataRowView rowView =
                selectedRow.DataBoundItem as DataRowView;

            if (rowView == null)
            {
                return null;
            }

            DataRow row = rowView.Row;

            return new HardwareAsset
            {
                AssetID = Convert.ToInt32(row["AssetID"]),

                SystemName = row["SystemName"].ToString(),

                Model = row["Model"].ToString(),

                Manufacturer = row["Manufacturer"].ToString(),

                AssetType = row["AssetType"].ToString(),

                IPAddress = row["IPAddress"].ToString(),

                Notes = row["Notes"].ToString(),

                EmployeeID = Convert.ToInt32(row["EmployeeID"]),

                PurchaseDate = row.IsNull("PurchaseDate")
                    ? (DateTime?)null
                    : Convert.ToDateTime(row["PurchaseDate"])
            };
        }

        private async void btnEdit_Click(
    object sender, EventArgs e)
        {
            HardwareAsset selectedAsset = GetSelectedAsset();

            if (selectedAsset == null)
            {
                MessageBox.Show(
                    "Please select a hardware asset to edit.",
                    "No Asset Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (Form1 editForm = new Form1(selectedAsset))
            {
                editForm.StartPosition =
                    FormStartPosition.CenterParent;

                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadHardwareAsync();
                }
            }
        }

        private async void HardwareManagementForm_Shown(
            object sender, EventArgs e)
        {
            await LoadHardwareAsync();
        }

        // Configure the appearance of the hardware table
        private void ConfigureGrid()
        {
            dgvHardware.EnableHeadersVisualStyles = false;

            dgvHardware.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(24, 39, 58);

            dgvHardware.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvHardware.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvHardware.ColumnHeadersHeight = 45;

            dgvHardware.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvHardware.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 120, 160);

            dgvHardware.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvHardware.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 240, 245);

            dgvHardware.RowTemplate.Height = 35;

            dgvHardware.GridColor = Color.Gainsboro;

            dgvHardware.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            dgvHardware.ReadOnly = true;

            dgvHardware.AllowUserToAddRows = false;

            dgvHardware.AllowUserToDeleteRows = false;

            dgvHardware.MultiSelect = false;

            dgvHardware.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        // Retrieve hardware records from the database
        private async Task LoadHardwareAsync()
        {
            if (isLoading)
                return;

            isLoading = true;

            btnRefresh.Enabled = false;
            btnAdd.Enabled = false;
            btnEdit.Enabled = false;

            lblStatus.Text = "Loading hardware assets...";

            try
            {
                DataTable results =
                    await hardwareRepository.GetAllHardwareAsync();

                if (IsDisposed || Disposing)
                    return;

                hardwareTable = results;

                dgvHardware.DataSource = hardwareTable;

                ConfigureColumns();

                ApplySearchFilter();
            }
            catch (SqlException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "Unable to load hardware assets. " +
                        "Click Refresh to retry.";
                }
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblStatus.Text =
                        "An unexpected error occurred.";
                }
            }
            finally
            {
                isLoading = false;

                if (!IsDisposed && !Disposing)
                {
                    btnRefresh.Enabled = true;
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = hardwareTable != null;
                }
            }
        }

        // Hide internal IDs and display readable column headings
        private void ConfigureColumns()
        {
            dgvHardware.Columns["AssetID"].Visible = false;
            dgvHardware.Columns["EmployeeID"].Visible = false;

            dgvHardware.Columns["SystemName"].HeaderText =
                "System Name";

            dgvHardware.Columns["Model"].HeaderText =
                "Model";

            dgvHardware.Columns["Manufacturer"].HeaderText =
                "Manufacturer";

            dgvHardware.Columns["AssetType"].HeaderText =
                "System Type";

            dgvHardware.Columns["IPAddress"].HeaderText =
                "IP Address";

            dgvHardware.Columns["PurchaseDate"].HeaderText =
                "Purchase Date";

            dgvHardware.Columns["Notes"].HeaderText =
                "Notes";

            dgvHardware.Columns["ResponsibleEmployee"].HeaderText =
                "Responsible Employee";

            dgvHardware.Columns["DepartmentName"].HeaderText =
                "Department";

            dgvHardware.Columns["PurchaseDate"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvHardware.Columns["PurchaseDate"]
                .DefaultCellStyle.NullValue = "Not recorded";

            dgvHardware.Columns["Notes"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;

            dgvHardware.Columns["Notes"].Width = 180;
        }

        private void txtSearch_TextChanged(
            object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        // Search existing records without another database request
        private void ApplySearchFilter()
        {
            if (hardwareTable == null)
                return;

            string search = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                hardwareTable.DefaultView.RowFilter = "";
            }
            else
            {
                string escapedSearch = EscapeSearchText(search);

                hardwareTable.DefaultView.RowFilter =
                    $"SystemName LIKE '%{escapedSearch}%' OR " +
                    $"Model LIKE '%{escapedSearch}%' OR " +
                    $"Manufacturer LIKE '%{escapedSearch}%' OR " +
                    $"AssetType LIKE '%{escapedSearch}%' OR " +
                    $"IPAddress LIKE '%{escapedSearch}%' OR " +
                    $"ResponsibleEmployee LIKE '%{escapedSearch}%' OR " +
                    $"DepartmentName LIKE '%{escapedSearch}%' OR " +
                    $"Notes LIKE '%{escapedSearch}%'";
            }

            lblStatus.Text =
                $"Showing {hardwareTable.DefaultView.Count} " +
                $"of {hardwareTable.Rows.Count} hardware assets.";
        }

        // Escape special characters used by DataView filters
        private string EscapeSearchText(string input)
        {
            System.Text.StringBuilder result =
                new System.Text.StringBuilder();

            foreach (char character in input)
            {
                switch (character)
                {
                    case '\'':
                        result.Append("''");
                        break;

                    case '[':
                        result.Append("[[]");
                        break;

                    case ']':
                        result.Append("[]]");
                        break;

                    case '%':
                        result.Append("[%]");
                        break;

                    case '*':
                        result.Append("[*]");
                        break;

                    default:
                        result.Append(character);
                        break;
                }
            }

            return result.ToString();
        }

        private async void btnAdd_Click(
            object sender, EventArgs e)
        {
            using (Form1 hardwareForm = new Form1())
            {
                hardwareForm.Text = "Add Hardware Asset";

                hardwareForm.StartPosition =
                    FormStartPosition.CenterParent;

                hardwareForm.ShowDialog(this);
            }

            await LoadHardwareAsync();
        }

        private async void btnRefresh_Click(
            object sender, EventArgs e)
        {
            await LoadHardwareAsync();
        }

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }
    }
}