using System.Data;
using System.Data.SqlClient;

namespace CarService
{
    public partial class CustomerForm : Form
    {
        int userId;                          // কোন customer login করেছে
        const decimal EmergencyCharge = 500; // Emergency হলে বাড়তি টাকা
        decimal servicesTotal = 0;           // টিক দেওয়া service গুলোর যোগফল

        public CustomerForm(int id)
        {
            InitializeComponent();
            userId = id;

            clbServices.CheckOnClick = true;   // একবার click করলেই টিক পড়বে
            chkEmergency.Text = "Emergency (+" + EmergencyCharge + " Tk)";
            lblTotal.Text = "Total: 0 Tk";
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
            chkEmergency.CheckedChanged -= chkEmergency_CheckedChanged;
            chkEmergency.CheckedChanged += chkEmergency_CheckedChanged;
            clbServices.ItemCheck -= clbServices_ItemCheck;
            clbServices.ItemCheck += clbServices_ItemCheck;
        }

        // মোট টাকা দেখানো
        void ShowTotal()
        {
            decimal total = servicesTotal;
            if (chkEmergency.Checked && servicesTotal > 0)
            {
                total = total + EmergencyCharge;
            }
            lblTotal.Text = "Total: " + total + " Tk";
        }

        // এই customer এর booking গুলো (service গুলো এক লাইনে)
        void LoadBookings()
        {
            dgvData.DataSource = DB.GetData(
                "SELECT b.BookingId, " +
                "(SELECT STRING_AGG(s.ServiceName, ', ') FROM BookingItems i " +
                " JOIN Services s ON i.ServiceId = s.ServiceId WHERE i.BookingId = b.BookingId) AS Services, " +
                "CASE WHEN b.IsEmergency = 1 THEN 'Yes' ELSE 'No' END AS Emergency, " +
                "b.ExtraCharge, " +
                "(SELECT ISNULL(SUM(i.Price), 0) FROM BookingItems i WHERE i.BookingId = b.BookingId) + b.ExtraCharge AS Total, " +
                "b.CarNo, b.BookingDate, b.Status " +
                "FROM Bookings b WHERE b.CustomerId=@c ORDER BY b.BookingId DESC",
                new SqlParameter("@c", userId));
        }

        // Form খোলার সময়: service গুলো list এ ভরা
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            DataTable dt = DB.GetData("SELECT ServiceId, ServiceName, Price FROM Services");

            clbServices.Items.Clear();
            foreach (DataRow r in dt.Rows)
            {
                ServiceItem s = new ServiceItem();
                s.Id = (int)r["ServiceId"];
                s.Price = (decimal)r["Price"];
                s.Text = r["ServiceName"] + " - " + r["Price"] + " Tk";
                clbServices.Items.Add(s);
            }

            LoadBookings();
        }

        // কোনো service এ টিক দিলে বা তুললে মোট টাকা নতুন করে হিসাব
        private void clbServices_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            decimal sum = 0;

            for (int i = 0; i < clbServices.Items.Count; i++)
            {
                bool isChecked = clbServices.GetItemChecked(i);

                // যেটায় এইমাত্র click হলো, তার নতুন অবস্থা ধরতে হবে
                if (i == e.Index)
                {
                    isChecked = (e.NewValue == CheckState.Checked);
                }

                if (isChecked)
                {
                    ServiceItem s = (ServiceItem)clbServices.Items[i];
                    sum = sum + s.Price;
                }
            }

            servicesTotal = sum;
            ShowTotal();
        }

        private void chkEmergency_CheckedChanged(object sender, EventArgs e)
        {
            ShowTotal();
        }

        // Book Service button
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (txtCarNo.Text == "")
            {
                MessageBox.Show("Enter car number");
                return;
            }

            if (clbServices.CheckedItems.Count == 0)
            {
                MessageBox.Show("Select at least one service");
                return;
            }

            bool emergency = chkEmergency.Checked;
            decimal extra = 0;
            if (emergency)
            {
                extra = EmergencyCharge;
            }

            try
            {
                // 1. আগে booking টা বানাও, নতুন BookingId ফেরত নাও
                DataTable dt = DB.GetData(
                    "INSERT INTO Bookings(CustomerId, CarNo, IsEmergency, ExtraCharge) VALUES(@c, @car, @e, @x); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new SqlParameter("@c", userId),
                    new SqlParameter("@car", txtCarNo.Text),
                    new SqlParameter("@e", emergency),
                    new SqlParameter("@x", extra));

                int bookingId = (int)dt.Rows[0][0];

                // 2. টিক দেওয়া প্রতিটা service আলাদা row হিসেবে রাখো
                foreach (object item in clbServices.CheckedItems)
                {
                    ServiceItem s = (ServiceItem)item;

                    DB.Run(
                        "INSERT INTO BookingItems(BookingId, ServiceId, Price) VALUES(@b, @s, @p)",
                        new SqlParameter("@b", bookingId),
                        new SqlParameter("@s", s.Id),
                        new SqlParameter("@p", s.Price));
                }

                MessageBox.Show("Booking done. " + lblTotal.Text);

                // 3. ফর্ম পরিষ্কার করো
                txtCarNo.Clear();
                chkEmergency.Checked = false;
                for (int i = 0; i < clbServices.Items.Count; i++)
                {
                    clbServices.SetItemChecked(i, false);
                }

                LoadBookings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Logout button
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Design থেকে ভুলে জুড়ে যাওয়া Load event (কিছু করে না)
        private void CustomerForm_Load_1(object sender, EventArgs e)
        {
        }

        // Design থেকে ভুলে জুড়ে যাওয়া label এর click (কিছু করে না)
        private void label2_Click(object sender, EventArgs e)
        {
        }
    }

    // list এর প্রতিটা service এর তথ্য রাখার ছোট class
    class ServiceItem
    {
        public int Id;
        public decimal Price;
        public string Text = "";

        // list এ কী লেখা দেখাবে সেটা এখানে বলা
        public override string ToString()
        {
            return Text;
        }
    }
}