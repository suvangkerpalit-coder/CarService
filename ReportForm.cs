using System.Data;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CarService
{
    public partial class ReportForm : Form
    {
        int companyId;                 // কোন company র report
        string companyName = "";

        Rectangle card = new Rectangle(20, 15, 1060, 710);   // মাঝের কাচের কার্ড (default size)

        // সংখ্যা গুলো
        int total, pending, inProgress, completed, emergency;
        decimal totalIncome, completedIncome;
        DataTable demand = new DataTable();   // service অনুযায়ী চাহিদা আর আয়

        // chart এর দুই রঙ
        Color demandColor = Color.FromArgb(255, 214, 102);   // হলুদ: booking সংখ্যা
        Color incomeColor = Color.FromArgb(110, 231, 183);   // সবুজ: আয়

        // Visual Studio Designer-এ ফর্ম খোলার জন্য parameterless constructor
        public ReportForm() : this(0)
        {
        }

        public ReportForm(int id)
        {
            InitializeComponent();
            companyId = id;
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
            this.Text = "Company Report";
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

        private void ReportForm_Resize(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
        }

        // database থেকে সব সংখ্যা আনা
        void LoadData()
        {
            // company র নাম
            DataTable dt = DB.GetData(
                "SELECT Name, CompanyName FROM Users WHERE UserId = @c",
                new SqlParameter("@c", companyId));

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

            // booking এর গোনা
            DataTable s = DB.GetData(
                "SELECT COUNT(*) AS Total, " +
                "ISNULL(SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END), 0) AS Pending, " +
                "ISNULL(SUM(CASE WHEN Status = 'In Progress' THEN 1 ELSE 0 END), 0) AS InProgress, " +
                "ISNULL(SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END), 0) AS Completed, " +
                "ISNULL(SUM(CASE WHEN IsEmergency = 1 THEN 1 ELSE 0 END), 0) AS Emergency " +
                "FROM Bookings WHERE CompanyId = @c",
                new SqlParameter("@c", companyId));

            DataRow r = s.Rows[0];
            total = Convert.ToInt32(r["Total"]);
            pending = Convert.ToInt32(r["Pending"]);
            inProgress = Convert.ToInt32(r["InProgress"]);
            completed = Convert.ToInt32(r["Completed"]);
            emergency = Convert.ToInt32(r["Emergency"]);

            // আয়: সব booking আর শুধু Completed (service এর দাম + emergency charge)
            DataTable inc = DB.GetData(
                "SELECT ISNULL(SUM(t.ItemsTotal + b.ExtraCharge), 0) AS TotalIncome, " +
                "ISNULL(SUM(CASE WHEN b.Status = 'Completed' THEN t.ItemsTotal + b.ExtraCharge ELSE 0 END), 0) AS CompletedIncome " +
                "FROM Bookings b " +
                "CROSS APPLY (SELECT ISNULL(SUM(i.Price), 0) AS ItemsTotal FROM BookingItems i WHERE i.BookingId = b.BookingId) t " +
                "WHERE b.CompanyId = @c",
                new SqlParameter("@c", companyId));

            totalIncome = Convert.ToDecimal(inc.Rows[0]["TotalIncome"]);
            completedIncome = Convert.ToDecimal(inc.Rows[0]["CompletedIncome"]);

            // service অনুযায়ী চাহিদা (কতবার booking) আর আয়, বেশি চাহিদা আগে
            demand = DB.GetData(
                "SELECT TOP 8 s.ServiceName, COUNT(*) AS Demand, SUM(i.Price) AS Income " +
                "FROM BookingItems i " +
                "JOIN Bookings b ON i.BookingId = b.BookingId " +
                "JOIN Services s ON i.ServiceId = s.ServiceId " +
                "WHERE b.CompanyId = @c " +
                "GROUP BY s.ServiceName " +
                "ORDER BY COUNT(*) DESC, SUM(i.Price) DESC",
                new SqlParameter("@c", companyId));

            backdrop.Total = total;
            backdrop.Pending = pending;
            backdrop.InProgress = inProgress;
            backdrop.Completed = completed;
            backdrop.Emergency = emergency;
            backdrop.TotalIncome = totalIncome;
            backdrop.CompletedIncome = completedIncome;
            backdrop.Demand = demand;

            this.Text = companyName + " - Report";
            backdrop.Title = (companyName == "") ? "Report" : companyName + " - Report";
            backdrop.Invalidate();
            this.Invalidate();
        }

        private void ReportForm_Load(object sender, EventArgs e)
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

        private void ReportForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Theme.DrawBackground(g, ClientRectangle, card);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int left = card.Left + 40;
            int inner = card.Width - 80;

            DrawTitle(g);
            DrawCards(g, left, inner);
            DrawChart(g, left, inner);
        }

        // উপরের নাম
        void DrawTitle(Graphics g)
        {
            string title = (companyName == "") ? "Report" : companyName + " - Report";

            using (Font f = new Font("Segoe UI", 22, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(150, 25, 10, 70)))
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                RectangleF r = new RectangleF(card.Left + 40, card.Top + 12, card.Width - 40 - 290, 56);
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString(title, f, shadow, rs, sf);
                g.DrawString(title, f, Brushes.White, r, sf);
            }
        }

        // সাতটা সংখ্যার বাক্স আর "Most in demand" লেখা
        void DrawCards(Graphics g, int left, int inner)
        {
            string[] labels = { "Total Bookings", "Pending", "In Progress", "Completed", "Emergency", "Income (all)", "Income (completed)" };
            string[] values = { total.ToString(), pending.ToString(), inProgress.ToString(), completed.ToString(),
                                emergency.ToString(), totalIncome.ToString("N0"), completedIncome.ToString("N0") };
            Color[] colors = { Color.White, Color.FromArgb(255, 214, 102), Color.FromArgb(150, 200, 255),
                               Color.FromArgb(160, 240, 190), Color.FromArgb(255, 170, 170), Color.White, Color.White };

            int gap = 10;
            int cw = (inner - 6 * gap) / 7;
            int top = card.Top + 84;

            using (Font fv = new Font("Segoe UI", 16, FontStyle.Bold))
            using (Font fl = new Font("Segoe UI", 9))
            using (StringFormat center = new StringFormat())
            using (SolidBrush glass = new SolidBrush(Color.FromArgb(50, 255, 255, 255)))
            using (Pen border = new Pen(Color.FromArgb(120, 255, 255, 255), 1))
            {
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < 7; i++)
                {
                    Rectangle r = new Rectangle(left + i * (cw + gap), top, cw, 80);

                    using (GraphicsPath p = Theme.RoundRect(r, 12))
                    {
                        g.FillPath(glass, p);
                        g.DrawPath(border, p);
                    }

                    using (SolidBrush vb = new SolidBrush(colors[i]))
                    {
                        g.DrawString(values[i], fv, vb, new RectangleF(r.X, r.Y + 8, r.Width, 36), center);
                    }
                    g.DrawString(labels[i], fl, Brushes.White, new RectangleF(r.X + 4, r.Y + 44, r.Width - 8, 32), center);
                }
            }

            // সবচেয়ে বেশি চাহিদার service
            if (demand.Rows.Count > 0)
            {
                string text = "Most in demand: " + demand.Rows[0]["ServiceName"] + " (" + demand.Rows[0]["Demand"] + " bookings)";
                using (Font f = new Font("Segoe UI", 12, FontStyle.Bold))
                {
                    g.DrawString(text, f, Brushes.White, left, card.Top + 176);
                }
            }
        }

        // এক chart: service অনুযায়ী চাহিদা (হলুদ) আর আয় (সবুজ)
        void DrawChart(Graphics g, int left, int inner)
        {
            int chartTop = card.Top + 212;

            using (Font fh = new Font("Segoe UI", 14, FontStyle.Bold))
            using (Font fs = new Font("Segoe UI", 9))
            using (SolidBrush b1 = new SolidBrush(demandColor))
            using (SolidBrush b2 = new SolidBrush(incomeColor))
            {
                g.DrawString("Demand and income by service", fh, Brushes.White, left, chartTop);

                // কোন রং কী বোঝায়
                g.FillRectangle(b1, left, chartTop + 34, 12, 12);
                g.DrawString("Bookings (demand)", fs, Brushes.White, left + 18, chartTop + 31);
                g.FillRectangle(b2, left + 150, chartTop + 34, 12, 12);
                g.DrawString("Income (Tk)", fs, Brushes.White, left + 168, chartTop + 31);
                g.DrawString("Each bar is scaled to its own largest value.", fs, Brushes.White, left + 270, chartTop + 31);
            }

            int n = demand.Rows.Count;
            int rowsTop = chartTop + 58;
            int rowsBottom = card.Bottom - 30;

            // booking না থাকলে
            if (n == 0)
            {
                using (Font f = new Font("Segoe UI", 12))
                using (StringFormat center = new StringFormat())
                {
                    center.Alignment = StringAlignment.Center;
                    center.LineAlignment = StringAlignment.Center;
                    g.DrawString("No bookings yet. The chart fills up after customers book.", f, Brushes.White,
                        new RectangleF(left, rowsTop, inner, rowsBottom - rowsTop), center);
                }
                return;
            }

            int rowH = (rowsBottom - rowsTop) / n;
            if (rowH > 56)
            {
                rowH = 56;
            }

            int labelW = 200;
            int valueW = 110;
            int barLeft = left + labelW;
            int barMaxW = inner - labelW - valueW;

            // সবচেয়ে বড় সংখ্যা দুটো বের করা (দাগের মাপ ঠিক করতে)
            int maxDemand = 1;
            decimal maxIncome = 1;
            foreach (DataRow row in demand.Rows)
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
                    DataRow row = demand.Rows[i];
                    int d = Convert.ToInt32(row["Demand"]);
                    decimal inc = Convert.ToDecimal(row["Income"]);

                    int y = rowsTop + i * rowH;
                    int barH = Math.Max(8, (rowH - 12) / 2);

                    // service এর নাম
                    g.DrawString(Convert.ToString(row["ServiceName"]), fn, Brushes.White,
                        new RectangleF(left, y, labelW - 10, rowH), nameFormat);

                    // হলুদ দাগ: কতবার booking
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
                    g.DrawLine(line, left, y + rowH - 1, left + inner, y + rowH - 1);
                }
            }
        }

        private void backdrop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {

        }
    }
}