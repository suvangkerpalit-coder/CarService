using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace CarService
{
    public partial class SuperAdminForm : Form
    {
        Rectangle card;         // মাঝের কাচের কার্ড
        Label lblUsers;         // "All Users" লেখা
        Label lblCapName;       // ঘরের উপরের নাম তিনটা
        Label lblCapUser;
        Label lblCapPass;

        public SuperAdminForm()
        {
            InitializeComponent();
            SetupOnce();
            DoLayout();

            // event গুলো জুড়ে দেওয়া
            this.Paint -= SuperAdminForm_Paint;
            this.Paint += SuperAdminForm_Paint;
            this.Resize -= SuperAdminForm_Resize;
            this.Resize += SuperAdminForm_Resize;
            this.Load -= SuperAdminForm_Load;
            this.Load += SuperAdminForm_Load;
            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "SuperAdmin Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(900, 560);
            this.ClientSize = new Size(1000, 640);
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
            this.Controls.Add(lblCapName);
            this.Controls.Add(lblCapUser);
            this.Controls.Add(lblCapPass);

            lblUsers = Theme.MakeLabel("All Users", 14, true, 0, 0);
            this.Controls.Add(lblUsers);

            txtPass.UseSystemPasswordChar = true;

            Theme.StyleGrid(dgvData);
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

            // তিনটা ঘর পাশাপাশি, সমান মাপে
            int gap = 40;
            int boxW = (inner - 2 * gap) / 3;
            int x1 = left;
            int x2 = left + boxW + gap;
            int x3 = left + 2 * (boxW + gap);

            // উপরে নাম, তার নিচে ঘর
            int capY = card.Top + 85;
            lblCapName.Location = new Point(x1, capY);
            lblCapUser.Location = new Point(x2, capY);
            lblCapPass.Location = new Point(x3, capY);

            int y = card.Top + 115;
            Theme.StyleBox(txtName, x1, y, boxW, h);
            Theme.StyleBox(txtUser, x2, y, boxW, h);
            Theme.StyleBox(txtPass, x3, y, boxW, h);

            // তিনটা বাটন
            int by = card.Top + 172;
            Theme.StyleWhiteButton(btnAdd, "Add Admin", left, by, 200, 42);
            Theme.StyleOutlineButton(btnDelete, "Delete Admin", left + 220, by, 200, 42, h);
            Theme.StyleOutlineButton(btnLogout, "Logout", left + 440, by, 200, 42, h);

            // নিচে পুরো জায়গা জুড়ে table
            lblUsers.Location = new Point(left, card.Top + 232);
            dgvData.SetBounds(left, card.Top + 268, inner, card.Height - 298);
        }

        private void SuperAdminForm_Resize(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
        }

        // পেছনের gradient, কার্ড, দাগ আর উপরের নাম আঁকা
        private void SuperAdminForm_Paint(object sender, PaintEventArgs e)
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

                RectangleF r = new RectangleF(card.Left, card.Top + 12, card.Width, 56);
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString("SuperAdmin Dashboard", f, shadow, rs, sf);
                g.DrawString("SuperAdmin Dashboard", f, Brushes.White, r, sf);
            }
        }

        // সব user এর তালিকা (password দেখানো হয় না)
        void LoadUsers()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT UserId, Name, Username, Role FROM Users ORDER BY Role, UserId");
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        // Add Admin button
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtUser.Text == "" || txtPass.Text == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            DataTable dt = DB.GetData(
                "SELECT UserId FROM Users WHERE Username=@u",
                new SqlParameter("@u", txtUser.Text));

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Username already exists");
                return;
            }

            DB.Run(
                "INSERT INTO Users(Name, Username, Password, Role) VALUES(@n, @u, @p, 'Admin')",
                new SqlParameter("@n", txtName.Text),
                new SqlParameter("@u", txtUser.Text),
                new SqlParameter("@p", txtPass.Text));

            MessageBox.Show("Admin added");
            txtName.Clear();
            txtUser.Clear();
            txtPass.Clear();
            LoadUsers();
        }

        // Delete Admin button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Select a user first");
                return;
            }

            string role = dgvData.CurrentRow.Cells["Role"].Value.ToString();
            if (role != "Admin")
            {
                MessageBox.Show("Only an Admin can be deleted here");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this admin?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            int userId = (int)dgvData.CurrentRow.Cells["UserId"].Value;

            DB.Run(
                "DELETE FROM Users WHERE UserId=@id AND Role='Admin'",
                new SqlParameter("@id", userId));

            MessageBox.Show("Admin deleted");
            LoadUsers();
        }

        // Logout button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Design থেকে ভুলে জুড়ে যাওয়া event (কিছু করে না)
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}