using System.Data;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.IO;

namespace CarService
{
    public partial class LoginForm : Form
    {
        // code দিয়ে বানানো নতুন control
        Label lblTitle = new Label();
        Label lblNoAccount = new Label();
        Label lnkForgot = new Label();
        CheckBox chkRemember = new CheckBox();

        Rectangle card;   // মাঝের কাচের কার্ড
        string rememberFile = Path.Combine(Application.StartupPath, "remember.txt");

        // পেছনের gradient এর উপরের আর নিচের রং
        Color bgTop = Color.FromArgb(52, 32, 120);
        Color bgBottom = Color.FromArgb(150, 105, 190);

        public LoginForm()
        {
            InitializeComponent();
            ApplyStyle();

            // আগে Remember Me দেওয়া থাকলে username ফিরিয়ে আনো
            if (File.Exists(rememberFile))
            {
                txtUser.Text = File.ReadAllText(rememberFile);
                chkRemember.Checked = true;
            }

            // event গুলো জুড়ে দেওয়া
            this.Paint -= LoginForm_Paint;
            this.Paint += LoginForm_Paint;
            btnShow.Click -= btnShow_Click;
            btnShow.Click += btnShow_Click;
            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;
            btnRegister.Click -= btnRegister_Click;
            btnRegister.Click += btnRegister_Click;
            lnkForgot.Click -= lnkForgot_Click;
            lnkForgot.Click += lnkForgot_Click;
        }

        // ---------- রং হিসাব ----------

        Color Mix(Color a, Color b, float t)
        {
            int r = (int)(a.R + (b.R - a.R) * t);
            int g = (int)(a.G + (b.G - a.G) * t);
            int bl = (int)(a.B + (b.B - a.B) * t);
            return Color.FromArgb(r, g, bl);
        }

        // পেছনের gradient এ y উচ্চতার রং
        Color BgAt(int y)
        {
            return Mix(bgTop, bgBottom, (float)y / ClientSize.Height);
        }

        // কার্ডের ভেতরে y উচ্চতার রং (পেছনের রঙে 22% সাদা মেশানো)
        Color CardAt(int y)
        {
            return Mix(BgAt(y), Color.White, 0.22f);
        }

        // ---------- সাজানো ----------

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

            // পুরনো Label গুলো লুকিয়ে ফেলো
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                {
                    c.Visible = false;
                }
            }

            card = new Rectangle(280, 25, 340, 490);
            int left = card.Left + 30;
            int width = card.Width - 60;
            Font font = new Font("Segoe UI", 12);

            // "Login" লেখা
            lblTitle.Text = "Login";
            lblTitle.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.SetBounds(card.Left, card.Top + 25, card.Width, 60);
            this.Controls.Add(lblTitle);

            // Username আর Password ঘর
            StyleBox(txtUser, left, card.Top + 125, width, font);
            txtUser.PlaceholderText = "Username";

            StyleBox(txtPass, left, card.Top + 210, width - 70, font);
            txtPass.PlaceholderText = "Password";
            txtPass.UseSystemPasswordChar = true;

            StyleLink(btnShow, "Show", left + width - 64, card.Top + 207, 64, 28);

            // Remember Me আর Forget Password
            chkRemember.Text = "Remember Me";
            chkRemember.ForeColor = Color.White;
            chkRemember.BackColor = Color.Transparent;
            chkRemember.Font = new Font("Segoe UI", 9);
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(left, card.Top + 272);
            this.Controls.Add(chkRemember);

            lnkForgot.Text = "Forget Password";
            lnkForgot.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lnkForgot.ForeColor = Color.White;
            lnkForgot.BackColor = Color.Transparent;
            lnkForgot.Cursor = Cursors.Hand;
            lnkForgot.AutoSize = true;
            lnkForgot.Location = new Point(left + width - lnkForgot.PreferredWidth, card.Top + 274);
            this.Controls.Add(lnkForgot);

            // সাদা গোল Log in বাটন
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

