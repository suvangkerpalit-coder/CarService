using System.Data;
using System.Data.SqlClient;
using System.Drawing.Text;

namespace CarService
{
    public partial class SuperAdminForm : Form
    {
        Rectangle card;                                  // মাঝের কাচের কার্ড
        Label lblReq;                                    // "Company Requests" লেখা
        Label lblUsers;                                  // "All Users" লেখা
        DataGridView dgvRequests = new DataGridView();   // অনুরোধের table (code দিয়ে বানানো)
        Button btnAccept = new Button();                 // Accept বাটন (code দিয়ে বানানো)
        Button btnReject = new Button();                 // Reject বাটন (code দিয়ে বানানো)
        Button btnOverview = new Button();               // Overview and Charts বাটন (code দিয়ে বানানো)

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
            btnAccept.Click -= btnAccept_Click;
            btnAccept.Click += btnAccept_Click;
            btnReject.Click -= btnReject_Click;
            btnReject.Click += btnReject_Click;
            btnOverview.Click -= btnOverview_Click;
            btnOverview.Click += btnOverview_Click;
            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
            dgvRequests.CellFormatting -= Grid_CellFormatting;
            dgvRequests.CellFormatting += Grid_CellFormatting;
            dgvData.CellFormatting -= Grid_CellFormatting;
            dgvData.CellFormatting += Grid_CellFormatting;
        }

        // যেসব সেটিং একবারই দিতে হয়
        void SetupOnce()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "SuperAdmin Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimumSize = new Size(900, 640);
            this.ClientSize = new Size(1000, 680);
            this.DoubleBuffered = true;

            // পুরনো Label গুলো লুকাও
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                {
                    c.Visible = false;
                }
            }

            // আগের "Add Admin" এর ঘর আর বাটন আর লাগছে না
            txtName.Visible = false;
            txtUser.Visible = false;
            txtPass.Visible = false;
            btnAdd.Visible = false;

            lblReq = Theme.MakeLabel("Company Requests (Pending or Rejected)", 14, true, 0, 0);
            lblUsers = Theme.MakeLabel("All Users and Companies", 14, true, 0, 0);
            this.Controls.Add(lblReq);
            this.Controls.Add(lblUsers);

            this.Controls.Add(dgvRequests);
            this.Controls.Add(btnAccept);
            this.Controls.Add(btnReject);
            this.Controls.Add(btnOverview);

            Theme.StyleGrid(dgvRequests);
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

            // উপরের ডানে: Overview and Charts
            Theme.StyleWhiteButton(btnOverview, "Overview and Charts", card.Right - 40 - 220, card.Top + 20, 220, 40);

            // উপরে: অনুরোধের table আর Accept / Reject
            lblReq.Location = new Point(left, card.Top + 80);
            dgvRequests.SetBounds(left, card.Top + 114, inner, 140);

            int by = card.Top + 268;
            Theme.StyleWhiteButton(btnAccept, "Accept", left, by, 170, 42);
            Theme.StyleOutlineButton(btnReject, "Reject", left + 190, by, 170, 42, h);

            // নিচে: সব user এর table, ডানে Delete আর Logout
            int ry = card.Top + 336;
            lblUsers.Location = new Point(left, ry + 8);
            Theme.StyleOutlineButton(btnDelete, "Delete Company", left + inner - 360, ry, 170, 42, h);
            Theme.StyleOutlineButton(btnLogout, "Logout", left + inner - 170, ry, 170, 42, h);

            int gridTop = ry + 58;
            dgvData.SetBounds(left, gridTop, inner, card.Bottom - 30 - gridTop);
        }

        private void SuperAdminForm_Resize(object sender, EventArgs e)
        {
            DoLayout();
            this.Invalidate();
        }

        // পেছনের gradient, কার্ড আর উপরের নাম আঁকা
        private void SuperAdminForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Theme.DrawBackground(g, ClientRectangle, card);

            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (Font f = new Font("Segoe UI", 24, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(150, 25, 10, 70)))
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                RectangleF r = new RectangleF(card.Left + 40, card.Top + 12, card.Width - 40 - 280, 56);
                RectangleF rs = new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height);

                g.DrawString("SuperAdmin Dashboard", f, shadow, rs, sf);
                g.DrawString("SuperAdmin Dashboard", f, Brushes.White, r, sf);
            }
        }

        // Status ঘরের রং: Pending কমলা, Approved সবুজ, Rejected লাল
        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView g = (DataGridView)sender;

            if (e.RowIndex < 0 || !g.Columns.Contains("Status"))
            {
                return;
            }
            if (g.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            string v = Convert.ToString(e.Value);
            if (v == "Pending")
            {
                e.CellStyle.ForeColor = Color.FromArgb(190, 100, 0);
            }
            else if (v == "Approved")
            {
                e.CellStyle.ForeColor = Color.FromArgb(20, 130, 50);
            }
            else if (v == "Rejected")
            {
                e.CellStyle.ForeColor = Color.FromArgb(180, 30, 30);
            }
        }

        // দুটো table-ই নতুন করে ভরা
        void LoadAll()
        {
            dgvRequests.DataSource = DB.GetData(
                "SELECT UserId, Name, Username, CompanyName, Status FROM Users " +
                "WHERE Role='Admin' AND Status <> 'Approved' ORDER BY UserId");

            dgvData.DataSource = DB.GetData(
                "SELECT UserId, Name, Username, Role, CompanyName, Status FROM Users ORDER BY Role, UserId");
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            LoadAll();
        }

        // Overview and Charts button: পুরো system এর সব হিসাব আর chart
        private void btnOverview_Click(object sender, EventArgs e)
        {
            OverviewForm f = new OverviewForm();
            f.ShowDialog();
            LoadAll();
        }

        // Accept button
        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Select a company request first");
                return;
            }

            int id = (int)dgvRequests.CurrentRow.Cells["UserId"].Value;

            DB.Run(
                "UPDATE Users SET Status='Approved' WHERE UserId=@id AND Role='Admin'",
                new SqlParameter("@id", id));

            MessageBox.Show("Company approved. It can log in now.");
            LoadAll();
        }

        // Reject button
        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Select a company request first");
                return;
            }

            int id = (int)dgvRequests.CurrentRow.Cells["UserId"].Value;

            DB.Run(
                "UPDATE Users SET Status='Rejected' WHERE UserId=@id AND Role='Admin'",
                new SqlParameter("@id", id));

            MessageBox.Show("Company request rejected.");
            LoadAll();
        }

        // Delete Company button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Select a company first");
                return;
            }

            string role = dgvData.CurrentRow.Cells["Role"].Value.ToString();
            if (role != "Admin")
            {
                MessageBox.Show("Only a company (Admin) can be deleted here");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete this company?", "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            int userId = (int)dgvData.CurrentRow.Cells["UserId"].Value;

            try
            {
                DB.Run(
                    "DELETE FROM Users WHERE UserId=@id AND Role='Admin'",
                    new SqlParameter("@id", userId));

                MessageBox.Show("Company deleted");
            }
            catch (SqlException ex)
            {
                // 547 মানে এই company র service বা booking আছে
                if (ex.Number == 547)
                {
                    MessageBox.Show("This company has services or bookings, so it cannot be deleted. Use Reject to block it instead.");
                }
                else
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            LoadAll();
        }

        // Logout button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Design থেকে জুড়ে থাকা পুরনো event গুলো (কিছু করে না)
        private void btnAdd_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}