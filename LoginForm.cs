using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.IO;

namespace CarService
{
    public partial class LoginForm : Form
    {
        Rectangle card = new Rectangle(280, 25, 340, 490);   // মাঝের কাচের কার্ড
        string rememberFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CarService_remember.txt");

        // পেছনের gradient এর উপরের আর নিচের রং
        Color bgTop = Color.FromArgb(52, 32, 120);
        Color bgBottom = Color.FromArgb(150, 105, 190);

        public LoginForm()
        {
            InitializeComponent();
            ApplyStyle();

            // আগে Remember Me দেওয়া থাকলে username ফিরিয়ে আনো
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && File.Exists(rememberFile))
            {
                txtUser.Text = File.ReadAllText(rememberFile);
                chkRemember.Checked = true;
            }

            // Design-এর কম্পোনেন্টগুলোর event Designer.cs-এ জুড়ে আছে।
            // এখানে শুধু code দিয়ে বানানো control গুলোর event জুড়ে দেওয়া হলো।
            lnkForgot.Click -= lnkForgot_Click;
            lnkForgot.Click += lnkForgot_Click;
            lblNoAccount.Click -= lblNoAccount_Click;
            lblNoAccount.Click += lblNoAccount_Click;
            chkRemember.CheckedChanged -= chkRemember_CheckedChanged;
            chkRemember.CheckedChanged += chkRemember_CheckedChanged;
        }

        Color Mix(Color a, Color b, float t)
        {
            int r = (int)(a.R + (b.R - a.R) * t);
            int g = (int)(a.G + (b.G - a.G) * t);
            int bl = (int)(a.B + (b.B - a.B) * t);
            return Color.FromArgb(r, g, bl);
        }

        Color BgAt(int y) => Mix(bgTop, bgBottom, (float)y / ClientSize.Height);
        Color CardAt(int y) => Mix(BgAt(y), Color.White, 0.22f);

        void StyleBox(TextBox t, int x, int y, int w, Font f)
        {
            t.BorderStyle = BorderStyle.None;
            t.Font = f;
            t.ForeColor = Color.White;
            t.BackColor = CardAt(y + 12);
            t.SetBounds(x, y, w, 26);
        }

        void StyleLink(Button b, string text, int x, int y, int w, int h)
        {
            Color c = CardAt(y + h / 2);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = c;
            b.FlatAppearance.MouseDownBackColor = c;
            b.BackColor = c;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            b.Text = text;
            b.Cursor = Cursors.Hand;
            b.SetBounds(x, y, w, h);
        }

        GraphicsPath RoundRect(Rectangle r, int radius)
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

        void ApplyStyle()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Login";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(900, 540);
            this.DoubleBuffered = true;

            card = new Rectangle(280, 25, 340, 490);
            backdrop.CardBounds = card;
            backdrop.Invalidate();
            int left = card.Left + 30;
            int width = card.Width - 60;
            Font font = new Font("Segoe UI", 12);

            lblTitle.Text = "Login";
            lblTitle.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.SetBounds(card.Left, card.Top + 25, card.Width, 60);

            StyleBox(txtUser, left, card.Top + 125, width, font);
            txtUser.PlaceholderText = "Username";

            StyleBox(txtPass, left, card.Top + 210, width - 70, font);
            txtPass.PlaceholderText = "Password";
            txtPass.UseSystemPasswordChar = true;

            StyleLink(btnShow, "Show", left + width - 64, card.Top + 207, 64, 28);

            chkRemember.Text = "Remember Me";
            chkRemember.ForeColor = Color.White;
            chkRemember.BackColor = Color.Transparent;
            chkRemember.Font = new Font("Segoe UI", 9);
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(left, card.Top + 272);

            lnkForgot.Text = "Forget Password";
            lnkForgot.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lnkForgot.ForeColor = Color.White;
            lnkForgot.BackColor = Color.Transparent;
            lnkForgot.Cursor = Cursors.Hand;
            lnkForgot.AutoSize = true;
            lnkForgot.Location = new Point(left + width - lnkForgot.PreferredWidth, card.Top + 274);

            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnLogin.BackColor = Color.White;
            btnLogin.ForeColor = Color.Black;
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.Text = "Log in";
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.SetBounds(left, card.Top + 325, width, 42);
            btnLogin.Region = new Region(RoundRect(new Rectangle(0, 0, btnLogin.Width, btnLogin.Height), 21));