            // "Don't have an account  Register"
            lblNoAccount.Text = "Don't have an account";
            lblNoAccount.Font = new Font("Segoe UI", 9);
            lblNoAccount.ForeColor = Color.White;
            lblNoAccount.BackColor = Color.Transparent;
            lblNoAccount.AutoSize = true;
            int groupWidth = lblNoAccount.PreferredWidth + 80;
            int startX = card.Left + (card.Width - groupWidth) / 2;
            lblNoAccount.Location = new Point(startX, card.Top + 396);
            this.Controls.Add(lblNoAccount);

            StyleLink(btnRegister, "Register", startX + lblNoAccount.PreferredWidth, card.Top + 391, 80, 28);
        }

        // ---------- পেছনের ছবি আঁকা ----------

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

            // 1. পেছনের gradient
            using (LinearGradientBrush bg = new LinearGradientBrush(ClientRectangle, bgTop, bgBottom, 90f))
            {
                g.FillRectangle(bg, ClientRectangle);
            }

            // 2. পাহাড় (বাঁ আর ডান পাশে)
            using (SolidBrush mountain = new SolidBrush(Color.FromArgb(95, 55, 140)))
            {
                g.FillPolygon(mountain, new Point[] {
                    new Point(0, 460), new Point(0, 300), new Point(90, 220),
                    new Point(170, 330), new Point(260, 260), new Point(260, 460) });
                g.FillPolygon(mountain, new Point[] {
                    new Point(640, 460), new Point(640, 270), new Point(740, 200),
                    new Point(820, 310), new Point(900, 240), new Point(900, 460) });
            }

            // 3. বরফের মাটি
            using (SolidBrush snow = new SolidBrush(Color.FromArgb(170, 140, 205)))
            {
                g.FillRectangle(snow, 0, ClientSize.Height - 80, ClientSize.Width, 80);
            }

            // 4. গাছ
            DrawTree(g, 60, 480, 200);
            DrawTree(g, 150, 490, 220);
            DrawTree(g, 760, 490, 240);
            DrawTree(g, 840, 480, 170);

            // 5. কাচের কার্ড
            using (GraphicsPath path = RoundRect(card, 25))
            using (SolidBrush glass = new SolidBrush(Color.FromArgb(56, 255, 255, 255)))
            using (Pen border = new Pen(Color.FromArgb(150, 255, 255, 255), 2))
            {
                g.FillPath(glass, path);
                g.DrawPath(border, path);
            }

            // 6. ঘরের নিচের সাদা দাগ
            using (Pen line = new Pen(Color.White, 2))
            {
                g.DrawLine(line, card.Left + 30, txtUser.Bottom + 5, card.Right - 30, txtUser.Bottom + 5);
                g.DrawLine(line, card.Left + 30, txtPass.Bottom + 5, card.Right - 30, txtPass.Bottom + 5);
            }
        }

        // ---------- কাজ ----------

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        // Show / Hide button
        private void btnShow_Click(object sender, EventArgs e)
        {
            if (txtPass.UseSystemPasswordChar == true)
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

        // Forget Password লেখায় click
        private void lnkForgot_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please contact the Admin to reset your password.");
        }

        // যেকোনো dashboard খোলার কাজ এক জায়গায়
        void OpenForm(Form f)
        {
            this.Hide();
            f.ShowDialog();
            txtPass.Clear();
            this.Show();
        }

        // Log in button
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

            // company এর অনুরোধ এখনো অনুমোদন না হলে ঢুকতে দেবে না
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

            // Remember Me: টিক থাকলে username মনে রাখো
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
                // company র id পাঠানো হচ্ছে, যাতে সে শুধু নিজের জিনিস দেখে
                OpenForm(new AdminForm(id));
            }
            else if (role == "SuperAdmin")
            {
                OpenForm(new SuperAdminForm());
            }
        }

        // Register button
        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm f = new RegisterForm();
            f.ShowDialog();
        }
    }
}