using System.ComponentModel;
using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CarService
{
    // ফর্মের পেছনের gradient, কাচের কার্ড, টাইটেল, দাগ আর chart আঁকে।
    // Form-এর Paint-এর বদলে আলাদা child control হিসেবে আঁকা হয়, তাই
    // Visual Studio-র Design ট্যাবেও ঠিক রানটাইমের মতো দেখা যায়।
    public class BackdropPanel : Panel
    {
        public BackdropPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(52, 32, 120);
        }

        [DefaultValue(typeof(Color), "52, 32, 120")]
        public Color TopColor { get; set; } = Color.FromArgb(52, 32, 120);
        [DefaultValue(typeof(Color), "150, 105, 190")]
        public Color BottomColor { get; set; } = Color.FromArgb(150, 105, 190);
        [DefaultValue(typeof(Rectangle), "20, 15, 1060, 710")]
        public Rectangle CardBounds { get; set; } = new Rectangle(20, 15, 1060, 710);
        [DefaultValue(true)]
        public bool DrawCard { get; set; } = true;
        [DefaultValue("")]
        public string Title { get; set; } = "";
        [DefaultValue(typeof(Rectangle), "60, 27, 700, 56")]
        public Rectangle TitleBounds { get; set; } = new Rectangle(60, 27, 700, 56);
        [DefaultValue(22F)]
        public float TitleSize { get; set; } = 22F;
        [DefaultValue(false)]
        public bool TitleCentered { get; set; } = false;

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush bg = new LinearGradientBrush(ClientRectangle, TopColor, BottomColor, 90f))
            {
                g.FillRectangle(bg, ClientRectangle);
            }

            DrawBackdrop(g);

            if (DrawCard)
            {
                using (GraphicsPath path = Theme.RoundRect(CardBounds, 25))
                using (SolidBrush glass = new SolidBrush(Color.FromArgb(56, 255, 255, 255)))
                using (Pen border = new Pen(Color.FromArgb(150, 255, 255, 255), 2))
                {
                    g.FillPath(glass, path);
                    g.DrawPath(border, path);
                }
            }

            DrawTitle(g);
            DrawContent(g);
            DrawFieldUnderlines(g);

            base.OnPaint(e);
        }

        protected virtual void DrawBackdrop(Graphics g)
        {
        }

        protected virtual void DrawContent(Graphics g)
        {
        }

        protected virtual void DrawFieldUnderlines(Graphics g)
        {
            using (Pen line = new Pen(Color.White, 2))
            {
                foreach (Control c in Controls)
                {
                    if (c is TextBox && c.Visible)
                    {
                        g.DrawLine(line, c.Left, c.Bottom + 5, c.Right, c.Bottom + 5);
                    }
                }
            }
        }

        void DrawTitle(Graphics g)
        {
            if (string.IsNullOrEmpty(Title))
            {
                return;
            }

            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (Font f = new Font("Segoe UI", TitleSize, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(150, 25, 10, 70)))
            {
                sf.Alignment = TitleCentered ? StringAlignment.Center : StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                RectangleF r = TitleBounds;
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString(Title, f, shadow, rs, sf);
                g.DrawString(Title, f, Brushes.White, r, sf);
            }
        }
    }

    // Login পেজের পাহাড়, বরফ আর গাছ
    public class LoginBackdrop : BackdropPanel
    {
        public LoginBackdrop()
        {
            Title = "";
            CardBounds = new Rectangle(280, 25, 340, 490);
        }

        protected override void DrawBackdrop(Graphics g)
        {
            using (SolidBrush mountain = new SolidBrush(Color.FromArgb(95, 55, 140)))
            {
                g.FillPolygon(mountain, new Point[] {
                    new Point(0, 460), new Point(0, 300), new Point(90, 220),
                    new Point(170, 330), new Point(260, 260), new Point(260, 460) });
                g.FillPolygon(mountain, new Point[] {
                    new Point(640, 460), new Point(640, 270), new Point(740, 200),
                    new Point(820, 310), new Point(900, 240), new Point(900, 460) });
            }

            using (SolidBrush snow = new SolidBrush(Color.FromArgb(170, 140, 205)))
            {
                g.FillRectangle(snow, 0, ClientSize.Height - 80, ClientSize.Width, 80);
            }

            DrawTree(g, 60, 480, 200);
            DrawTree(g, 150, 490, 220);
            DrawTree(g, 760, 490, 240);
            DrawTree(g, 840, 480, 170);
        }

        void DrawTree(Graphics g, int cx, int baseY, int h)
        {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(40, 60, 140)))
            {
                for (int i = 0; i < 3; i++)
                {
                    int top = baseY - h + i * (h / 4);
                    int half = h / 4 + i * (h / 8);
                    g.FillPolygon(b, new Point[] {
                        new Point(cx, top),
                        new Point(cx - half, top + h / 2),
                        new Point(cx + half, top + h / 2) });
                }
            }
        }

        protected override void DrawFieldUnderlines(Graphics g)
        {
            using (Pen line = new Pen(Color.White, 2))
            {
                foreach (Control c in Controls)
                {
                    if (c is TextBox && c.Visible)
                    {
                        g.DrawLine(line, CardBounds.Left + 30, c.Bottom + 5, CardBounds.Right - 30, c.Bottom + 5);
                    }
                }
            }
        }
    }

    // Overview পেজের ৮টা সংখ্যার বাক্স আর দুইটা chart
    public class OverviewBackdrop : BackdropPanel
    {
        readonly Color demandColor = Color.FromArgb(255, 214, 102);
        readonly Color incomeColor = Color.FromArgb(110, 231, 183);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Companies { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PendingRequests { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Customers { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TotalBookings { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Completed { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Emergency { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal TotalIncome { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal CompletedIncome { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataTable ByCompany { get; set; } = new DataTable();
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataTable ByService { get; set; } = new DataTable();

        protected override void DrawContent(Graphics g)
        {
            if (CardBounds.Width < 200 || CardBounds.Height < 200)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int left = CardBounds.Left + 40;
            int inner = CardBounds.Width - 80;

            DrawCards(g, left, inner);
            DrawNotes(g, left);

            int chartTop = CardBounds.Top + 262;
            int gap = 40;
            int halfW = (inner - gap) / 2;
            int chartH = CardBounds.Bottom - 30 - chartTop;

            DrawLegend(g, left, CardBounds.Top + 232);
            DrawBars(g, new Rectangle(left, chartTop, halfW, chartH), "Companies: bookings and income", ByCompany);
            DrawBars(g, new Rectangle(left + halfW + gap, chartTop, halfW, chartH), "Services: demand and income", ByService);
        }

        void DrawCards(Graphics g, int left, int inner)
        {
            string[] labels = { "Companies", "Requests waiting", "Customers", "Total Bookings",
                                "Completed", "Emergency", "Income (all)", "Income (completed)" };
            string[] values = { Companies.ToString(), PendingRequests.ToString(), Customers.ToString(),
                                TotalBookings.ToString(), Completed.ToString(), Emergency.ToString(),
                                TotalIncome.ToString("N0"), CompletedIncome.ToString("N0") };

            Color amber = Color.FromArgb(255, 214, 102);
            Color[] colors = { Color.White, (PendingRequests > 0) ? amber : Color.White, Color.FromArgb(150, 200, 255),
                               Color.White, Color.FromArgb(160, 240, 190), Color.FromArgb(255, 170, 170),
                               Color.White, Color.White };

            int gap = 10;
            int cw = (inner - 7 * gap) / 8;
            int top = CardBounds.Top + 84;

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

        void DrawNotes(Graphics g, int left)
        {
            string line = "";

            if (ByCompany.Rows.Count > 0)
            {
                line = "Top company: " + ByCompany.Rows[0]["Name"] + " (" + ByCompany.Rows[0]["Demand"] + " bookings)";
            }

            if (ByService.Rows.Count > 0)
            {
                if (line != "")
                {
                    line = line + "      ";
                }
                line = line + "Most in demand: " + ByService.Rows[0]["Name"] + " (" + ByService.Rows[0]["Demand"] + " bookings)";
            }

            using (Font f = new Font("Segoe UI", 12, FontStyle.Bold))
            using (SolidBrush amber = new SolidBrush(Color.FromArgb(255, 214, 102)))
            {
                if (line != "")
                {
                    g.DrawString(line, f, Brushes.White, left, CardBounds.Top + 174);
                }

                if (PendingRequests > 0)
                {
                    g.DrawString(PendingRequests + " company request(s) waiting for approval. Close this page and use Accept or Reject.",
                        f, amber, left, CardBounds.Top + 198);
                }
            }
        }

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

        void DrawBars(Graphics g, Rectangle area, string title, DataTable table)
        {
            using (Font fh = new Font("Segoe UI", 13, FontStyle.Bold))
            {
                g.DrawString(title, fh, Brushes.White, area.Left, area.Top);
            }

            int n = table.Rows.Count;
            int rowsTop = area.Top + 34;
            int rowsBottom = area.Bottom;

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

                    g.DrawString(Convert.ToString(row["Name"]), fn, Brushes.White,
                        new RectangleF(area.Left, y, labelW - 10, rowH), nameFormat);

                    int dw = Math.Max(4, (int)(barMaxW * (double)d / maxDemand));
                    g.FillRectangle(demandBrush, barLeft, y + 5, dw, barH);
                    g.DrawString(d.ToString(), fv, Brushes.White,
                        new RectangleF(barLeft + dw + 6, y + 5, valueW, barH), valFormat);

                    int iw = Math.Max(4, (int)(barMaxW * (double)(inc / maxIncome)));
                    g.FillRectangle(incomeBrush, barLeft, y + 5 + barH + 2, iw, barH);
                    g.DrawString(inc.ToString("N0") + " Tk", fv, Brushes.White,
                        new RectangleF(barLeft + iw + 6, y + 5 + barH + 2, valueW, barH), valFormat);

                    g.DrawLine(line, area.Left, y + rowH - 1, area.Right, y + rowH - 1);
                }
            }
        }
    }

    // Report পেজের সাতটা সংখ্যার বাক্স আর service অনুযায়ী chart
    public class ReportBackdrop : BackdropPanel
    {
        readonly Color demandColor = Color.FromArgb(255, 214, 102);
        readonly Color incomeColor = Color.FromArgb(110, 231, 183);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Total { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Pending { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int InProgress { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Completed { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Emergency { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal TotalIncome { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal CompletedIncome { get; set; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataTable Demand { get; set; } = new DataTable();

        protected override void DrawContent(Graphics g)
        {
            if (CardBounds.Width < 200 || CardBounds.Height < 200)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            int left = CardBounds.Left + 40;
            int inner = CardBounds.Width - 80;

            DrawCards(g, left, inner);
            DrawChart(g, left, inner);
        }

        void DrawCards(Graphics g, int left, int inner)
        {
            string[] labels = { "Total Bookings", "Pending", "In Progress", "Completed", "Emergency", "Income (all)", "Income (completed)" };
            string[] values = { Total.ToString(), Pending.ToString(), InProgress.ToString(), Completed.ToString(),
                                Emergency.ToString(), TotalIncome.ToString("N0"), CompletedIncome.ToString("N0") };
            Color[] colors = { Color.White, Color.FromArgb(255, 214, 102), Color.FromArgb(150, 200, 255),
                               Color.FromArgb(160, 240, 190), Color.FromArgb(255, 170, 170), Color.White, Color.White };

            int gap = 10;
            int cw = (inner - 6 * gap) / 7;
            int top = CardBounds.Top + 84;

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

            if (Demand.Rows.Count > 0)
            {
                string text = "Most in demand: " + Demand.Rows[0]["ServiceName"] + " (" + Demand.Rows[0]["Demand"] + " bookings)";
                using (Font f = new Font("Segoe UI", 12, FontStyle.Bold))
                {
                    g.DrawString(text, f, Brushes.White, left, CardBounds.Top + 176);
                }
            }
        }

        void DrawChart(Graphics g, int left, int inner)
        {
            int chartTop = CardBounds.Top + 212;

            using (Font fh = new Font("Segoe UI", 14, FontStyle.Bold))
            using (Font fs = new Font("Segoe UI", 9))
            using (SolidBrush b1 = new SolidBrush(demandColor))
            using (SolidBrush b2 = new SolidBrush(incomeColor))
            {
                g.DrawString("Demand and income by service", fh, Brushes.White, left, chartTop);

                g.FillRectangle(b1, left, chartTop + 34, 12, 12);
                g.DrawString("Bookings (demand)", fs, Brushes.White, left + 18, chartTop + 31);
                g.FillRectangle(b2, left + 150, chartTop + 34, 12, 12);
                g.DrawString("Income (Tk)", fs, Brushes.White, left + 168, chartTop + 31);
                g.DrawString("Each bar is scaled to its own largest value.", fs, Brushes.White, left + 270, chartTop + 31);
            }

            int n = Demand.Rows.Count;
            int rowsTop = chartTop + 58;
            int rowsBottom = CardBounds.Bottom - 30;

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

            int maxDemand = 1;
            decimal maxIncome = 1;
            foreach (DataRow row in Demand.Rows)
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
                    DataRow row = Demand.Rows[i];
                    int d = Convert.ToInt32(row["Demand"]);
                    decimal inc = Convert.ToDecimal(row["Income"]);

                    int y = rowsTop + i * rowH;
                    int barH = Math.Max(8, (rowH - 12) / 2);

                    g.DrawString(Convert.ToString(row["ServiceName"]), fn, Brushes.White,
                        new RectangleF(left, y, labelW - 10, rowH), nameFormat);

                    int dw = Math.Max(4, (int)(barMaxW * (double)d / maxDemand));
                    g.FillRectangle(demandBrush, barLeft, y + 5, dw, barH);
                    g.DrawString(d.ToString(), fv, Brushes.White,
                        new RectangleF(barLeft + dw + 6, y + 5, valueW, barH), valFormat);

                    int iw = Math.Max(4, (int)(barMaxW * (double)(inc / maxIncome)));
                    g.FillRectangle(incomeBrush, barLeft, y + 5 + barH + 2, iw, barH);
                    g.DrawString(inc.ToString("N0") + " Tk", fv, Brushes.White,
                        new RectangleF(barLeft + iw + 6, y + 5 + barH + 2, valueW, barH), valFormat);

                    g.DrawLine(line, left, y + rowH - 1, left + inner, y + rowH - 1);
                }
            }
        }
    }
}
