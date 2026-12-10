using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    public partial class SuperAdminForm : Form
    {
        public SuperAdminForm()
        {
            InitializeComponent();

            txtPass.UseSystemPasswordChar = true;

            // table 
            dgvData.ReadOnly = true;
            dgvData.AllowUserToAddRows = false;
            dgvData.MultiSelect = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // event add
            this.Load -= SuperAdminForm_Load;
            this.Load += SuperAdminForm_Load;
            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        // all user 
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
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}