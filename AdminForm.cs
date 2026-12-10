using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            // Status list
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedIndex = 0;

            // table
            dgvData.ReadOnly = true;
            dgvData.AllowUserToAddRows = false;
            dgvData.MultiSelect = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // add event 
            this.Load -= AdminForm_Load;
            this.Load += AdminForm_Load;
            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnAddService.Click -= btnAddService_Click;
            btnAddService.Click += btnAddService_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        //customer booking table
        void LoadBookings()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT b.BookingId, u.Name AS Customer, s.ServiceName, s.Price, b.CarNo, b.BookingDate, b.Status " +
                "FROM Bookings b " +
                "JOIN Users u ON b.CustomerId = u.UserId " +
                "JOIN Services s ON b.ServiceId = s.ServiceId " +
                "ORDER BY b.BookingId DESC");
        }

        // Form open
        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadBookings();
        }

        // Update Status button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Select a booking first");
                return;
            }

            int bookingId = (int)dgvData.CurrentRow.Cells["BookingId"].Value;

            DB.Run(
                "UPDATE Bookings SET Status=@s WHERE BookingId=@id",
                new SqlParameter("@s", cmbStatus.Text),
                new SqlParameter("@id", bookingId));

            MessageBox.Show("Status updated");
            LoadBookings();
        }

        // Add Service button
        private void btnAddService_Click(object sender, EventArgs e)
        {
            decimal price;
            if (txtService.Text == "" || !decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Enter service name and a valid price");
                return;
            }

            DB.Run(
                "INSERT INTO Services(ServiceName, Price) VALUES(@n, @p)",
                new SqlParameter("@n", txtService.Text),
                new SqlParameter("@p", price));

            MessageBox.Show("Service added");
            txtService.Clear();
            txtPrice.Clear();
        }

        // Logout button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}