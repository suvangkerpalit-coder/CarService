namespace CarService
{
    partial class SuperAdminForm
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
            btnOverview = new Button();
            lblReq = new Label();
            dgvRequests = new DataGridView();
            btnAccept = new Button();
            btnReject = new Button();
            lblUsers = new Label();
            btnDelete = new Button();
            btnLogout = new Button();
            dgvData = new DataGridView();
            backdrop = new BackdropPanel();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            backdrop.SuspendLayout();
            SuspendLayout();
            // 
            // btnOverview
            // 
            btnOverview.BackColor = Color.White;
            btnOverview.Cursor = Cursors.Hand;
            btnOverview.FlatAppearance.BorderSize = 0;
            btnOverview.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnOverview.FlatStyle = FlatStyle.Flat;
            btnOverview.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOverview.ForeColor = Color.Black;
            btnOverview.Location = new Point(720, 35);
            btnOverview.Name = "btnOverview";
            btnOverview.Size = new Size(220, 40);
            btnOverview.TabIndex = 0;
            btnOverview.Text = "Overview and Charts";
            btnOverview.UseVisualStyleBackColor = false;
            btnOverview.Click += btnOverview_Click;
            // 
            // lblReq
            // 
            lblReq.AutoSize = true;
            lblReq.BackColor = Color.Transparent;
            lblReq.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblReq.ForeColor = Color.White;
            lblReq.Location = new Point(60, 95);
            lblReq.Name = "lblReq";
            lblReq.Size = new Size(365, 32);
            lblReq.TabIndex = 1;
            lblReq.Text = "Company Requests (Pending or Rejected)";
            // 
            // dgvRequests
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(110, 70, 170);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(110, 70, 170);
            dgvRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 225, 250);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 20, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(150, 105, 190);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dgvRequests.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.FromArgb(70, 45, 130);
            dgvRequests.BorderStyle = BorderStyle.None;
            dgvRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.EnableHeadersVisualStyles = false;
            dgvRequests.GridColor = Color.FromArgb(200, 180, 230);
            dgvRequests.Location = new Point(60, 129);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(880, 140);
            dgvRequests.TabIndex = 2;
            dgvRequests.CellFormatting += Grid_CellFormatting;
            // 
            // btnAccept
            // 
            btnAccept.BackColor = Color.White;
            btnAccept.Cursor = Cursors.Hand;
            btnAccept.FlatAppearance.BorderSize = 0;
            btnAccept.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnAccept.FlatStyle = FlatStyle.Flat;
            btnAccept.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAccept.ForeColor = Color.Black;
            btnAccept.Location = new Point(60, 283);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(170, 42);
            btnAccept.TabIndex = 3;
            btnAccept.Text = "Accept";
            btnAccept.UseVisualStyleBackColor = false;
            btnAccept.Click += btnAccept_Click;
            // 
            // btnReject
            // 
            btnReject.BackColor = Color.FromArgb(131, 107, 174);
            btnReject.Cursor = Cursors.Hand;
            btnReject.FlatAppearance.BorderColor = Color.White;
            btnReject.FlatAppearance.BorderSize = 2;
            btnReject.FlatAppearance.MouseOverBackColor = Color.FromArgb(162, 144, 194);
            btnReject.FlatStyle = FlatStyle.Flat;
            btnReject.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReject.ForeColor = Color.White;
            btnReject.Location = new Point(250, 283);
            btnReject.Name = "btnReject";
            btnReject.Size = new Size(170, 42);
            btnReject.TabIndex = 4;
            btnReject.Text = "Reject";
            btnReject.UseVisualStyleBackColor = false;
            btnReject.Click += btnReject_Click;
            // 
            // lblUsers
            // 
            lblUsers.AutoSize = true;
            lblUsers.BackColor = Color.Transparent;
            lblUsers.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUsers.ForeColor = Color.White;
            lblUsers.Location = new Point(60, 359);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(229, 32);
            lblUsers.TabIndex = 5;
            lblUsers.Text = "All Users and Companies";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(138, 111, 179);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.White;
            btnDelete.FlatAppearance.BorderSize = 2;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(167, 147, 198);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(580, 351);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(170, 42);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete Company";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(138, 111, 179);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.White;
            btnLogout.FlatAppearance.BorderSize = 2;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(167, 147, 198);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(770, 351);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(170, 42);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // dgvData
            // 
            dataGridViewCellStyle3.BackColor = Color.FromArgb(110, 70, 170);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(110, 70, 170);
            dgvData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 225, 250);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(40, 20, 80);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(150, 105, 190);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dgvData.DefaultCellStyle = dataGridViewCellStyle4;
            dgvData.AllowUserToAddRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.BackgroundColor = Color.FromArgb(70, 45, 130);
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.GridColor = Color.FromArgb(200, 180, 230);
            dgvData.Location = new Point(60, 409);
            dgvData.MultiSelect = false;
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(880, 226);
            dgvData.TabIndex = 8;
            dgvData.CellFormatting += Grid_CellFormatting;
            // 
            // backdrop
            // 
            backdrop.BackColor = Color.FromArgb(52, 32, 120);
            backdrop.BottomColor = Color.FromArgb(150, 105, 190);
            backdrop.CardBounds = new Rectangle(20, 15, 960, 650);
            backdrop.Controls.Add(dgvData);
            backdrop.Controls.Add(btnLogout);
            backdrop.Controls.Add(btnDelete);
            backdrop.Controls.Add(lblUsers);
            backdrop.Controls.Add(btnReject);
            backdrop.Controls.Add(btnAccept);
            backdrop.Controls.Add(dgvRequests);
            backdrop.Controls.Add(lblReq);
            backdrop.Controls.Add(btnOverview);
            backdrop.Dock = DockStyle.Fill;
            backdrop.DrawCard = true;
            backdrop.Location = new Point(0, 0);
            backdrop.Name = "backdrop";
            backdrop.Size = new Size(1000, 680);
            backdrop.TabIndex = 0;
            backdrop.Title = "SuperAdmin Dashboard";
            backdrop.TitleBounds = new Rectangle(60, 27, 640, 56);
            backdrop.TitleSize = 24F;
            backdrop.TopColor = Color.FromArgb(52, 32, 120);
            // 
            // SuperAdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(52, 32, 120);
            ClientSize = new Size(1000, 680);
            Controls.Add(backdrop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(900, 640);
            Name = "SuperAdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SuperAdmin Dashboard";
            Load += SuperAdminForm_Load;
            Resize += SuperAdminForm_Resize;
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            backdrop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private BackdropPanel backdrop;
        private Button btnOverview;
        private Label lblReq;
        private DataGridView dgvRequests;
        private Button btnAccept;
        private Button btnReject;
        private Label lblUsers;
        private Button btnDelete;
        private Button btnLogout;
        private DataGridView dgvData;
    }
}
