using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            txtPass.UseSystemPasswordChar = true;

            // Role বাছাইয়ের তালিকা
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Customer");
            cmbRole.Items.Add("Admin");
            cmbRole.SelectedIndex = 0;   // শুরুতে Customer বাছা থাকবে

            btnSave.Click -= btnSave_Click;
            btnSave.Click += btnSave_Click;
        }

        // Design থেকে ভুলে জুড়ে যাওয়া Load event (কিছু করে না)
        private void RegisterForm_Load(object sender, EventArgs e)
        {
        }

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
    }
}