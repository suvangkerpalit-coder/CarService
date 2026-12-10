using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    public partial class CustomerForm : Form
    {
        int userId;   // কোন customer login করেছে তার id

        public CustomerForm(int id)
        {
            InitializeComponent();
            userId = id;

            // control গুলোর সেটিং (code দিয়েই)
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvData.ReadOnly = true;
            dgvData.AllowUserToAddRows = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // event গুলো জুড়ে দেওয়া
            this.Load -= CustomerForm_Load;
            this.Load += CustomerForm_Load;
            btnBook.Click -= btnBook_Click;
            btnBook.Click += btnBook_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        // এই customer এর booking গুলো table এ দেখানো
        void LoadBookings()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT b.BookingId, s.ServiceName, s.Price, b.CarNo, b.BookingDate, b.Status " +
                "FROM Bookings b JOIN Services s ON b.ServiceId = s.ServiceId " +
                "WHERE b.CustomerId=@c ORDER BY b.BookingId DESC",
                new SqlParameter("@c", userId));
        }

        // Form খোলার সময়
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            cmbService.DisplayMember = "ServiceText";
            cmbService.ValueMember = "ServiceId";
            cmbService.DataSource = DB.GetData(
                "SELECT ServiceId, ServiceName + ' - ' + CAST(Price AS VARCHAR(20)) + ' Tk' AS ServiceText FROM Services");

            LoadBookings();
        }

        // Book Service button
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (txtCarNo.Text == "")
            {
                MessageBox.Show("Enter car number");
                return;
            }

            if (cmbService.SelectedValue == null)
            {
                MessageBox.Show("Select a service");
                return;
            }

            DB.Run(
                "INSERT INTO Bookings(CustomerId, ServiceId, CarNo) VALUES(@c, @s, @car)",
                new SqlParameter("@c", userId),
                new SqlParameter("@s", cmbService.SelectedValue),
                new SqlParameter("@car", txtCarNo.Text));

            MessageBox.Show("Booking done");
            txtCarNo.Clear();
            LoadBookings();
        }

        // Logout button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}