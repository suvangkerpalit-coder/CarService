namespace CarService
{
    partial class CustomerForm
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
            lblCapServices = new Label();
            clbServices = new CheckedListBox();
            lblCapCompany = new Label();
            cmbCompany = new ComboBox();
            lblCapService = new Label();
            cmbServiceFilter = new ComboBox();
            lblCapCar = new Label();
            txtCarNo = new TextBox();
            chkEmergency = new CheckBox();
            lblWith = new Label();
            lblTotal = new Label();
            lnkClear = new Label();
            btnBook = new Button();
            btnLogout = new Button();
            btnTabChart = new Button();
            btnTabBookings = new Button();
            pnlChart = new BufferedPanel();
            dgvData = new DataGridView();
            backdrop = new BackdropPanel();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            backdrop.SuspendLayout();
            SuspendLayout();
            // 
            // lblCapServices
            // 
            lblCapServices.AutoSize = true;
            lblCapServices.BackColor = Color.Transparent;
            lblCapServices.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapServices.ForeColor = Color.White;
            lblCapServices.Location = new Point(60, 95);
            lblCapServices.Name = "lblCapServices";
            lblCapServices.Size = new Size(247, 28);
            lblCapServices.TabIndex = 0;
            lblCapServices.Text = "Services (cheapest company first)";
            lblCapServices.Click += lblCapServices_Click;
            // 
            // clbServices
            // 
            clbServices.BackColor = Color.FromArgb(70, 45, 130);
            clbServices.BorderStyle = BorderStyle.None;
            clbServices.CheckOnClick = true;
            clbServices.Font = new Font("Segoe UI", 10.5F);
            clbServices.ForeColor = Color.White;
            clbServices.FormattingEnabled = true;
            clbServices.HorizontalScrollbar = true;
            clbServices.Location = new Point(60, 127);
            clbServices.Name = "clbServices";
            clbServices.Size = new Size(526, 268);
            clbServices.TabIndex = 1;
            clbServices.ItemCheck += clbServices_ItemCheck;
            // 
            // lblCapCompany
            // 
            lblCapCompany.AutoSize = true;
            lblCapCompany.BackColor = Color.Transparent;
            lblCapCompany.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapCompany.ForeColor = Color.White;
            lblCapCompany.Location = new Point(626, 95);
            lblCapCompany.Name = "lblCapCompany";
            lblCapCompany.Size = new Size(92, 28);
            lblCapCompany.TabIndex = 2;
            lblCapCompany.Text = "Company";
            lblCapCompany.Click += lblCapCompany_Click;
            // 
            // cmbCompany
            // 
            cmbCompany.BackColor = Color.FromArgb(70, 45, 130);
            cmbCompany.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompany.FlatStyle = FlatStyle.Flat;
            cmbCompany.Font = new Font("Segoe UI", 11F);
            cmbCompany.ForeColor = Color.White;
            cmbCompany.FormattingEnabled = true;
            cmbCompany.Location = new Point(626, 123);
            cmbCompany.Name = "cmbCompany";
            cmbCompany.Size = new Size(197, 30);
            cmbCompany.TabIndex = 3;
            // 
            // lblCapService
            // 
            lblCapService.AutoSize = true;
            lblCapService.BackColor = Color.Transparent;
            lblCapService.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapService.ForeColor = Color.White;
            lblCapService.Location = new Point(843, 95);
            lblCapService.Name = "lblCapService";
            lblCapService.Size = new Size(72, 28);
            lblCapService.TabIndex = 4;
            lblCapService.Text = "Service";
            lblCapService.Click += lblCapService_Click;
            // 
            // cmbServiceFilter
            // 
            cmbServiceFilter.BackColor = Color.FromArgb(70, 45, 130);
            cmbServiceFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServiceFilter.FlatStyle = FlatStyle.Flat;
            cmbServiceFilter.Font = new Font("Segoe UI", 11F);
            cmbServiceFilter.ForeColor = Color.White;
            cmbServiceFilter.FormattingEnabled = true;
            cmbServiceFilter.Location = new Point(843, 123);
            cmbServiceFilter.Name = "cmbServiceFilter";
            cmbServiceFilter.Size = new Size(197, 30);
            cmbServiceFilter.TabIndex = 5;
            // 
            // lblCapCar
            // 
            lblCapCar.AutoSize = true;
            lblCapCar.BackColor = Color.Transparent;
            lblCapCar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapCar.ForeColor = Color.White;
            lblCapCar.Location = new Point(626, 169);
            lblCapCar.Name = "lblCapCar";
            lblCapCar.Size = new Size(114, 28);
            lblCapCar.TabIndex = 6;
            lblCapCar.Text = "Car Number";
            lblCapCar.Click += lblCapCar_Click;
            // 
            // txtCarNo
            // 
            txtCarNo.BackColor = Color.FromArgb(116, 95, 163);
            txtCarNo.BorderStyle = BorderStyle.None;
            txtCarNo.Font = new Font("Segoe UI", 12F);
            txtCarNo.ForeColor = Color.White;
            txtCarNo.Location = new Point(626, 197);
            txtCarNo.Name = "txtCarNo";
            txtCarNo.PlaceholderText = "e.g. DHAKA-1234";
            txtCarNo.Size = new Size(414, 26);
            txtCarNo.TabIndex = 7;
            txtCarNo.Click += txtCarNo_Click;
            // 
            // chkEmergency
            // 
            chkEmergency.AutoSize = true;
            chkEmergency.BackColor = Color.Transparent;
            chkEmergency.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            chkEmergency.ForeColor = Color.White;
            chkEmergency.Location = new Point(626, 245);
            chkEmergency.Name = "chkEmergency";
            chkEmergency.Size = new Size(178, 25);
            chkEmergency.TabIndex = 8;
            chkEmergency.Text = "Emergency (+500 Tk)";
            chkEmergency.UseVisualStyleBackColor = false;
            chkEmergency.CheckedChanged += chkEmergency_CheckedChanged;
            // 
            // lblWith
            // 
            lblWith.AutoSize = true;
            lblWith.BackColor = Color.Transparent;
            lblWith.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblWith.ForeColor = Color.White;
            lblWith.Location = new Point(626, 281);
            lblWith.Name = "lblWith";
            lblWith.Size = new Size(240, 25);
            lblWith.TabIndex = 9;
            lblWith.Text = "Booking with: (tick a service)";
            lblWith.Click += lblWith_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(626, 311);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(126, 38);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Total: 0 Tk";
            lblTotal.Click += lblTotal_Click;
            // 
            // lnkClear
            // 
            lnkClear.AutoSize = true;
            lnkClear.BackColor = Color.Transparent;
            lnkClear.Cursor = Cursors.Hand;
            lnkClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline);
            lnkClear.ForeColor = Color.White;
            lnkClear.Location = new Point(930, 321);
            lnkClear.Name = "lnkClear";
            lnkClear.Size = new Size(102, 20);
            lnkClear.TabIndex = 11;
            lnkClear.Text = "Clear selection";
            lnkClear.Click += lnkClear_Click;
            // 
            // btnBook
            // 
            btnBook.BackColor = Color.White;
            btnBook.Cursor = Cursors.Hand;
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBook.ForeColor = Color.Black;
            btnBook.Location = new Point(626, 359);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(197, 42);
            btnBook.TabIndex = 12;
            btnBook.Text = "Book Service";
            btnBook.UseVisualStyleBackColor = false;
            btnBook.Click += btnBook_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(133, 108, 176);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.White;
            btnLogout.FlatAppearance.BorderSize = 2;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(163, 144, 195);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(843, 359);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(197, 42);
            btnLogout.TabIndex = 13;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnTabChart
            // 
            btnTabChart.BackColor = Color.White;
            btnTabChart.Cursor = Cursors.Hand;
            btnTabChart.FlatAppearance.BorderSize = 0;
            btnTabChart.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnTabChart.FlatStyle = FlatStyle.Flat;
            btnTabChart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTabChart.ForeColor = Color.Black;
            btnTabChart.Location = new Point(60, 419);
            btnTabChart.Name = "btnTabChart";
            btnTabChart.Size = new Size(200, 36);
            btnTabChart.TabIndex = 14;
            btnTabChart.Text = "Price Comparison";
            btnTabChart.UseVisualStyleBackColor = false;
            btnTabChart.Click += btnTabChart_Click;
            // 
            // btnTabBookings
            // 
            btnTabBookings.BackColor = Color.FromArgb(138, 112, 180);
            btnTabBookings.Cursor = Cursors.Hand;
            btnTabBookings.FlatAppearance.BorderColor = Color.White;
            btnTabBookings.FlatAppearance.BorderSize = 2;
            btnTabBookings.FlatAppearance.MouseOverBackColor = Color.FromArgb(167, 147, 198);
            btnTabBookings.FlatStyle = FlatStyle.Flat;
            btnTabBookings.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTabBookings.ForeColor = Color.White;
            btnTabBookings.Location = new Point(270, 419);
            btnTabBookings.Name = "btnTabBookings";
            btnTabBookings.Size = new Size(170, 36);
            btnTabBookings.TabIndex = 15;
            btnTabBookings.Text = "My Bookings";
            btnTabBookings.UseVisualStyleBackColor = false;
            btnTabBookings.Click += btnTabBookings_Click;
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.FromArgb(70, 45, 130);
            pnlChart.Location = new Point(60, 465);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(980, 270);
            pnlChart.TabIndex = 16;
            pnlChart.Paint += pnlChart_Paint;
            pnlChart.MouseClick += pnlChart_MouseClick;
            pnlChart.MouseMove += pnlChart_MouseMove;
            // 
            // dgvData
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(110, 70, 170);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(110, 70, 170);
            dgvData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 225, 250);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(40, 20, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(150, 105, 190);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dgvData.DefaultCellStyle = dataGridViewCellStyle2;
            dgvData.AllowUserToAddRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.BackgroundColor = Color.FromArgb(70, 45, 130);
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.GridColor = Color.FromArgb(200, 180, 230);
            dgvData.Location = new Point(60, 465);
            dgvData.MultiSelect = false;
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(980, 270);
            dgvData.TabIndex = 17;
            dgvData.Visible = false;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // backdrop
            // 
            backdrop.BackColor = Color.FromArgb(52, 32, 120);
            backdrop.BottomColor = Color.FromArgb(150, 105, 190);
            backdrop.CardBounds = new Rectangle(20, 15, 1060, 750);
            backdrop.Controls.Add(dgvData);
            backdrop.Controls.Add(pnlChart);
            backdrop.Controls.Add(btnTabBookings);
            backdrop.Controls.Add(btnTabChart);
            backdrop.Controls.Add(btnLogout);
            backdrop.Controls.Add(btnBook);
            backdrop.Controls.Add(lnkClear);
            backdrop.Controls.Add(lblTotal);
            backdrop.Controls.Add(lblWith);
            backdrop.Controls.Add(chkEmergency);
            backdrop.Controls.Add(txtCarNo);
            backdrop.Controls.Add(lblCapCar);
            backdrop.Controls.Add(cmbServiceFilter);
            backdrop.Controls.Add(lblCapService);
            backdrop.Controls.Add(cmbCompany);
            backdrop.Controls.Add(lblCapCompany);
            backdrop.Controls.Add(clbServices);
            backdrop.Controls.Add(lblCapServices);
            backdrop.Dock = DockStyle.Fill;
            backdrop.DrawCard = true;
            backdrop.Location = new Point(0, 0);
            backdrop.Name = "backdrop";
            backdrop.Size = new Size(1100, 780);
            backdrop.TabIndex = 0;
            backdrop.Title = "Customer Dashboard";
            backdrop.TitleBounds = new Rectangle(20, 27, 1060, 56);
            backdrop.TitleSize = 24F;
            backdrop.TitleCentered = true;
            backdrop.TopColor = Color.FromArgb(52, 32, 120);
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(52, 32, 120);
            ClientSize = new Size(1100, 780);
            Controls.Add(backdrop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(1000, 760);
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Dashboard";
            Load += CustomerForm_Load;
            Resize += CustomerForm_Resize;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            backdrop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private BackdropPanel backdrop;
        private Label lblCapServices;
        private CheckedListBox clbServices;
        private Label lblCapCompany;
        private ComboBox cmbCompany;
        private Label lblCapService;
        private ComboBox cmbServiceFilter;
        private Label lblCapCar;
        private TextBox txtCarNo;
        private CheckBox chkEmergency;
        private Label lblWith;
        private Label lblTotal;
        private Label lnkClear;
        private Button btnBook;
        private Button btnLogout;
        private Button btnTabChart;
        private Button btnTabBookings;
        private BufferedPanel pnlChart;
        private DataGridView dgvData;
    }
}
