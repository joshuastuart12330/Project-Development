namespace AssetTrackingPrototype.Forms
{
    partial class EmployeeDashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblCompany = new System.Windows.Forms.Label();
            this.btnMyAssets = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.pnlHardware = new System.Windows.Forms.Panel();
            this.pnlSoftware = new System.Windows.Forms.Panel();
            this.lblHardwareTitle = new System.Windows.Forms.Label();
            this.lblHardwareCount = new System.Windows.Forms.Label();
            this.lblSoftwareTitle = new System.Windows.Forms.Label();
            this.lblSoftwareCount = new System.Windows.Forms.Label();
            this.lblHardwareHeading = new System.Windows.Forms.Label();
            this.dgvMyHardware = new System.Windows.Forms.DataGridView();
            this.lblSoftwareHeading = new System.Windows.Forms.Label();
            this.dgvMySoftware = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlHardware.SuspendLayout();
            this.pnlSoftware.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyHardware)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySoftware)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.pnlSidebar.Controls.Add(this.btnExit);
            this.pnlSidebar.Controls.Add(this.btnRefresh);
            this.pnlSidebar.Controls.Add(this.btnMyAssets);
            this.pnlSidebar.Controls.Add(this.lblCompany);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 741);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCompany.ForeColor = System.Drawing.Color.White;
            this.lblCompany.Location = new System.Drawing.Point(15, 25);
            this.lblCompany.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(156, 32);
            this.lblCompany.TabIndex = 0;
            this.lblCompany.Text = "ScottishGlen";
            // 
            // btnMyAssets
            // 
            this.btnMyAssets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(160)))));
            this.btnMyAssets.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyAssets.FlatAppearance.BorderSize = 0;
            this.btnMyAssets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyAssets.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnMyAssets.ForeColor = System.Drawing.Color.White;
            this.btnMyAssets.Location = new System.Drawing.Point(10, 100);
            this.btnMyAssets.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnMyAssets.Name = "btnMyAssets";
            this.btnMyAssets.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnMyAssets.Size = new System.Drawing.Size(210, 45);
            this.btnMyAssets.TabIndex = 1;
            this.btnMyAssets.Text = "My Assets";
            this.btnMyAssets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyAssets.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(10, 155);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnRefresh.Size = new System.Drawing.Size(210, 45);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExit
            // 
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(10, 210);
            this.btnExit.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnExit.Size = new System.Drawing.Size(210, 45);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.lblTitle.Location = new System.Drawing.Point(260, 20);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(171, 45);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "My Assets";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.lblWelcome.Location = new System.Drawing.Point(265, 70);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(74, 21);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Welcome";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.ForeColor = System.Drawing.Color.DimGray;
            this.lblDepartment.Location = new System.Drawing.Point(265, 98);
            this.lblDepartment.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(120, 25);
            this.lblDepartment.TabIndex = 3;
            this.lblDepartment.Text = "Department";
            // 
            // pnlHardware
            // 
            this.pnlHardware.BackColor = System.Drawing.Color.White;
            this.pnlHardware.Controls.Add(this.lblHardwareCount);
            this.pnlHardware.Controls.Add(this.lblHardwareTitle);
            this.pnlHardware.Location = new System.Drawing.Point(265, 140);
            this.pnlHardware.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlHardware.Name = "pnlHardware";
            this.pnlHardware.Size = new System.Drawing.Size(400, 100);
            this.pnlHardware.TabIndex = 4;
            // 
            // pnlSoftware
            // 
            this.pnlSoftware.BackColor = System.Drawing.Color.White;
            this.pnlSoftware.Controls.Add(this.lblSoftwareCount);
            this.pnlSoftware.Controls.Add(this.lblSoftwareTitle);
            this.pnlSoftware.Location = new System.Drawing.Point(685, 140);
            this.pnlSoftware.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.pnlSoftware.Name = "pnlSoftware";
            this.pnlSoftware.Size = new System.Drawing.Size(400, 100);
            this.pnlSoftware.TabIndex = 5;
            // 
            // lblHardwareTitle
            // 
            this.lblHardwareTitle.AutoSize = true;
            this.lblHardwareTitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblHardwareTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblHardwareTitle.Location = new System.Drawing.Point(24, 15);
            this.lblHardwareTitle.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblHardwareTitle.Name = "lblHardwareTitle";
            this.lblHardwareTitle.Size = new System.Drawing.Size(138, 20);
            this.lblHardwareTitle.TabIndex = 6;
            this.lblHardwareTitle.Text = "Assigned Hardware";
            // 
            // lblHardwareCount
            // 
            this.lblHardwareCount.AutoSize = true;
            this.lblHardwareCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblHardwareCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(160)))));
            this.lblHardwareCount.Location = new System.Drawing.Point(24, 51);
            this.lblHardwareCount.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblHardwareCount.Name = "lblHardwareCount";
            this.lblHardwareCount.Size = new System.Drawing.Size(120, 47);
            this.lblHardwareCount.TabIndex = 7;
            this.lblHardwareCount.Text = "label1";
            // 
            // lblSoftwareTitle
            // 
            this.lblSoftwareTitle.AutoSize = true;
            this.lblSoftwareTitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSoftwareTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblSoftwareTitle.Location = new System.Drawing.Point(24, 15);
            this.lblSoftwareTitle.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblSoftwareTitle.Name = "lblSoftwareTitle";
            this.lblSoftwareTitle.Size = new System.Drawing.Size(132, 20);
            this.lblSoftwareTitle.TabIndex = 0;
            this.lblSoftwareTitle.Text = "Assigned Software";
            // 
            // lblSoftwareCount
            // 
            this.lblSoftwareCount.AutoSize = true;
            this.lblSoftwareCount.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblSoftwareCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(150)))), ((int)(((byte)(100)))));
            this.lblSoftwareCount.Location = new System.Drawing.Point(24, 51);
            this.lblSoftwareCount.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblSoftwareCount.Name = "lblSoftwareCount";
            this.lblSoftwareCount.Size = new System.Drawing.Size(120, 47);
            this.lblSoftwareCount.TabIndex = 1;
            this.lblSoftwareCount.Text = "label1";
            // 
            // lblHardwareHeading
            // 
            this.lblHardwareHeading.AutoSize = true;
            this.lblHardwareHeading.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHardwareHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.lblHardwareHeading.Location = new System.Drawing.Point(265, 255);
            this.lblHardwareHeading.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblHardwareHeading.Name = "lblHardwareHeading";
            this.lblHardwareHeading.Size = new System.Drawing.Size(133, 25);
            this.lblHardwareHeading.TabIndex = 6;
            this.lblHardwareHeading.Text = "My Hardware";
            // 
            // dgvMyHardware
            // 
            this.dgvMyHardware.AllowUserToAddRows = false;
            this.dgvMyHardware.AllowUserToDeleteRows = false;
            this.dgvMyHardware.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMyHardware.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvMyHardware.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyHardware.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMyHardware.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyHardware.Location = new System.Drawing.Point(265, 290);
            this.dgvMyHardware.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.dgvMyHardware.MultiSelect = false;
            this.dgvMyHardware.Name = "dgvMyHardware";
            this.dgvMyHardware.ReadOnly = true;
            this.dgvMyHardware.RowHeadersVisible = false;
            this.dgvMyHardware.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyHardware.Size = new System.Drawing.Size(820, 150);
            this.dgvMyHardware.TabIndex = 7;
            // 
            // lblSoftwareHeading
            // 
            this.lblSoftwareHeading.AutoSize = true;
            this.lblSoftwareHeading.Location = new System.Drawing.Point(265, 455);
            this.lblSoftwareHeading.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblSoftwareHeading.Name = "lblSoftwareHeading";
            this.lblSoftwareHeading.Size = new System.Drawing.Size(125, 25);
            this.lblSoftwareHeading.TabIndex = 8;
            this.lblSoftwareHeading.Text = "My Software";
            // 
            // dgvMySoftware
            // 
            this.dgvMySoftware.AllowUserToAddRows = false;
            this.dgvMySoftware.AllowUserToDeleteRows = false;
            this.dgvMySoftware.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMySoftware.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMySoftware.BackgroundColor = System.Drawing.Color.White;
            this.dgvMySoftware.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMySoftware.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMySoftware.Location = new System.Drawing.Point(265, 490);
            this.dgvMySoftware.MultiSelect = false;
            this.dgvMySoftware.Name = "dgvMySoftware";
            this.dgvMySoftware.ReadOnly = true;
            this.dgvMySoftware.RowHeadersVisible = false;
            this.dgvMySoftware.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMySoftware.Size = new System.Drawing.Size(820, 150);
            this.dgvMySoftware.TabIndex = 9;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(265, 665);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(203, 25);
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "Loading your assets...";
            // 
            // EmployeeDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1134, 741);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dgvMySoftware);
            this.Controls.Add(this.lblSoftwareHeading);
            this.Controls.Add(this.dgvMyHardware);
            this.Controls.Add(this.lblHardwareHeading);
            this.Controls.Add(this.pnlSoftware);
            this.Controls.Add(this.pnlHardware);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.Location = new System.Drawing.Point(265, 490);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.MinimumSize = new System.Drawing.Size(1100, 750);
            this.Name = "EmployeeDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ScottishGlen - My Assets";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlHardware.ResumeLayout(false);
            this.pnlHardware.PerformLayout();
            this.pnlSoftware.ResumeLayout(false);
            this.pnlSoftware.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyHardware)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySoftware)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnMyAssets;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Panel pnlHardware;
        private System.Windows.Forms.Label lblHardwareCount;
        private System.Windows.Forms.Label lblHardwareTitle;
        private System.Windows.Forms.Panel pnlSoftware;
        private System.Windows.Forms.Label lblSoftwareTitle;
        private System.Windows.Forms.Label lblSoftwareCount;
        private System.Windows.Forms.Label lblHardwareHeading;
        private System.Windows.Forms.DataGridView dgvMyHardware;
        private System.Windows.Forms.Label lblSoftwareHeading;
        private System.Windows.Forms.DataGridView dgvMySoftware;
        private System.Windows.Forms.Label lblStatus;
    }
}