            lblNoAccount.Text = "Don't have an account";
            lblNoAccount.Font = new Font("Segoe UI", 9);
            lblNoAccount.ForeColor = Color.White;
            lblNoAccount.BackColor = Color.Transparent;
            lblNoAccount.AutoSize = true;
            int groupWidth = lblNoAccount.PreferredWidth + 80;
            int startX = card.Left + (card.Width - groupWidth) / 2;
            lblNoAccount.Location = new Point(startX, card.Top + 396);

            StyleLink(btnRegister, "Register", startX + lblNoAccount.PreferredWidth, card.Top + 391, 80, 28);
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

        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush bg = new LinearGradientBrush(ClientRectangle, bgTop, bgBottom, 90f))
            {
                g.FillRectangle(bg, ClientRectangle);
            }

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

            using (GraphicsPath path = RoundRect(card, 25))
            using (SolidBrush glass = new SolidBrush(Color.FromArgb(56, 255, 255, 255)))
            using (Pen border = new Pen(Color.FromArgb(150, 255, 255, 255), 2))
            {
                g.FillPath(glass, path);
                g.DrawPath(border, path);
            }

            using (Pen line = new Pen(Color.White, 2))
            {
                g.DrawLine(line, card.Left + 30, txtUser.Bottom + 5, card.Right - 30, txtUser.Bottom + 5);
                g.DrawLine(line, card.Left + 30, txtPass.Bottom + 5, card.Right - 30, txtPass.Bottom + 5);
            }
        }

        private void txtUser_Click(object? sender, EventArgs e) => txtUser.SelectAll();
        private void txtPass_Click(object? sender, EventArgs e) => txtPass.SelectAll();
        private void lblNoAccount_Click(object? sender, EventArgs e) => btnRegister.PerformClick();

        private void chkRemember_CheckedChanged(object? sender, EventArgs e)
        {
            if (chkRemember.Checked && txtUser.Text != "")
            {
                File.WriteAllText(rememberFile, txtUser.Text);
            }
            else if (!chkRemember.Checked && File.Exists(rememberFile))
            {
                File.Delete(rememberFile);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (txtPass.UseSystemPasswordChar)
            {
                txtPass.UseSystemPasswordChar = false;
                btnShow.Text = "Hide";
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
                btnShow.Text = "Show";
            }
        }

        private void lnkForgot_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact the Admin to reset your password.");
        }

        void OpenForm(Form f)
        {
            this.Hide();
            f.ShowDialog();
            txtPass.Clear();
            this.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "" || txtPass.Text == "")
            {
                MessageBox.Show("Enter username and password");
                return;
            }

            DataTable dt;
            try
            {
                dt = DB.GetData(
                    "SELECT UserId, Role, Status FROM Users WHERE Username=@u AND Password=@p",
                    new SqlParameter("@u", txtUser.Text),
                    new SqlParameter("@p", txtPass.Text));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return;
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Wrong username or password");
                return;
            }

            string status = dt.Rows[0]["Status"].ToString();
            if (status == "Pending")
            {
                MessageBox.Show("Your company request is waiting for the Super Admin's approval.");
                return;
            }
            if (status == "Rejected")
            {
                MessageBox.Show("Your company request was rejected.");
                return;
            }

            if (chkRemember.Checked)
            {
                File.WriteAllText(rememberFile, txtUser.Text);
            }
            else if (File.Exists(rememberFile))
            {
                File.Delete(rememberFile);
            }

            int id = (int)dt.Rows[0]["UserId"];
            string role = dt.Rows[0]["Role"].ToString();

            if (role == "Customer")
            {
                OpenForm(new CustomerForm(id));
            }
            else if (role == "Admin")
            {
                OpenForm(new AdminForm(id));
            }
            else if (role == "SuperAdmin")
            {
                OpenForm(new SuperAdminForm());
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm f = new RegisterForm();
            f.ShowDialog();
        }
    }
}