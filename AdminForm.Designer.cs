namespace CarService
{
    partial class AdminForm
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
            cmbStatus = new ComboBox();
            label2 = new Label();
            dgvData = new DataGridView();
            btnUpdate = new Button();
            label3 = new Label();
            txtPrice = new TextBox();
            txtService = new TextBox();
            label4 = new Label();
            btnAddService = new Button();
            btnLogout = new Button();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(-2, 311);
            label1.Name = "label1";
            label1.Size = new Size(131, 28);
            label1.TabIndex = 0;
            label1.Text = "All Bookings";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(186, 83);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 79);
            label2.Name = "label2";
            label2.Size = new Size(147, 28);
            label2.TabIndex = 2;
            label2.Text = "Change Status";
            label2.Click += label2_Click;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(-2, 341);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(803, 110);
            dgvData.TabIndex = 3;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(120, 279);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update Status";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 215);
            label3.Name = "label3";
            label3.Size = new Size(59, 28);
            label3.TabIndex = 5;
            label3.Text = "Price";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(186, 208);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(151, 27);
            txtPrice.TabIndex = 6;
            // 
            // txtService
            // 
            txtService.Location = new Point(186, 140);
            txtService.Name = "txtService";
            txtService.Size = new Size(151, 27);
            txtService.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 143);
            label4.Name = "label4";
            label4.Size = new Size(143, 28);
            label4.TabIndex = 8;
            label4.Text = "Service Name";
            // 
            // btnAddService
            // 
            btnAddService.Location = new Point(324, 279);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(94, 29);
            btnAddService.TabIndex = 9;
            btnAddService.Text = "Add Service";
            btnAddService.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(549, 279);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout ";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(283, 9);
            label5.Name = "label5";
            label5.Size = new Size(257, 54);
            label5.TabIndex = 11;
            label5.Text = "Admin From";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 128, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(btnLogout);
            Controls.Add(btnAddService);
            Controls.Add(label4);
            Controls.Add(txtService);
            Controls.Add(txtPrice);
            Controls.Add(label3);
            Controls.Add(btnUpdate);
            Controls.Add(dgvData);
            Controls.Add(label2);
            Controls.Add(cmbStatus);
            Controls.Add(label1);
            Name = "AdminForm";
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbStatus;
        private Label label2;
        private DataGridView dgvData;
        private Button btnUpdate;
        private Label label3;
        private TextBox txtPrice;
        private TextBox txtService;
        private Label label4;
        private Button btnAddService;
        private Button btnLogout;
        private Label label5;
    }
}