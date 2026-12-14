using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace CarService
{
    public partial class AdminForm : Form
    {
        Rectangle card;          // মাঝের কাচের কার্ড
        Label lblCapStatus;      // ঘরের উপরের নাম গুলো
        Label lblCapService;
        Label lblCapPrice;
        Label lblBookings;       // "All Bookings" লেখা

        public AdminForm()
        {
            InitializeComponent();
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
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
            dgvData.CellFormatting -= dgvData_CellFormatting;
            dgvData.CellFormatting += dgvData_CellFormatting;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Admin Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(900, 560);
            this.ClientSize = new Size(1000, 640);
            this.DoubleBuffered = true;

            // পুরনো Label গুলো লুকাও
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                {
                    c.Visible = false;
                }
            }

            // ঘরের উপরের মোটা সাদা নাম
            lblCapStatus = Theme.MakeLabel("Booking Status", 12, true, 0, 0);
            lblCapService = Theme.MakeLabel("New Service Name", 12, true, 0, 0);
            lblCapPrice = Theme.MakeLabel("Price (Tk)", 12, true, 0, 0);
            lblBookings = Theme.MakeLabel("All Bookings (Emergency in red)", 14, true, 0, 0);
            this.Controls.Add(lblCapStatus);
            this.Controls.Add(lblCapService);
            this.Controls.Add(lblCapPrice);
            this.Controls.Add(lblBookings);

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

            // তিনটা কলাম সমান মাপে
            int gap = 40;
            int boxW = (inner - 2 * gap) / 3;
            int x1 = left;
            int x2 = left + boxW + gap;
            int x3 = left + 2 * (boxW + gap);

            // উপরে নাম, তার নিচে ঘর
            int capY = card.Top + 85;
            lblCapStatus.Location = new Point(x1, capY);
            lblCapService.Location = new Point(x2, capY);
            lblCapPrice.Location = new Point(x3, capY);

            int y = card.Top + 115;
            cmbStatus.SetBounds(x1, y - 2, boxW, 30);
            Theme.StyleBox(txtService, x2, y, boxW, h);
            Theme.StyleBox(txtPrice, x3, y, boxW, h);

            // প্রতিটা কলামের নিচে একটা করে বাটন
            int by = card.Top + 172;
            Theme.StyleWhiteButton(btnUpdate, "Update Status", x1, by, 200, 42);
            Theme.StyleWhiteButton(btnAddService, "Add Service", x2, by, 200, 42);
            Theme.StyleOutlineButton(btnLogout, "Logout", x3, by, 200, 42, h);

            // নিচে পুরো জায়গা জুড়ে table
            lblBookings.Location = new Point(left, card.Top + 232);
            dgvData.SetBounds(left, card.Top + 268, inner, card.Height - 298);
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

            // উপরের নাম: বড়, মোটা, নিচে গাঢ় ছায়া
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (Font f = new Font("Segoe UI", 24, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(150, 25, 10, 70)))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                RectangleF r = new RectangleF(card.Left, card.Top + 12, card.Width, 56);
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString("Admin Dashboard", f, shadow, rs, sf);
                g.DrawString("Admin Dashboard", f, Brushes.White, r, sf);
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

        // সব customer এর booking (একটা booking এর সব service এক লাইনে)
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
                "ORDER BY b.IsEmergency DESC, b.BookingId DESC");
        }

        // Form খোলার সময়
        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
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
                "UPDATE Bookings SET Status=@s WHERE BookingId=@id",
                new SqlParameter("@s", cmbStatus.Text),
                new SqlParameter("@id", bookingId));

            MessageBox.Show("Status updated");
            LoadBookings();
        }

        // Add Service button
        private void btnAddService_Click(object sender, EventArgs e)
        {
            decimal price;
            if (txtService.Text == "" || !decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Enter service name and a valid price");
                return;
            }

            DB.Run(
                "INSERT INTO Services(ServiceName, Price) VALUES(@n, @p)",
                new SqlParameter("@n", txtService.Text),
                new SqlParameter("@p", price));

            MessageBox.Show("Service added");
            txtService.Clear();
            txtPrice.Clear();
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