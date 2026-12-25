using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CarService
{
    public partial class OverviewForm : Form
    {
        Rectangle card = new Rectangle(20, 15, 1060, 710);   // মাঝের কাচের কার্ড (default size)

        // সংখ্যা গুলো
        int companies, pendingRequests, customers, totalBookings, completed, emergency;
        decimal totalIncome, completedIncome;
        DataTable byCompany = new DataTable();       // company অনুযায়ী booking আর আয়
        DataTable byService = new DataTable();       // service অনুযায়ী চাহিদা আর আয়

        // chart এর দুই রং
        Color demandColor = Color.FromArgb(255, 214, 102);   // হলুদ: booking সংখ্যা
        Color incomeColor = Color.FromArgb(110, 231, 183);   // সবুজ: আয়

        public OverviewForm()
        {
            InitializeComponent();
            SetupOnce();
            DoLayout();

            // Form event Designer.cs-এ জুড়ে আছে; code দিয়ে বানানো বাটন এখানে জুড়ে দেওয়া হলো
            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnClose.Click -= btnClose_Click;
            btnClose.Click += btnClose_Click;
        }

        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "System Overview";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(1000, 720);
            this.ClientSize = new Size(1100, 740);
            this.DoubleBuffered = true;
        }

        // window এর মাপ অনুযায়ী কার্ড আর বাটন বসানো
        void DoLayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            if (w < 200 || h < 200)
            {
                return;
            }

            card = new Rectangle(20, 15, w - 40, h - 30);

            Theme.StyleWhiteButton(btnRefresh, "Refresh", card.Right - 40 - 110 - 10 - 110, card.Top + 20, 110, 40);
            Theme.StyleOutlineButton(btnClose, "Close", card.Right - 40 - 110, card.Top + 20, 110, 40, h);

            backdrop.CardBounds = card;
            backdrop.TitleBounds = new Rectangle(card.Left + 40, card.Top + 12, card.Width - 40 - 290, 56);
            backdrop.Invalidate();
        }

        private void OverviewForm_Resize(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
        }

        // database থেকে পুরো system এর সব সংখ্যা আনা
        void LoadData()
        {
            // user দের গোনা
            DataTable u = DB.GetData(
                "SELECT " +
                "ISNULL(SUM(CASE WHEN Role = 'Admin' AND Status = 'Approved' THEN 1 ELSE 0 END), 0) AS Companies, " +
                "ISNULL(SUM(CASE WHEN Role = 'Admin' AND Status = 'Pending' THEN 1 ELSE 0 END), 0) AS PendingReq, " +
                "ISNULL(SUM(CASE WHEN Role = 'Customer' THEN 1 ELSE 0 END), 0) AS Customers " +
                "FROM Users");

            companies = Convert.ToInt32(u.Rows[0]["Companies"]);
            pendingRequests = Convert.ToInt32(u.Rows[0]["PendingReq"]);
            customers = Convert.ToInt32(u.Rows[0]["Customers"]);

            // booking এর গোনা
            DataTable bk = DB.GetData(
                "SELECT COUNT(*) AS Total, " +
                "ISNULL(SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END), 0) AS Completed, " +
                "ISNULL(SUM(CASE WHEN IsEmergency = 1 THEN 1 ELSE 0 END), 0) AS Emergency " +
                "FROM Bookings");

            totalBookings = Convert.ToInt32(bk.Rows[0]["Total"]);
            completed = Convert.ToInt32(bk.Rows[0]["Completed"]);
            emergency = Convert.ToInt32(bk.Rows[0]["Emergency"]);

            // আয়: সব booking আর শুধু Completed (service এর দাম + emergency charge)
            DataTable inc = DB.GetData(
                "SELECT ISNULL(SUM(t.ItemsTotal + b.ExtraCharge), 0) AS TotalIncome, " +
                "ISNULL(SUM(CASE WHEN b.Status = 'Completed' THEN t.ItemsTotal + b.ExtraCharge ELSE 0 END), 0) AS CompletedIncome " +
                "FROM Bookings b " +
                "CROSS APPLY (SELECT ISNULL(SUM(i.Price), 0) AS ItemsTotal FROM BookingItems i WHERE i.BookingId = b.BookingId) t");

            totalIncome = Convert.ToDecimal(inc.Rows[0]["TotalIncome"]);
            completedIncome = Convert.ToDecimal(inc.Rows[0]["CompletedIncome"]);

            // company অনুযায়ী: কত booking আর কত আয়
            byCompany = DB.GetData(
                "SELECT TOP 8 ISNULL(u.CompanyName, u.Name) AS Name, COUNT(*) AS Demand, " +
                "SUM(t.ItemsTotal + b.ExtraCharge) AS Income " +
                "FROM Users u " +
                "JOIN Bookings b ON b.CompanyId = u.UserId " +
                "CROSS APPLY (SELECT ISNULL(SUM(i.Price), 0) AS ItemsTotal FROM BookingItems i WHERE i.BookingId = b.BookingId) t " +
                "WHERE u.Role = 'Admin' " +
                "GROUP BY u.UserId, u.CompanyName, u.Name " +
                "ORDER BY COUNT(*) DESC, SUM(t.ItemsTotal + b.ExtraCharge) DESC");

            // service অনুযায়ী: পুরো system এ কতবার booking আর কত আয়
            byService = DB.GetData(
                "SELECT TOP 8 s.ServiceName AS Name, COUNT(*) AS Demand, SUM(i.Price) AS Income " +
                "FROM BookingItems i JOIN Services s ON i.ServiceId = s.ServiceId " +
                "GROUP BY s.ServiceName " +
                "ORDER BY COUNT(*) DESC, SUM(i.Price) DESC");

            backdrop.Companies = companies;
            backdrop.PendingRequests = pendingRequests;
            backdrop.Customers = customers;
            backdrop.TotalBookings = totalBookings;
            backdrop.Completed = completed;
            backdrop.Emergency = emergency;
            backdrop.TotalIncome = totalIncome;
            backdrop.CompletedIncome = completedIncome;
            backdrop.ByCompany = byCompany;
            backdrop.ByService = byService;
            backdrop.Invalidate();
            this.Invalidate();
        }

        private void OverviewForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ---------- আঁকা ----------

        private void OverviewForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Theme.DrawBackground(g, ClientRectangle, card);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int left = card.Left + 40;
            int inner = card.Width - 80;

            DrawTitle(g);
            DrawCards(g, left, inner);
            DrawNotes(g, left);

            // দুই chart পাশাপাশি
            int chartTop = card.Top + 262;
            int gap = 40;
            int halfW = (inner - gap) / 2;
            int chartH = card.Bottom - 30 - chartTop;

            DrawLegend(g, left, card.Top + 232);
            DrawBars(g, new Rectangle(left, chartTop, halfW, chartH), "Companies: bookings and income", byCompany);
            DrawBars(g, new Rectangle(left + halfW + gap, chartTop, halfW, chartH), "Services: demand and income", byService);
        }

        // উপরের নাম
        void DrawTitle(Graphics g)
        {
            using (Font f = new Font("Segoe UI", 22, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(150, 25, 10, 70)))
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                RectangleF r = new RectangleF(card.Left + 40, card.Top + 12, card.Width - 40 - 290, 56);
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString("System Overview", f, shadow, rs, sf);
                g.DrawString("System Overview", f, Brushes.White, r, sf);
            }
        }

        // আটটা সংখ্যার বাক্স
        void DrawCards(Graphics g, int left, int inner)
        {
            string[] labels = { "Companies", "Requests waiting", "Customers", "Total Bookings",
                                "Completed", "Emergency", "Income (all)", "Income (completed)" };
            string[] values = { companies.ToString(), pendingRequests.ToString(), customers.ToString(),
                                totalBookings.ToString(), completed.ToString(), emergency.ToString(),
                                totalIncome.ToString("N0"), completedIncome.ToString("N0") };

            Color amber = Color.FromArgb(255, 214, 102);
            Color[] colors = { Color.White, (pendingRequests > 0) ? amber : Color.White, Color.FromArgb(150, 200, 255),
                               Color.White, Color.FromArgb(160, 240, 190), Color.FromArgb(255, 170, 170),
                               Color.White, Color.White };

            int gap = 10;
            int cw = (inner - 7 * gap) / 8;
            int top = card.Top + 84;

            using (Font fv = new Font("Segoe UI", 15, FontStyle.Bold))
            using (Font fl = new Font("Segoe UI", 9))
            using (StringFormat center = new StringFormat())
            using (SolidBrush glass = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
            using (Pen border = new Pen(Color.FromArgb(120, 255, 255, 255), 1))
            {
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < 8; i++)
                {
                    Rectangle r = new Rectangle(left + i * (cw + gap), top, cw, 80);

                    using (GraphicsPath p = Theme.RoundRect(r, 12))
                    {
                        g.FillPath(glass, p);
                        g.DrawPath(border, p);
                    }

                    using (SolidBrush vb = new SolidBrush(colors[i]))
                    {
                        g.DrawString(values[i], fv, vb, new RectangleF(r.X, r.Y + 8, r.Width, 34), center);
                    }
                    g.DrawString(labels[i], fl, Brushes.White, new RectangleF(r.X + 3, r.Y + 44, r.Width - 6, 32), center);
                }
            }
        }

        // সেরা company, সেরা service আর অপেক্ষায় থাকা অনুরোধের লেখা
        void DrawNotes(Graphics g, int left)
        {
            string line = "";

            if (byCompany.Rows.Count > 0)
            {
                line = "Top company: " + byCompany.Rows[0]["Name"] + " (" + byCompany.Rows[0]["Demand"] + " bookings)";
            }

            if (byService.Rows.Count > 0)
            {
                if (line != "")
                {
                    line = line + "      ";
                }
                line = line + "Most in demand: " + byService.Rows[0]["Name"] + " (" + byService.Rows[0]["Demand"] + " bookings)";
            }

            using (Font f = new Font("Segoe UI", 12, FontStyle.Bold))
            using (SolidBrush amber = new SolidBrush(Color.FromArgb(255, 214, 102)))
            {
                if (line != "")
                {
                    g.DrawString(line, f, Brushes.White, left, card.Top + 174);
                }

                if (pendingRequests > 0)
                {
                    g.DrawString(pendingRequests + " company request(s) waiting for approval. Close this page and use Accept or Reject.",
                        f, amber, left, card.Top + 198);
                }
            }
        }

        // কোন রং কী বোঝায়
        void DrawLegend(Graphics g, int left, int y)
        {
            using (Font fs = new Font("Segoe UI", 9))
            using (SolidBrush b1 = new SolidBrush(demandColor))
            using (SolidBrush b2 = new SolidBrush(incomeColor))
            {
                g.FillRectangle(b1, left, y + 3, 12, 12);
                g.DrawString("Bookings (demand)", fs, Brushes.White, left + 18, y);
                g.FillRectangle(b2, left + 150, y + 3, 12, 12);
                g.DrawString("Income (Tk)", fs, Brushes.White, left + 168, y);
                g.DrawString("Each bar is scaled to its own largest value.", fs, Brushes.White, left + 270, y);
            }
        }

        // একটা chart আঁকা: নাম, হলুদ দাগ (booking), সবুজ দাগ (আয়)
        void DrawBars(Graphics g, Rectangle area, string title, DataTable table)
        {
            using (Font fh = new Font("Segoe UI", 13, FontStyle.Bold))
            {
                g.DrawString(title, fh, Brushes.White, area.Left, area.Top);
            }

            int n = table.Rows.Count;
            int rowsTop = area.Top + 34;
            int rowsBottom = area.Bottom;

            // কিছু না থাকলে
            if (n == 0)
            {
                using (Font f = new Font("Segoe UI", 11))
                using (StringFormat center = new StringFormat())
                {
                    center.Alignment = StringAlignment.Center;
                    center.LineAlignment = StringAlignment.Center;
                    g.DrawString("No bookings yet.", f, Brushes.White,
                        new RectangleF(area.Left, rowsTop, area.Width, rowsBottom - rowsTop), center);
                }
                return;
            }

            int rowH = (rowsBottom - rowsTop) / n;
            if (rowH > 54)
            {
                rowH = 54;
            }

            int labelW = 140;
            int valueW = 95;
            int barLeft = area.Left + labelW;
            int barMaxW = Math.Max(40, area.Width - labelW - valueW);

            // সবচেয়ে বড় সংখ্যা দুটো (দাগের মাপ ঠিক করতে)
            int maxDemand = 1;
            decimal maxIncome = 1;
            foreach (DataRow row in table.Rows)
            {
                int d = Convert.ToInt32(row["Demand"]);
                decimal inc = Convert.ToDecimal(row["Income"]);
                if (d > maxDemand)
                {
                    maxDemand = d;
                }
                if (inc > maxIncome)
                {
                    maxIncome = inc;
                }
            }

            using (Font fn = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fv = new Font("Segoe UI", 9, FontStyle.Bold))
            using (StringFormat nameFormat = new StringFormat())
            using (StringFormat valFormat = new StringFormat())
            using (SolidBrush demandBrush = new SolidBrush(demandColor))
            using (SolidBrush incomeBrush = new SolidBrush(incomeColor))
            using (Pen line = new Pen(Color.FromArgb(60, 255, 255, 255), 1))
            {
                nameFormat.LineAlignment = StringAlignment.Center;
                nameFormat.Trimming = StringTrimming.EllipsisCharacter;
                nameFormat.FormatFlags = StringFormatFlags.NoWrap;
                valFormat.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < n; i++)
                {
                    DataRow row = table.Rows[i];
                    int d = Convert.ToInt32(row["Demand"]);
                    decimal inc = Convert.ToDecimal(row["Income"]);

                    int y = rowsTop + i * rowH;
                    int barH = Math.Max(8, (rowH - 12) / 2);

                    // company বা service এর নাম
                    g.DrawString(Convert.ToString(row["Name"]), fn, Brushes.White,
                        new RectangleF(area.Left, y, labelW - 10, rowH), nameFormat);

                    // হলুদ দাগ: booking সংখ্যা
                    int dw = Math.Max(4, (int)(barMaxW * (double)d / maxDemand));
                    g.FillRectangle(demandBrush, barLeft, y + 5, dw, barH);
                    g.DrawString(d.ToString(), fv, Brushes.White,
                        new RectangleF(barLeft + dw + 6, y + 5, valueW, barH), valFormat);

                    // সবুজ দাগ: আয়
                    int iw = Math.Max(4, (int)(barMaxW * (double)(inc / maxIncome)));
                    g.FillRectangle(incomeBrush, barLeft, y + 5 + barH + 2, iw, barH);
                    g.DrawString(inc.ToString("N0") + " Tk", fv, Brushes.White,
                        new RectangleF(barLeft + iw + 6, y + 5 + barH + 2, valueW, barH), valFormat);

                    // সারির নিচে হালকা দাগ
                    g.DrawLine(line, area.Left, y + rowH - 1, area.Right, y + rowH - 1);
                }
            }
        }
    }
}