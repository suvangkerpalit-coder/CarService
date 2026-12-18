using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace CarService
{
    public partial class AdminForm : Form
    {
        int companyId;               // এই company র id (login করা Admin এর UserId)
        string companyName = "";     // company র নাম

        Rectangle card;              // মাঝের কাচের কার্ড
        Label lblBookings;           // বিভাগের নাম গুলো
        Label lblServices;
        Label lblCapService;
        Label lblCapPrice;
        Label lblCapStatus;
        DataGridView dgvServices = new DataGridView();      // service এর table (code দিয়ে বানানো)
        Button btnUpdatePrice = new Button();               // Set Price বাটন (code দিয়ে বানানো)
        Button btnDeleteService = new Button();             // Delete বাটন (code দিয়ে বানানো)
        Button btnReport = new Button();                    // Report and Chart বাটন (code দিয়ে বানানো)

        public AdminForm(int id)
        {
            InitializeComponent();
            companyId = id;
            SetupOnce();
            DoLayout();

            // event গুলো জুড়ে দেওয়া
            this.Paint -= AdminForm_Paint;
            this.Paint += AdminForm_Paint;
            this.Resize -= AdminForm_Resize;
            this.Resize += AdminForm_Resize;
            this.Load -= AdminForm_Load;
            this.Load += AdminForm_Load;
            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnAddService.Click -= btnAddService_Click;
            btnAddService.Click += btnAddService_Click;
            btnUpdatePrice.Click -= btnUpdatePrice_Click;
            btnUpdatePrice.Click += btnUpdatePrice_Click;
            btnDeleteService.Click -= btnDeleteService_Click;
            btnDeleteService.Click += btnDeleteService_Click;
            btnReport.Click -= btnReport_Click;
            btnReport.Click += btnReport_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
            dgvData.CellFormatting -= dgvData_CellFormatting;
            dgvData.CellFormatting += dgvData_CellFormatting;
            dgvServices.CellClick -= dgvServices_CellClick;
            dgvServices.CellClick += dgvServices_CellClick;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Admin Panel";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 680);
            this.ClientSize = new Size(1100, 700);
            this.DoubleBuffered = true;

            // পুরনো Label গুলো লুকাও
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                {
                    c.Visible = false;
                }
            }

            lblBookings = Theme.MakeLabel("My Bookings (Emergency in red)", 14, true, 0, 0);
            lblServices = Theme.MakeLabel("My Services and Prices", 14, true, 0, 0);
            lblCapService = Theme.MakeLabel("Service Name", 11, true, 0, 0);
            lblCapPrice = Theme.MakeLabel("Price (Tk)", 11, true, 0, 0);
            lblCapStatus = Theme.MakeLabel("Status", 12, true, 0, 0);

            this.Controls.Add(lblBookings);
            this.Controls.Add(lblServices);
            this.Controls.Add(lblCapService);
            this.Controls.Add(lblCapPrice);
            this.Controls.Add(lblCapStatus);
            this.Controls.Add(dgvServices);
            this.Controls.Add(btnUpdatePrice);
            this.Controls.Add(btnDeleteService);
            this.Controls.Add(btnReport);

            // Status এর তালিকা
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedIndex = 0;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.BackColor = Theme.Dark;
            cmbStatus.ForeColor = Color.White;
            cmbStatus.Font = new Font("Segoe UI", 11);

            Theme.StyleGrid(dgvData);
            Theme.StyleGrid(dgvServices);
        }

        // window এর মাপ অনুযায়ী সবকিছু বসানো (বড়-ছোট করলে আবার চলে)
        void DoLayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            if (w < 200 || h < 200)
            {
                return;
            }

            card = new Rectangle(20, 15, w - 40, h - 30);
            int left = card.Left + 40;
            int inner = card.Width - 80;

            int gap = 30;
            int leftW = (int)((inner - gap) * 0.58);   // বাঁ পাশ: booking
            int rx = left + leftW + gap;               // ডান পাশ: service
            int rightW = inner - gap - leftW;

            // উপরের ডানে: Report and Chart আর Logout
            Theme.StyleOutlineButton(btnLogout, "Logout", card.Right - 40 - 130, card.Top + 20, 130, 40, h);
            Theme.StyleWhiteButton(btnReport, "Report and Chart", card.Right - 40 - 130 - 10 - 190, card.Top + 20, 190, 40);

            // ----- বাঁ পাশ: booking -----
            lblBookings.Location = new Point(left, card.Top + 80);

            int statusY = card.Bottom - 30 - 42;
            dgvData.SetBounds(left, card.Top + 112, leftW, statusY - 24 - (card.Top + 112));

            lblCapStatus.Location = new Point(left, statusY + 10);
            cmbStatus.SetBounds(left + 75, statusY + 6, 160, 30);
            Theme.StyleWhiteButton(btnUpdate, "Update Status", left + 250, statusY, 190, 42);

            // ----- ডান পাশ: service -----
            lblServices.Location = new Point(rx, card.Top + 80);

            int priceW = 110;
            int nameW = rightW - priceW - 20;
            lblCapService.Location = new Point(rx, card.Top + 112);
            lblCapPrice.Location = new Point(rx + nameW + 20, card.Top + 112);
            Theme.StyleBox(txtService, rx, card.Top + 140, nameW, h);
            Theme.StyleBox(txtPrice, rx + nameW + 20, card.Top + 140, priceW, h);

            int bw = (rightW - 20) / 3;
            int by = card.Top + 192;
            Theme.StyleWhiteButton(btnAddService, "Add", rx, by, bw, 40);
            Theme.StyleOutlineButton(btnUpdatePrice, "Set Price", rx + bw + 10, by, bw, 40, h);
            Theme.StyleOutlineButton(btnDeleteService, "Delete", rx + 2 * (bw + 10), by, bw, 40, h);

            dgvServices.SetBounds(rx, card.Top + 246, rightW, card.Bottom - 30 - (card.Top + 246));
        }

        private void AdminForm_Resize(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
        }

        // পেছনের gradient, কার্ড, দাগ আর উপরের নাম আঁকা
        private void AdminForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Theme.DrawBackground(g, ClientRectangle, card);
            Theme.Underline(g, txtService);
            Theme.Underline(g, txtPrice);

            string title = (companyName == "") ? "Admin Panel" : companyName + " - Admin Panel";

            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (Font f = new Font("Segoe UI", 22, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(150, 25, 10, 70)))
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                RectangleF r = new RectangleF(card.Left + 40, card.Top + 12, card.Width - 40 - 360, 56);
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString(title, f, shadow, rs, sf);
                g.DrawString(title, f, Brushes.White, r, sf);
            }
        }

        // Emergency booking এর সারি হালকা লাল করা
        private void dgvData_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvData.Columns.Contains("Priority"))
            {
                return;
            }

            object v = dgvData.Rows[e.RowIndex].Cells["Priority"].Value;
            if (v != null && v.ToString() == "EMERGENCY")
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 215, 215);
                e.CellStyle.ForeColor = Color.FromArgb(150, 20, 20);
            }
        }

        // service এর সারিতে click করলে নাম আর দাম ঘরে চলে আসে
        private void dgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            txtService.Text = Convert.ToString(dgvServices.Rows[e.RowIndex].Cells["ServiceName"].Value);
            txtPrice.Text = Convert.ToString(dgvServices.Rows[e.RowIndex].Cells["Price"].Value);
        }

        // শুধু এই company র booking
        void LoadBookings()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT b.BookingId, u.Name AS Customer, " +
                "(SELECT STRING_AGG(s.ServiceName, ', ') FROM BookingItems i " +
                " JOIN Services s ON i.ServiceId = s.ServiceId WHERE i.BookingId = b.BookingId) AS Services, " +
                "CASE WHEN b.IsEmergency = 1 THEN 'EMERGENCY' ELSE 'Normal' END AS Priority, " +
                "(SELECT ISNULL(SUM(i.Price), 0) FROM BookingItems i WHERE i.BookingId = b.BookingId) + b.ExtraCharge AS Total, " +
                "b.CarNo, b.BookingDate, b.Status " +
                "FROM Bookings b JOIN Users u ON b.CustomerId = u.UserId " +
                "WHERE b.CompanyId = @c " +
                "ORDER BY b.IsEmergency DESC, b.BookingId DESC",
                new SqlParameter("@c", companyId));
        }

        // শুধু এই company র service
        void LoadServices()
        {
            dgvServices.DataSource = DB.GetData(
                "SELECT ServiceId, ServiceName, Price FROM Services WHERE CompanyId = @c ORDER BY ServiceName",
                new SqlParameter("@c", companyId));
        }

        // Form খোলার সময়
        private void AdminForm_Load(object sender, EventArgs e)
        {
            // company র নাম আনা (না থাকলে Admin এর নাম)
            DataTable dt = DB.GetData(
                "SELECT Name, CompanyName FROM Users WHERE UserId = @id",
                new SqlParameter("@id", companyId));

            if (dt.Rows.Count > 0)
            {
                object cn = dt.Rows[0]["CompanyName"];
                if (cn == DBNull.Value || Convert.ToString(cn) == "")
                {
                    companyName = Convert.ToString(dt.Rows[0]["Name"]);
                }
                else
                {
                    companyName = Convert.ToString(cn);
                }
            }

            this.Text = companyName + " - Admin Panel";
            LoadBookings();
            LoadServices();
            this.Invalidate();
        }

        // Report and Chart button: সব হিসাব আর chart এর পেজ খোলে
        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm f = new ReportForm(companyId);
            f.ShowDialog();
        }

        // Update Status button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Select a booking first");
                return;
            }

            int bookingId = (int)dgvData.CurrentRow.Cells["BookingId"].Value;

            DB.Run(
                "UPDATE Bookings SET Status=@s WHERE BookingId=@id AND CompanyId=@c",
                new SqlParameter("@s", cmbStatus.Text),
                new SqlParameter("@id", bookingId),
                new SqlParameter("@c", companyId));

            MessageBox.Show("Status updated");
            LoadBookings();
        }

        // Add button: নতুন service যোগ
        private void btnAddService_Click(object sender, EventArgs e)
        {
            decimal price;
            if (txtService.Text == "" || !decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Enter a service name and a valid price");
                return;
            }

            // একই নামের service আগে থেকে আছে কিনা
            DataTable dt = DB.GetData(
                "SELECT ServiceId FROM Services WHERE CompanyId=@c AND ServiceName=@n",
                new SqlParameter("@c", companyId),
                new SqlParameter("@n", txtService.Text));

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("You already have this service. Select it and use Set Price to change the price.");
                return;
            }

            DB.Run(
                "INSERT INTO Services(ServiceName, Price, CompanyId) VALUES(@n, @p, @c)",
                new SqlParameter("@n", txtService.Text),
                new SqlParameter("@p", price),
                new SqlParameter("@c", companyId));

            MessageBox.Show("Service added");
            txtService.Clear();
            txtPrice.Clear();
            LoadServices();
        }

        // Set Price button: বাছা service এর দাম বদল
        private void btnUpdatePrice_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null)
            {
                MessageBox.Show("Select a service from the list first");
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            {
                MessageBox.Show("Enter a valid new price");
                return;
            }

            int serviceId = (int)dgvServices.CurrentRow.Cells["ServiceId"].Value;

            DB.Run(
                "UPDATE Services SET Price=@p WHERE ServiceId=@id AND CompanyId=@c",
                new SqlParameter("@p", price),
                new SqlParameter("@id", serviceId),
                new SqlParameter("@c", companyId));

            MessageBox.Show("Price updated. Old bookings keep their old price.");
            LoadServices();
        }

        // Delete button: বাছা service মোছা
        private void btnDeleteService_Click(object sender, EventArgs e)
        {
            if (dgvServices.CurrentRow == null)
            {
                MessageBox.Show("Select a service from the list first");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this service?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            int serviceId = (int)dgvServices.CurrentRow.Cells["ServiceId"].Value;

            try
            {
                DB.Run(
                    "DELETE FROM Services WHERE ServiceId=@id AND CompanyId=@c",
                    new SqlParameter("@id", serviceId),
                    new SqlParameter("@c", companyId));

                MessageBox.Show("Service deleted");
            }
            catch (SqlException ex)
            {
                // 547 মানে এই service কোনো booking এ ব্যবহার হয়েছে
                if (ex.Number == 547)
                {
                    MessageBox.Show("This service is used in bookings, so it cannot be deleted. Change its price instead.");
                }
                else
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            LoadServices();
        }

        // Logout button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Design থেকে ভুলে জুড়ে যাওয়া label এর click (কিছু করে না)
        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}