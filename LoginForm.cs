using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            txtPass.UseSystemPasswordChar = true;
            btnShow.Text = "Show";

            btnShow.Click -= btnShow_Click;
            btnShow.Click += btnShow_Click;
            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;
            btnRegister.Click -= btnRegister_Click;
            btnRegister.Click += btnRegister_Click;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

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

        // all dashboard open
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
                    "SELECT UserId, Role FROM Users WHERE Username=@u AND Password=@p",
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

            int id = (int)dt.Rows[0]["UserId"];
            string role = dt.Rows[0]["Role"].ToString();

            if (role == "Customer")
            {
                OpenForm(new CustomerForm(id));
            }
            else if (role == "Admin")
            {
                OpenForm(new AdminForm());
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