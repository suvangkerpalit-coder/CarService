namespace CarService
{
    partial class CustomerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtCarNo = new TextBox();
            btnBook = new Button();
            btnLogout = new Button();
            label3 = new Label();
            dgvData = new DataGridView();
            label4 = new Label();
            chkEmergency = new CheckBox();
            lblTotal = new Label();
            clbServices = new CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 64);
            label1.Name = "label1";
            label1.Size = new Size(144, 28);
            label1.TabIndex = 0;
            label1.Text = "Select Service";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(416, 64);
            label2.Name = "label2";
            label2.Size = new Size(126, 28);
            label2.TabIndex = 1;
            label2.Text = "Car Number";
            label2.Click += label2_Click;
            // 
            // txtCarNo
            // 
            txtCarNo.Location = new Point(565, 68);
            txtCarNo.Name = "txtCarNo";
            txtCarNo.Size = new Size(223, 27);
            txtCarNo.TabIndex = 3;
            // 
            // btnBook
            // 
            btnBook.Location = new Point(171, 206);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(112, 29);
            btnBook.TabIndex = 4;
            btnBook.Text = "Book Service";
            btnBook.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(289, 207);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 29);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 226);
            label3.Name = "label3";
            label3.Size = new Size(135, 28);
            label3.TabIndex = 6;
            label3.Text = "My Bookings";
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(1, 266);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(800, 188);
            dgvData.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(207, 9);
            label4.Name = "label4";
            label4.Size = new Size(314, 54);
            label4.TabIndex = 8;
            label4.Text = "Customer Form";
            // 
            // chkEmergency
            // 
            chkEmergency.AutoSize = true;
            chkEmergency.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkEmergency.Location = new Point(416, 107);
            chkEmergency.Name = "chkEmergency";
            chkEmergency.Size = new Size(138, 32);
            chkEmergency.TabIndex = 9;
            chkEmergency.Text = "Emergency";
            chkEmergency.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(493, 203);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(111, 28);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Total: 0 Tk";
            // 
            // clbServices
            // 
            clbServices.FormattingEnabled = true;
            clbServices.Location = new Point(171, 64);
            clbServices.Name = "clbServices";
            clbServices.Size = new Size(228, 136);
            clbServices.TabIndex = 11;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 128, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(clbServices);
            Controls.Add(lblTotal);
            Controls.Add(chkEmergency);
            Controls.Add(label4);
            Controls.Add(dgvData);
            Controls.Add(label3);
            Controls.Add(btnLogout);
            Controls.Add(btnBook);
            Controls.Add(txtCarNo);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CustomerForm";
            Text = "CustomerForm";
            Load += CustomerForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtCarNo;
        private Button btnBook;
        private Button btnLogout;
        private Label label3;
        private DataGridView dgvData;
        private Label label4;
        private CheckBox chkEmergency;
        private Label lblTotal;
        private CheckedListBox clbServices;
    }
}