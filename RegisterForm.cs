using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace CarService
{
    public partial class RegisterForm : Form
    {
        Rectangle card;           // মাঝের কাচের কার্ড
        Label lblCapName;         // ঘরের উপরের নাম গুলো
        Label lblCapUser;
        Label lblCapPass;
        Label lblCapRole;
        Button btnBack = new Button();   // Back to Login বাটন (code দিয়ে বানানো)

        public RegisterForm()
        {
            InitializeComponent();
            SetupOnce();
            DoLayout();

            // event গুলো জুড়ে দেওয়া
            this.Paint -= RegisterForm_Paint;
            this.Paint += RegisterForm_Paint;
            this.Resize -= RegisterForm_Resize;
            this.Resize += RegisterForm_Resize;
            btnSave.Click -= btnSave_Click;
            btnSave.Click += btnSave_Click;
            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Register";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(540, 660);
            this.ClientSize = new Size(560, 640);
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
            lblCapName = Theme.MakeLabel("Full Name", 12, true, 0, 0);
            lblCapUser = Theme.MakeLabel("Username", 12, true, 0, 0);
            lblCapPass = Theme.MakeLabel("Password", 12, true, 0, 0);
            lblCapRole = Theme.MakeLabel("Register As", 12, true, 0, 0);
            this.Controls.Add(lblCapName);
            this.Controls.Add(lblCapUser);
            this.Controls.Add(lblCapPass);
            this.Controls.Add(lblCapRole);
            this.Controls.Add(btnBack);

            txtPass.UseSystemPasswordChar = true;

            // Role বাছাইয়ের তালিকা
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Customer");
            cmbRole.Items.Add("Admin");
            cmbRole.SelectedIndex = 0;

            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.BackColor = Theme.Dark;
            cmbRole.ForeColor = Color.White;
            cmbRole.Font = new Font("Segoe UI", 11);
        }

        // window এর মাপ অনুযায়ী সবকিছু মাঝখানে বসানো
        void DoLayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            if (w < 200 || h < 200)
            {
                return;
            }

            // কার্ড সবসময় window এর ঠিক মাঝে
            card = new Rectangle((w - 460) / 2, (h - 560) / 2, 460, 560);
            int x = card.Left + 50;
            int boxW = card.Width - 100;
            int top = card.Top;

            // নাম
            lblCapName.Location = new Point(x, top + 100);
            Theme.StyleBox(txtName, x, top + 128, boxW, h);

            // Username
            lblCapUser.Location = new Point(x, top + 180);
            Theme.StyleBox(txtUser, x, top + 208, boxW, h);

            // Password
            lblCapPass.Location = new Point(x, top + 260);
            Theme.StyleBox(txtPass, x, top + 288, boxW, h);

            // Register As
            lblCapRole.Location = new Point(x, top + 340);
            cmbRole.SetBounds(x, top + 368, boxW, 30);

            // বাটন দুটো
            Theme.StyleWhiteButton(btnSave, "Register", x, top + 430, boxW, 44);
            Theme.StyleOutlineButton(btnBack, "Back to Login", x, top + 490, boxW, 40, h);
        }

        private void RegisterForm_Resize(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
        }

        // পেছনের gradient, কার্ড, দাগ আর উপরের নাম আঁকা
        private void RegisterForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Theme.DrawBackground(g, ClientRectangle, card);
            Theme.Underline(g, txtName);
            Theme.Underline(g, txtUser);
            Theme.Underline(g, txtPass);

            // উপরের নাম: বড়, মোটা, নিচে গাঢ় ছায়া
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (Font f = new Font("Segoe UI", 24, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(150, 25, 10, 70)))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                RectangleF r = new RectangleF(card.Left, card.Top + 20, card.Width, 56);
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString("Create Account", f, shadow, rs, sf);
                g.DrawString("Create Account", f, Brushes.White, r, sf);
            }
        }

        // Register button
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtUser.Text == "" || txtPass.Text == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            try
            {
                DataTable dt = DB.GetData(
                    "SELECT UserId FROM Users WHERE Username=@u",
                    new SqlParameter("@u", txtUser.Text));

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Username already exists");
                    return;
                }

                DB.Run(
                    "INSERT INTO Users(Name, Username, Password, Role) VALUES(@n, @u, @p, @r)",
                    new SqlParameter("@n", txtName.Text),
                    new SqlParameter("@u", txtUser.Text),
                    new SqlParameter("@p", txtPass.Text),
                    new SqlParameter("@r", cmbRole.Text));

                MessageBox.Show("Registration successful as " + cmbRole.Text + ". Now you can login.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Back to Login button
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Design থেকে ভুলে জুড়ে যাওয়া Load event (কিছু করে না)
        private void RegisterForm_Load(object sender, EventArgs e)
        {
        }
    }
}