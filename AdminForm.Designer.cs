namespace CarService
{
    partial class AdminForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblBookings = new Label();
            dgvData = new DataGridView();
            lblCapStatus = new Label();
            cmbStatus = new ComboBox();
            btnUpdate = new Button();
            lblServices = new Label();
            lblCapService = new Label();
            lblCapPrice = new Label();
            txtService = new TextBox();
            txtPrice = new TextBox();
            btnAddService = new Button();
            btnUpdatePrice = new Button();
            btnDeleteService = new Button();
            dgvServices = new DataGridView();
            btnReport = new Button();
            btnLogout = new Button();
            backdrop = new BackdropPanel();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvServices).BeginInit();
            backdrop.SuspendLayout();
            SuspendLayout();
            // 
            // lblBookings
            // 
            lblBookings.AutoSize = true;
            lblBookings.BackColor = Color.Transparent;
            lblBookings.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBookings.ForeColor = Color.White;
            lblBookings.Location = new Point(60, 95);
            lblBookings.Name = "lblBookings";
            lblBookings.Size = new Size(388, 32);
            lblBookings.TabIndex = 0;
            lblBookings.Text = "My Bookings (Emergency in red)";
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.BackgroundColor = Color.FromArgb(70, 45, 130);
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(110, 70, 170);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(110, 70, 170);
            dgvData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 225, 250);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 20, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(150, 105, 190);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvData.DefaultCellStyle = dataGridViewCellStyle2;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.GridColor = Color.FromArgb(200, 180, 230);
            dgvData.Location = new Point(60, 127);
            dgvData.MultiSelect = false;
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.RowHeadersWidth = 51;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(551, 432);
            dgvData.TabIndex = 1;
            dgvData.CellFormatting += dgvData_CellFormatting;
            // 
            // lblCapStatus
            // 
            lblCapStatus.AutoSize = true;
            lblCapStatus.BackColor = Color.Transparent;
            lblCapStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapStatus.ForeColor = Color.White;
            lblCapStatus.Location = new Point(60, 623);
            lblCapStatus.Name = "lblCapStatus";
            lblCapStatus.Size = new Size(71, 28);
            lblCapStatus.TabIndex = 2;
            lblCapStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = Color.FromArgb(70, 45, 130);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 11F);
            cmbStatus.ForeColor = Color.White;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });
            cmbStatus.Location = new Point(135, 619);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(160, 33);
            cmbStatus.TabIndex = 3;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.White;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.Black;
            btnUpdate.Location = new Point(310, 613);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(190, 42);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update Status";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // lblServices
            // 
            lblServices.AutoSize = true;
            lblServices.BackColor = Color.Transparent;
            lblServices.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblServices.ForeColor = Color.White;
            lblServices.Location = new Point(641, 95);
            lblServices.Name = "lblServices";
            lblServices.Size = new Size(275, 32);
            lblServices.TabIndex = 5;
            lblServices.Text = "My Services and Prices";
            // 
            // lblCapService
            // 
            lblCapService.AutoSize = true;
            lblCapService.BackColor = Color.Transparent;
            lblCapService.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCapService.ForeColor = Color.White;
            lblCapService.Location = new Point(641, 127);
            lblCapService.Name = "lblCapService";
            lblCapService.Size = new Size(133, 25);
            lblCapService.TabIndex = 6;
            lblCapService.Text = "Service Name";
            // 
            // lblCapPrice
            // 
            lblCapPrice.AutoSize = true;
            lblCapPrice.BackColor = Color.Transparent;
            lblCapPrice.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCapPrice.ForeColor = Color.White;
            lblCapPrice.Location = new Point(930, 127);
            lblCapPrice.Name = "lblCapPrice";
            lblCapPrice.Size = new Size(97, 25);
            lblCapPrice.TabIndex = 7;
            lblCapPrice.Text = "Price (Tk)";
            // 
            // txtService
            // 
            txtService.BackColor = Color.FromArgb(114, 94, 162);
            txtService.BorderStyle = BorderStyle.None;
            txtService.Font = new Font("Segoe UI", 12F);
            txtService.ForeColor = Color.White;
            txtService.Location = new Point(641, 155);
            txtService.Name = "txtService";
            txtService.Size = new Size(269, 27);
            txtService.TabIndex = 8;
            txtService.Click += txtService_Click;
            // 
            // txtPrice
            // 
            txtPrice.BackColor = Color.FromArgb(114, 94, 162);
            txtPrice.BorderStyle = BorderStyle.None;
            txtPrice.Font = new Font("Segoe UI", 12F);
            txtPrice.ForeColor = Color.White;
            txtPrice.Location = new Point(930, 155);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(110, 27);
            txtPrice.TabIndex = 9;
            txtPrice.Click += txtPrice_Click;
            // 
            // btnAddService
            // 
            btnAddService.BackColor = Color.White;
            btnAddService.Cursor = Cursors.Hand;
            btnAddService.FlatAppearance.BorderSize = 0;
            btnAddService.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnAddService.FlatStyle = FlatStyle.Flat;
            btnAddService.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAddService.ForeColor = Color.Black;
            btnAddService.Location = new Point(641, 207);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(126, 40);
            btnAddService.TabIndex = 10;
            btnAddService.Text = "Add";
            btnAddService.UseVisualStyleBackColor = false;
            btnAddService.Click += btnAddService_Click;
            // 
            // btnUpdatePrice
            // 
            btnUpdatePrice.BackColor = Color.FromArgb(120, 99, 166);
            btnUpdatePrice.Cursor = Cursors.Hand;
            btnUpdatePrice.FlatAppearance.BorderColor = Color.White;
            btnUpdatePrice.FlatAppearance.BorderSize = 2;
            btnUpdatePrice.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 138, 188);
            btnUpdatePrice.FlatStyle = FlatStyle.Flat;
            btnUpdatePrice.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUpdatePrice.ForeColor = Color.White;
            btnUpdatePrice.Location = new Point(777, 207);
            btnUpdatePrice.Name = "btnUpdatePrice";
            btnUpdatePrice.Size = new Size(126, 40);
            btnUpdatePrice.TabIndex = 11;
            btnUpdatePrice.Text = "Set Price";
            btnUpdatePrice.UseVisualStyleBackColor = false;
            // 
            // btnDeleteService
            // 
            btnDeleteService.BackColor = Color.FromArgb(120, 99, 166);
            btnDeleteService.Cursor = Cursors.Hand;
            btnDeleteService.FlatAppearance.BorderColor = Color.White;
            btnDeleteService.FlatAppearance.BorderSize = 2;
            btnDeleteService.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 138, 188);
            btnDeleteService.FlatStyle = FlatStyle.Flat;
            btnDeleteService.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDeleteService.ForeColor = Color.White;
            btnDeleteService.Location = new Point(913, 207);
            btnDeleteService.Name = "btnDeleteService";
            btnDeleteService.Size = new Size(126, 40);
            btnDeleteService.TabIndex = 12;
            btnDeleteService.Text = "Delete";
            btnDeleteService.UseVisualStyleBackColor = false;
            // 
            // dgvServices
            // 
            dgvServices.AllowUserToAddRows = false;
            dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServices.BackgroundColor = Color.FromArgb(70, 45, 130);
            dgvServices.BorderStyle = BorderStyle.None;
            dgvServices.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvServices.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(110, 70, 170);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(110, 70, 170);
            dgvServices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 225, 250);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(40, 20, 80);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(150, 105, 190);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvServices.DefaultCellStyle = dataGridViewCellStyle4;
            dgvServices.EnableHeadersVisualStyles = false;
            dgvServices.GridColor = Color.FromArgb(200, 180, 230);
            dgvServices.Location = new Point(641, 261);
            dgvServices.MultiSelect = false;
            dgvServices.Name = "dgvServices";
            dgvServices.ReadOnly = true;
            dgvServices.RowHeadersVisible = false;
            dgvServices.RowHeadersWidth = 51;
            dgvServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServices.Size = new Size(399, 394);
            dgvServices.TabIndex = 13;
            // 
            // btnReport
            // 
            btnReport.BackColor = Color.White;
            btnReport.Cursor = Cursors.Hand;
            btnReport.FlatAppearance.BorderSize = 0;
            btnReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReport.ForeColor = Color.Black;
            btnReport.Location = new Point(710, 35);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(190, 40);
            btnReport.TabIndex = 14;
            btnReport.Text = "Report and Chart";
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += btnReport_Click_1;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(102, 84, 153);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.White;
            btnLogout.FlatAppearance.BorderSize = 2;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(140, 126, 178);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(910, 35);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(130, 40);
            btnLogout.TabIndex = 15;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // backdrop
            // 
            backdrop.BackColor = Color.FromArgb(52, 32, 120);
            backdrop.BottomColor = Color.FromArgb(150, 105, 190);
            backdrop.CardBounds = new Rectangle(20, 15, 1060, 670);
            backdrop.Controls.Add(btnLogout);
            backdrop.Controls.Add(btnReport);
            backdrop.Controls.Add(dgvServices);
            backdrop.Controls.Add(btnDeleteService);
            backdrop.Controls.Add(btnUpdatePrice);
            backdrop.Controls.Add(btnAddService);
            backdrop.Controls.Add(txtPrice);
            backdrop.Controls.Add(txtService);
            backdrop.Controls.Add(lblCapPrice);
            backdrop.Controls.Add(lblCapService);
            backdrop.Controls.Add(lblServices);
            backdrop.Controls.Add(btnUpdate);
            backdrop.Controls.Add(cmbStatus);
            backdrop.Controls.Add(lblCapStatus);
            backdrop.Controls.Add(dgvData);
            backdrop.Controls.Add(lblBookings);
            backdrop.Dock = DockStyle.Fill;
            backdrop.DrawCard = true;
            backdrop.Location = new Point(0, 0);
            backdrop.Name = "backdrop";
            backdrop.Size = new Size(1100, 700);
            backdrop.TabIndex = 0;
            backdrop.Title = "Admin Panel";
            backdrop.TitleBounds = new Rectangle(60, 27, 660, 56);
            backdrop.TitleSize = 22F;
            backdrop.TopColor = Color.FromArgb(52, 32, 120);
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(52, 32, 120);
            ClientSize = new Size(1100, 700);
            Controls.Add(backdrop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(1000, 680);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Panel";
            Load += AdminForm_Load;
            Resize += AdminForm_Resize;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvServices).EndInit();
            backdrop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private BackdropPanel backdrop;
        private Label lblBookings;
        private DataGridView dgvData;
        private Label lblCapStatus;
        private ComboBox cmbStatus;
        private Button btnUpdate;
        private Label lblServices;
        private Label lblCapService;
        private Label lblCapPrice;
        private TextBox txtService;
        private TextBox txtPrice;
        private Button btnAddService;
        private Button btnUpdatePrice;
        private Button btnDeleteService;
        private DataGridView dgvServices;
        private Button btnReport;
        private Button btnLogout;
    }
}
