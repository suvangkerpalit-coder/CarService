using System.Drawing.Drawing2D;

namespace CarService
{
    // সব form এর একই সাজ এখানে থাকে
    static class Theme
    {
        public static Color Top = Color.FromArgb(52, 32, 120);       // gradient এর উপরের রং
        public static Color Bottom = Color.FromArgb(150, 105, 190);  // gradient এর নিচের রং
        public static Color Dark = Color.FromArgb(70, 45, 130);      // list আর table এর পেছনের রং

        public static Color Mix(Color a, Color b, float t)
        {
            int r = (int)(a.R + (b.R - a.R) * t);
            int g = (int)(a.G + (b.G - a.G) * t);
            int bl = (int)(a.B + (b.B - a.B) * t);
            return Color.FromArgb(r, g, bl);
        }

        // কার্ডের ভেতরে y উচ্চতার রং (পেছনের রঙে 22% সাদা মেশানো)
        public static Color CardAt(int y, int formHeight)
        {
            Color bg = Mix(Top, Bottom, (float)y / formHeight);
            return Mix(bg, Color.White, 0.22f);
        }

        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // পেছনের gradient আর কাচের কার্ড আঁকা
        public static void DrawBackground(Graphics g, Rectangle client, Rectangle card)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush bg = new LinearGradientBrush(client, Top, Bottom, 90f))
            {
                g.FillRectangle(bg, client);
            }

            using (GraphicsPath path = RoundRect(card, 25))
            using (SolidBrush glass = new SolidBrush(Color.FromArgb(56, 255, 255, 255)))
            using (Pen border = new Pen(Color.FromArgb(150, 255, 255, 255), 2))
            {
                g.FillPath(glass, path);
                g.DrawPath(border, path);
            }
        }

        // ঘরের নিচে সাদা দাগ
        public static void Underline(Graphics g, Control c)
        {
            using (Pen line = new Pen(Color.White, 2))
            {
                g.DrawLine(line, c.Left, c.Bottom + 5, c.Right, c.Bottom + 5);
            }
        }

        // সাদা লেখা, স্বচ্ছ পেছনের Label বানানো
        public static Label MakeLabel(string text, float size, bool bold, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            l.ForeColor = Color.White;
            l.BackColor = Color.Transparent;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            return l;
        }

        // দাগ-দেওয়া লেখার ঘর
        public static void StyleBox(TextBox t, int x, int y, int w, int formHeight)
        {
            t.BorderStyle = BorderStyle.None;
            t.Font = new Font("Segoe UI", 12);
            t.ForeColor = Color.White;
            t.BackColor = CardAt(y + 12, formHeight);
            t.SetBounds(x, y, w, 26);
        }

        // সাদা গোল বাটন
        public static void StyleWhiteButton(Button b, string text, int x, int y, int w, int h)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            b.BackColor = Color.White;
            b.ForeColor = Color.Black;
            b.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            b.Text = text;
            b.Cursor = Cursors.Hand;
            b.SetBounds(x, y, w, h);
            b.Region = new Region(RoundRect(new Rectangle(0, 0, w, h), h / 2));
        }

        // সাদা দাগের বাটন
        public static void StyleOutlineButton(Button b, string text, int x, int y, int w, int h, int formHeight)
        {
            Color c = CardAt(y + h / 2, formHeight);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = Mix(c, Color.White, 0.25f);
            b.BackColor = c;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            b.Text = text;
            b.Cursor = Cursors.Hand;
            b.SetBounds(x, y, w, h);
        }

        // table এর সাজ
        public static void StyleGrid(DataGridView d)
        {
            d.BorderStyle = BorderStyle.None;
            d.BackgroundColor = Dark;
            d.EnableHeadersVisualStyles = false;
            d.RowHeadersVisible = false;
            d.ReadOnly = true;
            d.AllowUserToAddRows = false;
            d.MultiSelect = false;
            d.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            d.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            d.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            d.GridColor = Color.FromArgb(200, 180, 230);

            d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(110, 70, 170);
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(110, 70, 170);
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            d.DefaultCellStyle.BackColor = Color.FromArgb(235, 225, 250);
            d.DefaultCellStyle.ForeColor = Color.FromArgb(40, 20, 80);
            d.DefaultCellStyle.SelectionBackColor = Color.FromArgb(150, 105, 190);
            d.DefaultCellStyle.SelectionForeColor = Color.White;
        }
    }
}