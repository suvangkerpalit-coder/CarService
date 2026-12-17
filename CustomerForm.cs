using System.Collections.Generic;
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
        int bookingCompanyId = 0;            // যে company তে booking হচ্ছে
        string bookingCompanyName = "";

        // টিক দেওয়া service গুলো। তালিকা বদলালেও এগুলো মনে থাকে
        List<ServiceItem> chosen = new List<ServiceItem>();
        bool loadingList = false;            // তালিকা ভরার সময় true

        Rectangle card;          // মাঝের কাচের কার্ড
        Label lblCapServices;    // ঘরের উপরের নাম গুলো
        Label lblCapCompany;
        Label lblCapService;
        Label lblCapCar;
        Label lblWith;           // "Booking with: ..." লেখা
        Label lblLegend;         // Lowest / Highest এর ব্যাখ্যা
        Label lblBookings;
        Label lnkClear = new Label();                    // "Clear selection" লেখা
        ComboBox cmbCompany = new ComboBox();            // company বাছাই (code দিয়ে বানানো)
        ComboBox cmbServiceFilter = new ComboBox();      // service বাছাই (code দিয়ে বানানো)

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
            lnkClear.Click -= lnkClear_Click;
            lnkClear.Click += lnkClear_Click;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Customer Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 720);
            this.ClientSize = new Size(1100, 740);
            this.DoubleBuffered = true;

            // পুরনো Label আর ComboBox লুকাও (lblTotal ছাড়া)
            foreach (Control c in this.Controls)
            {
                if ((c is Label && c != lblTotal) || c is ComboBox)
                {
                    c.Visible = false;
                }
            }

            lblCapServices = Theme.MakeLabel("Services (cheapest company first)", 12, true, 0, 0);
            lblCapCompany = Theme.MakeLabel("Company", 12, true, 0, 0);
            lblCapService = Theme.MakeLabel("Service", 12, true, 0, 0);
            lblCapCar = Theme.MakeLabel("Car Number", 12, true, 0, 0);
            lblWith = Theme.MakeLabel("Booking with: (tick a service)", 11, true, 0, 0);
            lblLegend = Theme.MakeLabel("[Lowest] = cheapest company,  [Highest] = most expensive", 9, false, 0, 0);
            lblBookings = Theme.MakeLabel("My Bookings", 14, true, 0, 0);

            // "Clear selection" লেখা, click করা যায়
            lnkClear.Text = "Clear selection";
            lnkClear.Font = new Font("Segoe UI", 9, FontStyle.Bold | FontStyle.Underline);
            lnkClear.ForeColor = Color.White;
            lnkClear.BackColor = Color.Transparent;
            lnkClear.Cursor = Cursors.Hand;
            lnkClear.AutoSize = true;

            this.Controls.Add(lblCapServices);
            this.Controls.Add(lblCapCompany);
            this.Controls.Add(lblCapService);
            this.Controls.Add(lblCapCar);
            this.Controls.Add(lblWith);
            this.Controls.Add(lblLegend);
            this.Controls.Add(lblBookings);
            this.Controls.Add(lnkClear);

            // company আর service বাছাইয়ের দুটো তালিকা
            StyleCombo(cmbCompany);
            StyleCombo(cmbServiceFilter);
            this.Controls.Add(cmbCompany);
            this.Controls.Add(cmbServiceFilter);

            // service এর তালিকা
            clbServices.BorderStyle = BorderStyle.None;
            clbServices.BackColor = Theme.Dark;
            clbServices.ForeColor = Color.White;
            clbServices.Font = new Font("Segoe UI", 10.5f);
            clbServices.CheckOnClick = true;
            clbServices.HorizontalScrollbar = true;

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

        // ComboBox এর একই সাজ
        void StyleCombo(ComboBox c)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.FlatStyle = FlatStyle.Flat;
            c.BackColor = Theme.Dark;
            c.ForeColor = Color.White;
            c.Font = new Font("Segoe UI", 11);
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

            int gap = 40;
            int leftW = (int)((inner - gap) * 0.56);   // বাঁ পাশ: service তালিকা
            int rx = left + leftW + gap;               // ডান পাশ: বাছাই, গাড়ি, বাটন
            int rightW = inner - gap - leftW;

            // ----- বাঁ পাশ -----
            lblCapServices.Location = new Point(left, card.Top + 80);
            int listH = Math.Max(268, card.Height / 3);
            clbServices.SetBounds(left, card.Top + 112, leftW, listH);
            int listBottom = card.Top + 112 + listH;
            lblLegend.Location = new Point(left, listBottom + 6);

            // ----- ডান পাশ -----
            // Company আর Service পাশাপাশি
            int halfW = (rightW - 20) / 2;
            lblCapCompany.Location = new Point(rx, card.Top + 80);
            cmbCompany.SetBounds(rx, card.Top + 108, halfW, 30);
            lblCapService.Location = new Point(rx + halfW + 20, card.Top + 80);
            cmbServiceFilter.SetBounds(rx + halfW + 20, card.Top + 108, halfW, 30);

            lblCapCar.Location = new Point(rx, card.Top + 154);
            Theme.StyleBox(txtCarNo, rx, card.Top + 182, rightW, h);

            chkEmergency.Location = new Point(rx, card.Top + 230);
            lblWith.Location = new Point(rx, card.Top + 266);
            lblTotal.Location = new Point(rx, card.Top + 296);
            lnkClear.Location = new Point(rx + rightW - lnkClear.PreferredWidth, card.Top + 306);

            int bw = (rightW - 20) / 2;
            int by = card.Top + 344;
            Theme.StyleWhiteButton(btnBook, "Book Service", rx, by, bw, 42);
            Theme.StyleOutlineButton(btnLogout, "Logout", rx + bw + 20, by, bw, 42, h);

            // ----- নিচে: আমার booking এর table -----
            int blockBottom = Math.Max(listBottom + 28, by + 42);
            lblBookings.Location = new Point(left, blockBottom + 14);
            int gridTop = blockBottom + 48;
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

        // মোট টাকা আর কোন company তে booking হচ্ছে তা দেখানো
        void ShowTotal()
        {
            decimal total = servicesTotal;
            if (chkEmergency.Checked && servicesTotal > 0)
            {
                total = total + EmergencyCharge;
            }
            lblTotal.Text = "Total: " + total + " Tk";

            if (chosen.Count == 0)
            {
                lblWith.Text = "Booking with: (tick a service)";
            }
            else
            {
                lblWith.Text = "Booking with: " + bookingCompanyName + " (" + chosen.Count + " selected)";
            }
        }

        // টিক দেওয়া service গুলো থেকে যোগফল আর company বের করা
        void RefreshChosenInfo()
        {
            decimal sum = 0;
            foreach (ServiceItem s in chosen)
            {
                sum = sum + s.Price;
            }

            servicesTotal = sum;

            if (chosen.Count > 0)
            {
                bookingCompanyId = chosen[0].CompanyId;
                bookingCompanyName = chosen[0].CompanyName;
            }
            else
            {
                bookingCompanyId = 0;
                bookingCompanyName = "";
            }

            ShowTotal();
        }

        // এই service আগে টিক দেওয়া হয়েছে কিনা
        bool IsChosen(int serviceId)
        {
            foreach (ServiceItem s in chosen)
            {
                if (s.Id == serviceId)
                {
                    return true;
                }
            }
            return false;
        }

        // সব টিক মুছে ফেলা
        void ClearChoice()
        {
            chosen.Clear();

            loadingList = true;
            for (int i = 0; i < clbServices.Items.Count; i++)
            {
                clbServices.SetItemChecked(i, false);
            }
            loadingList = false;

            RefreshChosenInfo();
        }

        private void lnkClear_Click(object sender, EventArgs e)
        {
            ClearChoice();
        }

        // এই customer এর booking গুলো (company আর service এক লাইনে)
        void LoadBookings()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT b.BookingId, ISNULL(u.CompanyName, u.Name) AS Company, " +
                "(SELECT STRING_AGG(s.ServiceName, ', ') FROM BookingItems i " +
                " JOIN Services s ON i.ServiceId = s.ServiceId WHERE i.BookingId = b.BookingId) AS Services, " +
                "CASE WHEN b.IsEmergency = 1 THEN 'Yes' ELSE 'No' END AS Emergency, " +
                "b.ExtraCharge, " +
                "(SELECT ISNULL(SUM(i.Price), 0) FROM BookingItems i WHERE i.BookingId = b.BookingId) + b.ExtraCharge AS Total, " +
                "b.CarNo, b.BookingDate, b.Status " +
                "FROM Bookings b LEFT JOIN Users u ON b.CompanyId = u.UserId " +
                "WHERE b.CustomerId=@c ORDER BY b.BookingId DESC",
                new SqlParameter("@c", userId));
        }

        // বাছা company র id (All Companies হলে 0)
        int SelectedCompanyId()
        {
            if (cmbCompany.SelectedItem != null)
            {
                return ((CompanyItem)cmbCompany.SelectedItem).Id;
            }
            return 0;
        }

        // Service ঘরের তালিকা ভরা (বাছা company যা দেয় শুধু সেগুলো)
        void LoadServiceNames()
        {
            DataTable dt = DB.GetData(
                "SELECT DISTINCT s.ServiceName FROM Services s JOIN Users u ON s.CompanyId = u.UserId " +
                "WHERE u.Role = 'Admin' AND u.Status = 'Approved' AND (@f = 0 OR s.CompanyId = @f) " +
                "ORDER BY s.ServiceName",
                new SqlParameter("@f", SelectedCompanyId()));

            // আগে যেটা বাছা ছিল সেটা মনে রাখি
            string keep = Convert.ToString(cmbServiceFilter.SelectedItem);

            cmbServiceFilter.SelectedIndexChanged -= cmbServiceFilter_SelectedIndexChanged;
            cmbServiceFilter.Items.Clear();
            cmbServiceFilter.Items.Add("All Services");
            foreach (DataRow r in dt.Rows)
            {
                cmbServiceFilter.Items.Add(Convert.ToString(r["ServiceName"]));
            }

            int idx = cmbServiceFilter.Items.IndexOf(keep);
            cmbServiceFilter.SelectedIndex = (idx >= 0) ? idx : 0;
            cmbServiceFilter.SelectedIndexChanged += cmbServiceFilter_SelectedIndexChanged;
        }

        // সব company র service: service এর নাম ধরে, প্রতিটার ভেতরে সস্তা আগে
        void LoadServices()
        {
            int filterId = SelectedCompanyId();

            // Service ঘরে কিছু বাছা থাকলে শুধু সেটা
            string serviceName = "";
            if (cmbServiceFilter.SelectedIndex > 0)
            {
                serviceName = Convert.ToString(cmbServiceFilter.SelectedItem);
            }

            // ভেতরের query তে সব company ধরে Lowest/Highest হিসাব, বাইরে বাছাই
            DataTable dt = DB.GetData(
                "SELECT * FROM (" +
                "  SELECT s.ServiceId, s.ServiceName, s.Price, s.CompanyId, " +
                "         ISNULL(u.CompanyName, u.Name) AS Company, " +
                "         COUNT(*) OVER (PARTITION BY s.ServiceName) AS Offers, " +
                "         MIN(s.Price) OVER (PARTITION BY s.ServiceName) AS MinPrice, " +
                "         MAX(s.Price) OVER (PARTITION BY s.ServiceName) AS MaxPrice " +
                "  FROM Services s JOIN Users u ON s.CompanyId = u.UserId " +
                "  WHERE u.Role = 'Admin' AND u.Status = 'Approved'" +
                ") x " +
                "WHERE (@f = 0 OR x.CompanyId = @f) AND (@sn = '' OR x.ServiceName = @sn) " +
                "ORDER BY x.ServiceName, x.Price",
                new SqlParameter("@f", filterId),
                new SqlParameter("@sn", serviceName));

            loadingList = true;
            clbServices.Items.Clear();

            foreach (DataRow r in dt.Rows)
            {
                ServiceItem s = new ServiceItem();
                s.Id = (int)r["ServiceId"];
                s.CompanyId = (int)r["CompanyId"];
                s.CompanyName = Convert.ToString(r["Company"]);
                s.Price = (decimal)r["Price"];

                // একাধিক company দিলে আর দাম আলাদা হলে Lowest / Highest লেখা
                string tag = "";
                int offers = (int)r["Offers"];
                decimal minPrice = (decimal)r["MinPrice"];
                decimal maxPrice = (decimal)r["MaxPrice"];
                if (offers > 1 && minPrice != maxPrice)
                {
                    if (s.Price == minPrice)
                    {
                        tag = "   [Lowest]";
                    }
                    else if (s.Price == maxPrice)
                    {
                        tag = "   [Highest]";
                    }
                }

                s.Text = r["ServiceName"] + " - " + s.CompanyName + " - " + s.Price.ToString("0.##") + " Tk" + tag;

                int index = clbServices.Items.Add(s);

                // আগে টিক দেওয়া থাকলে আবার টিক বসাও
                if (IsChosen(s.Id))
                {
                    clbServices.SetItemChecked(index, true);
                }
            }

            loadingList = false;
            RefreshChosenInfo();
        }

        // Form খোলার সময়
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            // company বাছাইয়ের তালিকা ভরা
            DataTable dt = DB.GetData(
                "SELECT UserId, ISNULL(CompanyName, Name) AS Company FROM Users " +
                "WHERE Role = 'Admin' AND Status = 'Approved' ORDER BY Company");

            cmbCompany.SelectedIndexChanged -= cmbCompany_SelectedIndexChanged;
            cmbCompany.Items.Clear();

            CompanyItem all = new CompanyItem();
            all.Id = 0;
            all.Name = "All Companies";
            cmbCompany.Items.Add(all);

            foreach (DataRow r in dt.Rows)
            {
                CompanyItem c = new CompanyItem();
                c.Id = (int)r["UserId"];
                c.Name = Convert.ToString(r["Company"]);
                cmbCompany.Items.Add(c);
            }

            cmbCompany.SelectedIndex = 0;
            cmbCompany.SelectedIndexChanged += cmbCompany_SelectedIndexChanged;

            LoadServiceNames();
            LoadServices();
            LoadBookings();
        }

        // company বদলালে Service ঘর আর তালিকা দুটোই নতুন
        private void cmbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadServiceNames();
            LoadServices();
        }

        // service বদলালে শুধু তালিকা নতুন
        private void cmbServiceFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadServices();
        }

        // কোনো service এ টিক দিলে বা তুললে
        private void clbServices_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // তালিকা ভরার সময় কিছু করার দরকার নেই
            if (loadingList)
            {
                return;
            }

            ServiceItem clicked = (ServiceItem)clbServices.Items[e.Index];

            if (e.NewValue == CheckState.Checked)
            {
                // এক booking এ একটাই company
                if (chosen.Count > 0 && chosen[0].CompanyId != clicked.CompanyId)
                {
                    MessageBox.Show("One booking can be with one company only. You have already chosen services of " +
                        chosen[0].CompanyName + ". Press Clear selection to start again.");
                    e.NewValue = e.CurrentValue;   // টিক বাতিল
                    return;
                }

                if (!IsChosen(clicked.Id))
                {
                    chosen.Add(clicked);
                }
            }
            else
            {
                // টিক তুললে বাছাই থেকেও সরাও
                for (int i = chosen.Count - 1; i >= 0; i--)
                {
                    if (chosen[i].Id == clicked.Id)
                    {
                        chosen.RemoveAt(i);
                    }
                }
            }

            RefreshChosenInfo();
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

            if (chosen.Count == 0)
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

            // টিক রিসেট হওয়ার আগে এগুলো রেখে দিই
            int companyId = chosen[0].CompanyId;
            string doneWith = chosen[0].CompanyName;
            string totalText = lblTotal.Text;

            try
            {
                // 1. আগে booking টা বানাও (company সহ), নতুন BookingId ফেরত নাও
                DataTable dt = DB.GetData(
                    "INSERT INTO Bookings(CustomerId, CompanyId, CarNo, IsEmergency, ExtraCharge) " +
                    "VALUES(@c, @co, @car, @e, @x); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new SqlParameter("@c", userId),
                    new SqlParameter("@co", companyId),
                    new SqlParameter("@car", txtCarNo.Text),
                    new SqlParameter("@e", emergency),
                    new SqlParameter("@x", extra));

                int bookingId = (int)dt.Rows[0][0];

                // 2. বাছা প্রতিটা service আলাদা row হিসেবে রাখো
                foreach (ServiceItem s in chosen)
                {
                    DB.Run(
                        "INSERT INTO BookingItems(BookingId, ServiceId, Price) VALUES(@b, @s, @p)",
                        new SqlParameter("@b", bookingId),
                        new SqlParameter("@s", s.Id),
                        new SqlParameter("@p", s.Price));
                }

                MessageBox.Show("Booking done with " + doneWith + ". " + totalText);

                // 3. ফর্ম পরিষ্কার করো
                txtCarNo.Clear();
                chkEmergency.Checked = false;
                ClearChoice();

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
        public int CompanyId;
        public string CompanyName = "";
        public decimal Price;
        public string Text = "";

        public override string ToString()
        {
            return Text;
        }
    }

    // company বাছাইয়ের তালিকার প্রতিটা সারি
    class CompanyItem
    {
        public int Id;
        public string Name = "";

        public override string ToString()
        {
            return Name;
        }
    }
}