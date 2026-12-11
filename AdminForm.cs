using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            // Status এর তালিকা
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("In Progress");
            cmbStatus.Items.Add("Completed");
            cmbStatus.SelectedIndex = 0;

            // table এর সেটিং
            dgvData.ReadOnly = true;
            dgvData.AllowUserToAddRows = false;
            dgvData.MultiSelect = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // event গুলো জুড়ে দেওয়া
            this.Load -= AdminForm_Load;
            this.Load += AdminForm_Load;
            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnAddService.Click -= btnAddService_Click;
            btnAddService.Click += btnAddService_Click;
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        // সব customer এর booking (একটা booking এর সব service এক লাইনে)
        void LoadBookings()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT b.BookingId, u.Name AS Customer, " +
                "(SELECT STRING_AGG(s.ServiceName, ', ') FROM BookingItems i " +
                " JOIN Services s ON i.ServiceId = s.ServiceId WHERE i.BookingId = b.BookingId) AS Services, " +
                "CASE WHEN b.IsEmergency = 1 THEN 'EMERGENCY' ELSE 'Normal' END AS Priority, " +
                "(SELECT ISNULL(SUM(i.Price), 0) FROM BookingItems i WHERE i.BookingId = b.BookingId) + b.ExtraCharge AS Total, " +
                "b.CarNo, b.BookingDate, b.Status " +
                "FROM Bookings b JOIN Users u ON b.CustomerId = u.UserId " +
                "ORDER BY b.IsEmergency DESC, b.BookingId DESC");
        }

        // Form খোলার সময়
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

        // Design থেকে ভুলে জুড়ে যাওয়া label এর click (কিছু করে না)
        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}