using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace CarService
{
    public partial class RegisterForm : Form
    {
        Rectangle card = new Rectangle(50, 70, 460, 580);   // মাঝের কাচের কার্ড (Customer mode)

        // Company বাছা থাকলে true
        bool CompanyMode
        {
            get { return cmbType.SelectedIndex == 1; }
        }

        public RegisterForm()
        {
            InitializeComponent();
            SetupOnce();
            DoLayout();

            // Design-এর কম্পোনেন্টগুলোর event Designer.cs-এ জুড়ে আছে।
            // এখানে শুধু code দিয়ে বানানো control গুলোর event জুড়ে দেওয়া হলো।
            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;
            cmbType.SelectedIndexChanged -= cmbType_SelectedIndexChanged;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;

            txtCompany.Click -= txtCompany_Click;
            txtCompany.Click += txtCompany_Click;
            lblCapName.Click -= lblCapName_Click;
            lblCapName.Click += lblCapName_Click;
            lblCapUser.Click -= lblCapUser_Click;
            lblCapUser.Click += lblCapUser_Click;
            lblCapPass.Click -= lblCapPass_Click;
            lblCapPass.Click += lblCapPass_Click;
            lblCapType.Click -= lblCapType_Click;
            lblCapType.Click += lblCapType_Click;
            lblCapCompany.Click -= lblCapCompany_Click;
            lblCapCompany.Click += lblCapCompany_Click;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Register";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(540, 720);
            this.ClientSize = new Size(560, 720);
            this.DoubleBuffered = true;

            // Customer / Company তালিকা
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cmbType.Items.Count == 0)
            {
                cmbType.Items.Add("Customer");
                cmbType.Items.Add("Company (needs approval)");
            }
            if (cmbType.SelectedIndex < 0)
            {
                cmbType.SelectedIndex = 0;
            }
            cmbType.FlatStyle = FlatStyle.Flat;
            cmbType.BackColor = Theme.Dark;
            cmbType.ForeColor = Color.White;
            cmbType.Font = new Font("Segoe UI", 11);

            lblNote.AutoSize = false;
            lblNote.TextAlign = ContentAlignment.MiddleCenter;

            txtPass.UseSystemPasswordChar = true;
        }

        // window এর মাপ আর বাছাই অনুযায়ী সবকিছু মাঝখানে বসানো
        void DoLayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            if (w < 200 || h < 200)
            {
                return;
            }

            // Company বাছলে কার্ড লম্বা হয়
            int cardH = CompanyMode ? 660 : 580;
            card = new Rectangle((w - 460) / 2, (h - cardH) / 2, 460, cardH);
            backdrop.CardBounds = card;
            backdrop.TitleBounds = new Rectangle(card.Left, card.Top + 20, card.Width, 56);
            backdrop.Invalidate();
            int x = card.Left + 50;
            int boxW = card.Width - 100;
            int top = card.Top;

            lblNote.SetBounds(card.Left, top + 78, card.Width, 24);

            lblCapName.Location = new Point(x, top + 120);
            Theme.StyleBox(txtName, x, top + 148, boxW, h);

            lblCapUser.Location = new Point(x, top + 200);
            Theme.StyleBox(txtUser, x, top + 228, boxW, h);

            lblCapPass.Location = new Point(x, top + 280);
            Theme.StyleBox(txtPass, x, top + 308, boxW, h);

            lblCapType.Location = new Point(x, top + 360);
            cmbType.SetBounds(x, top + 388, boxW, 30);

            int buttonY;
            if (CompanyMode)
            {
                lblCapCompany.Visible = true;
                txtCompany.Visible = true;
                lblCapCompany.Location = new Point(x, top + 440);
                Theme.StyleBox(txtCompany, x, top + 468, boxW, h);
                buttonY = top + 530;
            }
            else
            {
                lblCapCompany.Visible = false;
                txtCompany.Visible = false;
                buttonY = top + 450;
            }

            Theme.StyleWhiteButton(btnSave, "Register", x, buttonY, boxW, 44);
            Theme.StyleOutlineButton(btnBack, "Back to Login", x, buttonY + 58, boxW, 40, h);
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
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
            if (CompanyMode)
            {
                Theme.Underline(g, txtCompany);
            }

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

        private void txtName_Click(object? sender, EventArgs e) => txtName.SelectAll();
        private void txtUser_Click(object? sender, EventArgs e) => txtUser.SelectAll();
        private void txtPass_Click(object? sender, EventArgs e) => txtPass.SelectAll();
        private void txtCompany_Click(object? sender, EventArgs e) => txtCompany.SelectAll();
        private void lblCapName_Click(object? sender, EventArgs e) => txtName.Focus();
        private void lblCapUser_Click(object? sender, EventArgs e) => txtUser.Focus();
        private void lblCapPass_Click(object? sender, EventArgs e) => txtPass.Focus();
        private void lblCapType_Click(object? sender, EventArgs e) => cmbType.Focus();
        private void lblCapCompany_Click(object? sender, EventArgs e) => txtCompany.Focus();

        // Register button
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtUser.Text == "" || txtPass.Text == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            if (CompanyMode && txtCompany.Text == "")
            {
                MessageBox.Show("Enter the company name");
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

                if (CompanyMode)
                {
                    // Company: Admin হিসেবে, কিন্তু Pending অবস্থায়
                    DB.Run(
                        "INSERT INTO Users(Name, Username, Password, Role, CompanyName, Status) " +
                        "VALUES(@n, @u, @p, 'Admin', @c, 'Pending')",
                        new SqlParameter("@n", txtName.Text),
                        new SqlParameter("@u", txtUser.Text),
                        new SqlParameter("@p", txtPass.Text),
                        new SqlParameter("@c", txtCompany.Text));

                    MessageBox.Show("Request sent. You can log in after the Super Admin approves your company.");
                }
                else
                {
                    // Customer: সাথে সাথে চালু
                    DB.Run(
                        "INSERT INTO Users(Name, Username, Password, Role, Status) " +
                        "VALUES(@n, @u, @p, 'Customer', 'Approved')",
                        new SqlParameter("@n", txtName.Text),
                        new SqlParameter("@u", txtUser.Text),
                        new SqlParameter("@p", txtPass.Text));

                    MessageBox.Show("Registration successful. Now you can login.");
                }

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

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblCapName_Click_1(object sender, EventArgs e)
        {

        }

        private void lblCapPass_Click_1(object sender, EventArgs e)
        {

        }

        private void cmbType_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}