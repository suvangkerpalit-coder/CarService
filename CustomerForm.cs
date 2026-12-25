using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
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

        // সব approved company র সব service আর দাম (তালিকা আর chart দুটোই এখান থেকে)
        DataTable allOffers = new DataTable();

        bool showChart = true;               // true হলে chart দেখায়, false হলে booking table
        int tabLeft = 0;                     // ট্যাব বাটনের জায়গা
        int tabTop = 0;

        // chart এ click করার জায়গা গুলো
        List<Rectangle> hitRects = new List<Rectangle>();
        List<string> hitNames = new List<string>();
        List<int> hitCompanyIds = new List<int>();
        int hitMode = 0;                     // 1 = এক service এর company তুলনা, 2 = সব service

        Rectangle card = new Rectangle(20, 15, 1060, 750);   // মাঝের কাচের কার্ড (default size)

        // Visual Studio Designer-এ ফর্ম খোলার জন্য parameterless constructor
        public CustomerForm() : this(0)
        {
        }

        public CustomerForm(int id)
        {
            InitializeComponent();
            userId = id;
            SetupOnce();
            DoLayout();

            // Design-এর কম্পোনেন্টগুলোর event Designer.cs-এ জুড়ে আছে।
            // এখানে শুধু code দিয়ে বানানো control গুলোর event জুড়ে দেওয়া হলো।
            lnkClear.Click -= lnkClear_Click;
            lnkClear.Click += lnkClear_Click;
            btnTabChart.Click -= btnTabChart_Click;
            btnTabChart.Click += btnTabChart_Click;
            btnTabBookings.Click -= btnTabBookings_Click;
            btnTabBookings.Click += btnTabBookings_Click;
            pnlChart.Paint -= pnlChart_Paint;
            pnlChart.Paint += pnlChart_Paint;
            pnlChart.MouseClick -= pnlChart_MouseClick;
            pnlChart.MouseClick += pnlChart_MouseClick;
            pnlChart.MouseMove -= pnlChart_MouseMove;
            pnlChart.MouseMove += pnlChart_MouseMove;

            lblWith.Click -= lblWith_Click;
            lblWith.Click += lblWith_Click;
            lblCapServices.Click -= lblCapServices_Click;
            lblCapServices.Click += lblCapServices_Click;
            lblCapCompany.Click -= lblCapCompany_Click;
            lblCapCompany.Click += lblCapCompany_Click;
            lblCapService.Click -= lblCapService_Click;
            lblCapService.Click += lblCapService_Click;
            lblCapCar.Click -= lblCapCar_Click;
            lblCapCar.Click += lblCapCar_Click;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Customer Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 760);
            this.ClientSize = new Size(1100, 780);
            this.DoubleBuffered = true;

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
            backdrop.CardBounds = card;
            backdrop.TitleBounds = new Rectangle(card.Left, card.Top + 12, card.Width, 56);
            backdrop.Invalidate();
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

            // ----- নিচে: ট্যাব, তার নিচে chart বা booking table -----
            int blockBottom = Math.Max(listBottom + 12, by + 42);
            tabLeft = left;
            tabTop = blockBottom + 12;

            int areaTop = tabTop + 36 + 10;
            int areaH = card.Bottom - 30 - areaTop;
            dgvData.SetBounds(left, areaTop, inner, areaH);
            pnlChart.SetBounds(left, areaTop, inner, areaH);

            ApplyTabs();
        }

        // ট্যাব দুটোর সাজ আর কোনটা দেখাবে তা ঠিক করা
        void ApplyTabs()
        {
            int h = ClientSize.Height;

            btnTabChart.Region = null;
            btnTabBookings.Region = null;

            if (showChart)
            {
                Theme.StyleWhiteButton(btnTabChart, "Price Comparison", tabLeft, tabTop, 200, 36);
                Theme.StyleOutlineButton(btnTabBookings, "My Bookings", tabLeft + 210, tabTop, 170, 36, h);
            }
            else
            {
                Theme.StyleOutlineButton(btnTabChart, "Price Comparison", tabLeft, tabTop, 200, 36, h);
                Theme.StyleWhiteButton(btnTabBookings, "My Bookings", tabLeft + 210, tabTop, 170, 36);
            }

            pnlChart.Visible = showChart;
            dgvData.Visible = !showChart;
        }

        private void btnTabChart_Click(object sender, EventArgs e)
        {
            showChart = true;
            ApplyTabs();
            pnlChart.Invalidate();
        }

        private void btnTabBookings_Click(object sender, EventArgs e)
        {
            showChart = false;
            ApplyTabs();
        }

        private void txtCarNo_Click(object? sender, EventArgs e) => txtCarNo.SelectAll();
        private void lblTotal_Click(object? sender, EventArgs e) => txtCarNo.Focus();
        private void lblWith_Click(object? sender, EventArgs e) => clbServices.Focus();

        private void dgvData_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvData.Columns.Contains("CarNo"))
            {
                return;
            }

            txtCarNo.Text = Convert.ToString(dgvData.Rows[e.RowIndex].Cells["CarNo"].Value);
        }

        private void lblCapServices_Click(object? sender, EventArgs e) => clbServices.Focus();
        private void lblCapCompany_Click(object? sender, EventArgs e) => cmbCompany.Focus();
        private void lblCapService_Click(object? sender, EventArgs e) => cmbServiceFilter.Focus();
        private void lblCapCar_Click(object? sender, EventArgs e) => txtCarNo.Focus();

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

        // ---------- দাম তুলনার chart ----------

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            hitRects.Clear();
            hitNames.Clear();
            hitCompanyIds.Clear();

            string svc = "";
            if (cmbServiceFilter.SelectedIndex > 0)
            {
                svc = Convert.ToString(cmbServiceFilter.SelectedItem);
            }

            if (svc == "")
            {
                hitMode = 2;
                DrawOverview(g, pnlChart.ClientSize);
            }
            else
            {
                hitMode = 1;
                DrawCompare(g, pnlChart.ClientSize, svc);
            }
        }

        // এক service: প্রতিটা company র দাম পাশাপাশি, সস্তা উপরে
        void DrawCompare(Graphics g, Size size, string svc)
        {
            DataRow[] rows = allOffers.Select("ServiceName = '" + svc.Replace("'", "''") + "'", "Price ASC");
            int n = rows.Length;
            int w = size.Width;
            int h = size.Height;

            Color green = Color.FromArgb(70, 200, 130);
            Color red = Color.FromArgb(240, 100, 100);
            Color neutral = Color.FromArgb(190, 175, 240);

            using (Font fHead = new Font("Segoe UI", 12, FontStyle.Bold))
            using (Font fName = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fPrice = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fSmall = new Font("Segoe UI", 9))
            using (StringFormat nameFormat = new StringFormat())
            using (StringFormat rightFormat = new StringFormat())
            using (StringFormat center = new StringFormat())
            using (SolidBrush saveBrush = new SolidBrush(Color.FromArgb(150, 240, 190)))
            using (SolidBrush moreBrush = new SolidBrush(Color.FromArgb(255, 190, 190)))
            {
                nameFormat.LineAlignment = StringAlignment.Center;
                nameFormat.Trimming = StringTrimming.EllipsisCharacter;
                nameFormat.FormatFlags = StringFormatFlags.NoWrap;
                rightFormat.Alignment = StringAlignment.Far;
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;

                g.DrawString("Price comparison: " + svc, fHead, Brushes.White, 16, 10);

                if (n == 0)
                {
                    g.DrawString("No company offers this service yet.", fSmall, Brushes.White, 16, 48);
                    return;
                }

                decimal min = Convert.ToDecimal(rows[0]["Price"]);
                decimal max = Convert.ToDecimal(rows[n - 1]["Price"]);
                bool different = (n > 1 && max > min);

                if (different)
                {
                    string save = "Save up to " + (max - min).ToString("0.##") + " Tk with " + Convert.ToString(rows[0]["Company"]);
                    g.DrawString(save, fPrice, saveBrush, new RectangleF(16, 10, w - 32, 24), rightFormat);
                }
                else if (n == 1)
                {
                    g.DrawString("Only one company offers this service", fSmall, Brushes.White,
                        new RectangleF(16, 12, w - 32, 24), rightFormat);
                }

                int top = 46;
                int rowH = Math.Min(44, (h - top - 8) / n);
                if (rowH < 22)
                {
                    rowH = 22;
                }

                int labelW = 190;
                int rightW = 250;
                int barLeft = 16 + labelW;
                int barMaxW = Math.Max(60, w - barLeft - rightW);

                for (int i = 0; i < n; i++)
                {
                    DataRow r = rows[i];
                    string company = Convert.ToString(r["Company"]);
                    decimal price = Convert.ToDecimal(r["Price"]);
                    int y = top + i * rowH;
                    int barH = Math.Max(10, rowH - 14);

                    Color c = neutral;
                    if (different && price == min)
                    {
                        c = green;
                    }
                    else if (different && price == max)
                    {
                        c = red;
                    }

                    g.DrawString(company, fName, Brushes.White, new RectangleF(16, y, labelW - 10, rowH), nameFormat);

                    int bw = Math.Max(12, (int)(barMaxW * (double)(price / max)));
                    Rectangle br = new Rectangle(barLeft, y + (rowH - barH) / 2, bw, barH);
                    using (SolidBrush bb = new SolidBrush(c))
                    using (GraphicsPath p = Theme.RoundRect(br, 4))
                    {
                        g.FillPath(bb, p);
                    }

                    string priceText = price.ToString("0.##") + " Tk";
                    g.DrawString(priceText, fPrice, Brushes.White,
                        new RectangleF(barLeft + bw + 8, y, 120, rowH), nameFormat);

                    if (price > min)
                    {
                        SizeF sz = g.MeasureString(priceText, fPrice);
                        g.DrawString("+" + (price - min).ToString("0.##") + " Tk", fSmall, moreBrush,
                            new RectangleF(barLeft + bw + 8 + sz.Width, y, 100, rowH), nameFormat);
                    }

                    if (different && price == min)
                    {
                        Rectangle pill = new Rectangle(w - 16 - 110, y + (rowH - 24) / 2, 110, 24);
                        using (SolidBrush pb = new SolidBrush(green))
                        using (GraphicsPath pp = Theme.RoundRect(pill, 12))
                        using (SolidBrush dark = new SolidBrush(Color.FromArgb(20, 70, 45)))
                        {
                            g.FillPath(pb, pp);
                            g.DrawString("BEST PRICE", fSmall, dark, pill, center);
                        }
                    }

                    hitRects.Add(new Rectangle(0, y, w, rowH));
                    hitNames.Add(company);
                    hitCompanyIds.Add(Convert.ToInt32(r["CompanyId"]));
                }
            }
        }

        // সব service: প্রতিটার সবচেয়ে কম দাম আর কোন company দেয়
        void DrawOverview(Graphics g, Size size)
        {
            int w = size.Width;
            int h = size.Height;

            List<DealRow> deals = new List<DealRow>();
            foreach (DataRow r in allOffers.Rows)
            {
                string name = Convert.ToString(r["ServiceName"]);
                decimal price = Convert.ToDecimal(r["Price"]);
                string company = Convert.ToString(r["Company"]);

                DealRow last = null;
                if (deals.Count > 0)
                {
                    last = deals[deals.Count - 1];
                }

                if (last != null && string.Equals(last.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    last.Max = price;
                    last.Offers = last.Offers + 1;
                }
                else
                {
                    DealRow d = new DealRow();
                    d.Name = name;
                    d.Min = price;
                    d.Max = price;
                    d.Offers = 1;
                    d.BestCompany = company;
                    deals.Add(d);
                }
            }

            Color green = Color.FromArgb(70, 200, 130);

            using (Font fHead = new Font("Segoe UI", 12, FontStyle.Bold))
            using (Font fName = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fPrice = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fSmall = new Font("Segoe UI", 9))
            using (StringFormat nameFormat = new StringFormat())
            using (StringFormat rightFormat = new StringFormat())
            using (StringFormat center = new StringFormat())
            using (SolidBrush softBrush = new SolidBrush(Color.FromArgb(215, 205, 245)))
            {
                nameFormat.LineAlignment = StringAlignment.Center;
                nameFormat.Trimming = StringTrimming.EllipsisCharacter;
                nameFormat.FormatFlags = StringFormatFlags.NoWrap;
                rightFormat.Alignment = StringAlignment.Far;
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;

                g.DrawString("Best price for each service", fHead, Brushes.White, 16, 10);

                if (deals.Count == 0)
                {
                    g.DrawString("No services yet. Companies will add them after approval.", fSmall, Brushes.White, 16, 48);
                    return;
                }

                int top = 46;
                int avail = h - top - 8;
                int rowH = 34;
                if (deals.Count * rowH > avail)
                {
                    rowH = avail / deals.Count;
                    if (rowH < 24)
                    {
                        rowH = 24;
                    }
                }
                int maxRows = Math.Max(1, avail / rowH);
                int show = Math.Min(deals.Count, maxRows);

                string hint = "Click a service to compare companies";
                if (deals.Count > show)
                {
                    hint = "Showing " + show + " of " + deals.Count + " services. Click one, or use the Service box.";
                }
                g.DrawString(hint, fSmall, softBrush, new RectangleF(16, 12, w - 32, 24), rightFormat);

                decimal globalMax = 1;
                foreach (DealRow d in deals)
                {
                    if (d.Max > globalMax)
                    {
                        globalMax = d.Max;
                    }
                }

                int labelW = 170;
                int barLeft = 16 + labelW;
                int barMaxW = Math.Max(60, w - barLeft - 16 - 200 - 170);

                for (int i = 0; i < show; i++)
                {
                    DealRow d = deals[i];
                    int y = top + i * rowH;
                    int barH = Math.Max(10, rowH - 14);

                    g.DrawString(d.Name, fName, Brushes.White, new RectangleF(16, y, labelW - 10, rowH), nameFormat);

                    int bw = Math.Max(12, (int)(barMaxW * (double)(d.Min / globalMax)));
                    Rectangle br = new Rectangle(barLeft, y + (rowH - barH) / 2, bw, barH);
                    using (SolidBrush bb = new SolidBrush(green))
                    using (GraphicsPath p = Theme.RoundRect(br, 4))
                    {
                        g.FillPath(bb, p);
                    }

                    string priceText = d.Min.ToString("0.##") + " Tk";
                    g.DrawString(priceText, fPrice, Brushes.White,
                        new RectangleF(barLeft + bw + 8, y, 200, rowH), nameFormat);
                    SizeF sz = g.MeasureString(priceText, fPrice);
                    g.DrawString("- " + d.BestCompany, fSmall, softBrush,
                        new RectangleF(barLeft + bw + 8 + sz.Width, y, 200, rowH), nameFormat);

                    if (d.Offers > 1 && d.Max > d.Min)
                    {
                        Rectangle pill = new Rectangle(w - 16 - 160, y + (rowH - 24) / 2, 160, 24);
                        using (Pen pen = new Pen(Color.FromArgb(150, 240, 190), 1.5f))
                        using (GraphicsPath pp = Theme.RoundRect(pill, 12))
                        using (SolidBrush tb = new SolidBrush(Color.FromArgb(150, 240, 190)))
                        {
                            g.DrawPath(pen, pp);
                            g.DrawString("Save up to " + (d.Max - d.Min).ToString("0.##") + " Tk", fSmall, tb, pill, center);
                        }
                    }
                    else if (d.Offers > 1)
                    {
                        g.DrawString("Same price everywhere", fSmall, softBrush,
                            new RectangleF(w - 16 - 160, y, 160, rowH), rightFormat);
                    }
                    else
                    {
                        g.DrawString("1 company only", fSmall, softBrush,
                            new RectangleF(w - 16 - 160, y, 160, rowH), rightFormat);
                    }

                    hitRects.Add(new Rectangle(0, y, w, rowH));
                    hitNames.Add(d.Name);
                    hitCompanyIds.Add(0);
                }
            }
        }

        // chart এর কোনো সারিতে click করলে
        private void pnlChart_MouseClick(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < hitRects.Count; i++)
            {
                if (!hitRects[i].Contains(e.Location))
                {
                    continue;
                }

                if (hitMode == 2)
                {
                    if (cmbCompany.SelectedIndex != 0)
                    {
                        cmbCompany.SelectedIndex = 0;
                    }

                    int idx = cmbServiceFilter.Items.IndexOf(hitNames[i]);
                    if (idx >= 0)
                    {
                        cmbServiceFilter.SelectedIndex = idx;
                    }
                }
                else if (hitMode == 1)
                {
                    for (int k = 0; k < cmbCompany.Items.Count; k++)
                    {
                        if (cmbCompany.Items[k] is CompanyItem item && item.Id == hitCompanyIds[i])
                        {
                            cmbCompany.SelectedIndex = k;
                            break;
                        }
                    }
                }
                return;
            }
        }

        private void pnlChart_MouseMove(object sender, MouseEventArgs e)
        {
            bool onRow = false;
            for (int i = 0; i < hitRects.Count; i++)
            {
                if (hitRects[i].Contains(e.Location))
                {
                    onRow = true;
                }
            }

            pnlChart.Cursor = onRow ? Cursors.Hand : Cursors.Default;
        }

        // ---------- মোট টাকা আর বাছাই ----------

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

        // ---------- database থেকে আনা ----------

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

        void LoadOffers()
        {
            allOffers = DB.GetData(
                "SELECT s.ServiceId, s.ServiceName, s.Price, s.CompanyId, ISNULL(u.CompanyName, u.Name) AS Company " +
                "FROM Services s JOIN Users u ON s.CompanyId = u.UserId " +
                "WHERE u.Role = 'Admin' AND u.Status = 'Approved' " +
                "ORDER BY s.ServiceName, s.Price");
        }

        int SelectedCompanyId()
        {
            if (cmbCompany.SelectedItem != null)
            {
                return ((CompanyItem)cmbCompany.SelectedItem).Id;
            }
            return 0;
        }

        void LoadServiceNames()
        {
            int companyFilter = SelectedCompanyId();
            string filter = "1 = 1";
            if (companyFilter != 0)
            {
                filter = "CompanyId = " + companyFilter;
            }

            DataRow[] rows = allOffers.Select(filter, "ServiceName");
            string keep = Convert.ToString(cmbServiceFilter.SelectedItem);

            cmbServiceFilter.SelectedIndexChanged -= cmbServiceFilter_SelectedIndexChanged;
            cmbServiceFilter.Items.Clear();
            cmbServiceFilter.Items.Add("All Services");

            string lastName = "";
            foreach (DataRow r in rows)
            {
                string name = Convert.ToString(r["ServiceName"]);
                if (!string.Equals(name, lastName, StringComparison.OrdinalIgnoreCase))
                {
                    cmbServiceFilter.Items.Add(name);
                    lastName = name;
                }
            }

            int idx = cmbServiceFilter.Items.IndexOf(keep);
            cmbServiceFilter.SelectedIndex = (idx >= 0) ? idx : 0;
            cmbServiceFilter.SelectedIndexChanged += cmbServiceFilter_SelectedIndexChanged;
        }

        void LoadServices()
        {
            int filterId = SelectedCompanyId();

            string serviceName = "";
            if (cmbServiceFilter.SelectedIndex > 0)
            {
                serviceName = Convert.ToString(cmbServiceFilter.SelectedItem);
            }

            string filter = "1 = 1";
            if (filterId != 0)
            {
                filter = filter + " AND CompanyId = " + filterId;
            }
            if (serviceName != "")
            {
                filter = filter + " AND ServiceName = '" + serviceName.Replace("'", "''") + "'";
            }

            DataRow[] rows = allOffers.Select(filter, "ServiceName, Price");

            loadingList = true;
            clbServices.Items.Clear();

            foreach (DataRow r in rows)
            {
                ServiceItem s = new ServiceItem();
                s.Id = Convert.ToInt32(r["ServiceId"]);
                s.CompanyId = Convert.ToInt32(r["CompanyId"]);
                s.CompanyName = Convert.ToString(r["Company"]);
                s.Price = Convert.ToDecimal(r["Price"]);
                s.Text = r["ServiceName"] + " - " + s.CompanyName + " - " + s.Price.ToString("0.##") + " Tk";

                int index = clbServices.Items.Add(s);

                if (IsChosen(s.Id))
                {
                    clbServices.SetItemChecked(index, true);
                }
            }

            loadingList = false;
            RefreshChosenInfo();
            pnlChart.Invalidate();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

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

            LoadOffers();
            LoadServiceNames();
            LoadServices();
            LoadBookings();
        }

        private void cmbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadServiceNames();
            LoadServices();
        }

        private void cmbServiceFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void clbServices_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (loadingList)
            {
                return;
            }

            ServiceItem clicked = (ServiceItem)clbServices.Items[e.Index];

            if (e.NewValue == CheckState.Checked)
            {
                if (chosen.Count > 0 && chosen[0].CompanyId != clicked.CompanyId)
                {
                    MessageBox.Show("One booking can be with one company only. You have already chosen services of " +
                        chosen[0].CompanyName + ". Press Clear selection to start again.");
                    e.NewValue = e.CurrentValue;
                    return;
                }

                if (!IsChosen(clicked.Id))
                {
                    chosen.Add(clicked);
                }
            }
            else
            {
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
            decimal extra = emergency ? EmergencyCharge : 0;

            int companyId = chosen[0].CompanyId;
            string doneWith = chosen[0].CompanyName;
            string totalText = lblTotal.Text;

            try
            {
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

                foreach (ServiceItem s in chosen)
                {
                    DB.Run(
                        "INSERT INTO BookingItems(BookingId, ServiceId, Price) VALUES(@b, @s, @p)",
                        new SqlParameter("@b", bookingId),
                        new SqlParameter("@s", s.Id),
                        new SqlParameter("@p", s.Price));
                }

                MessageBox.Show("Booking done with " + doneWith + ". " + totalText);

                txtCarNo.Clear();
                chkEmergency.Checked = false;
                ClearChoice();

                LoadBookings();
                showChart = false;
                ApplyTabs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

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

    class CompanyItem
    {
        public int Id;
        public string Name = "";

        public override string ToString()
        {
            return Name;
        }
    }

    class DealRow
    {
        public string Name = "";
        public decimal Min;
        public decimal Max;
        public int Offers;
        public string BestCompany = "";
    }

    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }
    }
}