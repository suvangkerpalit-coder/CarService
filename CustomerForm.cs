using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace CarService
{
    public partial class CustomerForm : Form
    {
        int userId;                          // কোন customer login করেছে
        const decimal EmergencyCharge = 500; // Emergency হলে বাড়তি টাকা
        decimal servicesTotal = 0;           // টিক দেওয়া service গুলোর যোগফল

        Rectangle card;          // মাঝের কাচের কার্ড
        Label lblCapServices;    // ঘরের উপরের নাম গুলো
        Label lblCapCar;
        Label lblBookings;

        public CustomerForm(int id)
        {
            InitializeComponent();
            userId = id;
            SetupOnce();
            DoLayout();

            // event গুলো জুড়ে দেওয়া
            this.Paint -= CustomerForm_Paint;
            this.Paint += CustomerForm_Paint;
            this.Resize -= CustomerForm_Resize;
            this.Resize += CustomerForm_Resize;
            this.Load -= CustomerForm_Load;
            this.Load += CustomerForm_Load;
            btnBook.Click -= btnBook_Click;
            btnBook.Click += btnBook_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
            chkEmergency.CheckedChanged -= chkEmergency_CheckedChanged;
            chkEmergency.CheckedChanged += chkEmergency_CheckedChanged;
            clbServices.ItemCheck -= clbServices_ItemCheck;
            clbServices.ItemCheck += clbServices_ItemCheck;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Customer Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;   // টেনে বড়-ছোট করা যাবে
            this.MaximizeBox = true;                           // Maximize বাটন চালু
            this.MinimumSize = new Size(900, 640);
            this.ClientSize = new Size(1000, 640);
            this.DoubleBuffered = true;

            // পুরনো Label গুলো লুকাও (lblTotal ছাড়া)
            foreach (Control c in this.Controls)
            {
                if (c is Label && c != lblTotal)
                {
                    c.Visible = false;
                }
            }

            lblCapServices = Theme.MakeLabel("Select Services (tick one or many)", 12, true, 0, 0);
            lblCapCar = Theme.MakeLabel("Car Number", 12, true, 0, 0);
            lblBookings = Theme.MakeLabel("My Bookings", 14, true, 0, 0);
            this.Controls.Add(lblCapServices);
            this.Controls.Add(lblCapCar);
            this.Controls.Add(lblBookings);

            // service এর তালিকা
            clbServices.BorderStyle = BorderStyle.None;
            clbServices.BackColor = Theme.Dark;
            clbServices.ForeColor = Color.White;
            clbServices.Font = new Font("Segoe UI", 10.5f);
            clbServices.CheckOnClick = true;

            txtCarNo.PlaceholderText = "e.g. DHAKA-1234";

            chkEmergency.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            chkEmergency.ForeColor = Color.White;
            chkEmergency.BackColor = Color.Transparent;
            chkEmergency.AutoSize = true;
            chkEmergency.Text = "Emergency (+" + EmergencyCharge + " Tk)";

            lblTotal.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.AutoSize = true;
            lblTotal.Text = "Total: 0 Tk";

            Theme.StyleGrid(dgvData);
        }

        // window এর মাপ অনুযায়ী সবকিছু বসানো (বড়-ছোট করলে আবার চলে)
        void DoLayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            // ছোট (minimize) অবস্থায় কিছু করার দরকার নেই
            if (w < 200 || h < 200)
            {
                return;
            }

            card = new Rectangle(20, 15, w - 40, h - 30);
            int left = card.Left + 40;
            int inner = card.Width - 80;

            // দুই কলাম: বাঁয়ে service তালিকা, ডানে গাড়ি আর বাটন
            int gap = 50;
            int leftW = (inner - gap) / 2;
            int rightX = left + leftW + gap;
            int rightW = inner - leftW - gap;

            // বাঁ কলাম
            lblCapServices.Location = new Point(left, card.Top + 80);
            int listH = Math.Max(160, card.Height / 4);
            clbServices.SetBounds(left, card.Top + 112, leftW, listH);

            // ডান কলাম
            lblCapCar.Location = new Point(rightX, card.Top + 80);
            Theme.StyleBox(txtCarNo, rightX, card.Top + 112, rightW, h);
            chkEmergency.Location = new Point(rightX, card.Top + 162);
            lblTotal.Location = new Point(rightX, card.Top + 200);

            int bw = (rightW - 20) / 2;
            int by = card.Top + 248;
            Theme.StyleWhiteButton(btnBook, "Book Service", rightX, by, bw, 42);
            Theme.StyleOutlineButton(btnLogout, "Logout", rightX + bw + 20, by, bw, 42, h);

            // নিচে পুরো জায়গা জুড়ে booking এর table
            int blockBottom = Math.Max(card.Top + 112 + listH, by + 42);
            lblBookings.Location = new Point(left, blockBottom + 15);
            int gridTop = blockBottom + 50;
            dgvData.SetBounds(left, gridTop, inner, card.Bottom - 30 - gridTop);
        }

        private void CustomerForm_Resize(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
        }

        // পেছনের gradient, কার্ড, দাগ আর উপরের নাম আঁকা
        private void CustomerForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Theme.DrawBackground(g, ClientRectangle, card);
            Theme.Underline(g, txtCarNo);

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

                g.DrawString("Customer Dashboard", f, shadow, rs, sf);
                g.DrawString("Customer Dashboard", f, Brushes.White, r, sf);
            }
        }

        // মোট টাকা দেখানো
        void ShowTotal()
        {
            decimal total = servicesTotal;
            if (chkEmergency.Checked && servicesTotal > 0)
            {
                total = total + EmergencyCharge;
            }
            lblTotal.Text = "Total: " + total + " Tk";
        }

        // এই customer এর booking গুলো (service গুলো এক লাইনে)
        void LoadBookings()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT b.BookingId, " +
                "(SELECT STRING_AGG(s.ServiceName, ', ') FROM BookingItems i " +
                " JOIN Services s ON i.ServiceId = s.ServiceId WHERE i.BookingId = b.BookingId) AS Services, " +
                "CASE WHEN b.IsEmergency = 1 THEN 'Yes' ELSE 'No' END AS Emergency, " +
                "b.ExtraCharge, " +
                "(SELECT ISNULL(SUM(i.Price), 0) FROM BookingItems i WHERE i.BookingId = b.BookingId) + b.ExtraCharge AS Total, " +
                "b.CarNo, b.BookingDate, b.Status " +
                "FROM Bookings b WHERE b.CustomerId=@c ORDER BY b.BookingId DESC",
                new SqlParameter("@c", userId));
        }

        // Form খোলার সময়: service গুলো list এ ভরা
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            DataTable dt = DB.GetData("SELECT ServiceId, ServiceName, Price FROM Services");

            clbServices.Items.Clear();
            foreach (DataRow r in dt.Rows)
            {
                ServiceItem s = new ServiceItem();
                s.Id = (int)r["ServiceId"];
                s.Price = (decimal)r["Price"];
                s.Text = r["ServiceName"] + " - " + r["Price"] + " Tk";
                clbServices.Items.Add(s);
            }

            LoadBookings();
        }

        // কোনো service এ টিক দিলে বা তুললে মোট টাকা নতুন করে হিসাব
        private void clbServices_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            decimal sum = 0;

            for (int i = 0; i < clbServices.Items.Count; i++)
            {
                bool isChecked = clbServices.GetItemChecked(i);

                // যেটায় এইমাত্র click হলো, তার নতুন অবস্থা ধরতে হবে
                if (i == e.Index)
                {
                    isChecked = (e.NewValue == CheckState.Checked);
                }

                if (isChecked)
                {
                    ServiceItem s = (ServiceItem)clbServices.Items[i];
                    sum = sum + s.Price;
                }
            }

            servicesTotal = sum;
            ShowTotal();
        }

        private void chkEmergency_CheckedChanged(object sender, EventArgs e)
        {
            ShowTotal();
        }

        // Book Service button
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (txtCarNo.Text == "")
            {
                MessageBox.Show("Enter car number");
                return;
            }

            if (clbServices.CheckedItems.Count == 0)
            {
                MessageBox.Show("Select at least one service");
                return;
            }

            bool emergency = chkEmergency.Checked;
            decimal extra = 0;
            if (emergency)
            {
                extra = EmergencyCharge;
            }

            try
            {
                // 1. আগে booking টা বানাও, নতুন BookingId ফেরত নাও
                DataTable dt = DB.GetData(
                    "INSERT INTO Bookings(CustomerId, CarNo, IsEmergency, ExtraCharge) VALUES(@c, @car, @e, @x); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new SqlParameter("@c", userId),
                    new SqlParameter("@car", txtCarNo.Text),
                    new SqlParameter("@e", emergency),
                    new SqlParameter("@x", extra));

                int bookingId = (int)dt.Rows[0][0];

                // 2. টিক দেওয়া প্রতিটা service আলাদা row হিসেবে রাখো
                foreach (object item in clbServices.CheckedItems)
                {
                    ServiceItem s = (ServiceItem)item;

                    DB.Run(
                        "INSERT INTO BookingItems(BookingId, ServiceId, Price) VALUES(@b, @s, @p)",
                        new SqlParameter("@b", bookingId),
                        new SqlParameter("@s", s.Id),
                        new SqlParameter("@p", s.Price));
                }

                MessageBox.Show("Booking done. " + lblTotal.Text);

                // 3. ফর্ম পরিষ্কার করো
                txtCarNo.Clear();
                chkEmergency.Checked = false;
                for (int i = 0; i < clbServices.Items.Count; i++)
                {
                    clbServices.SetItemChecked(i, false);
                }

                LoadBookings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Logout button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Design থেকে ভুলে জুড়ে যাওয়া event (কিছু করে না)
        private void CustomerForm_Load_1(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }

    // list এর প্রতিটা service এর তথ্য রাখার ছোট class
    class ServiceItem
    {
        public int Id;
        public decimal Price;
        public string Text = "";

        public override string ToString()
        {
            return Text;
        }
    }
}