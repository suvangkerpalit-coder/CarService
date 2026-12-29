namespace CarService
{
    partial class RegisterForm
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
            lblNote = new Label();
            lblCapName = new Label();
            txtName = new TextBox();
            lblCapUser = new Label();
            txtUser = new TextBox();
            lblCapPass = new Label();
            txtPass = new TextBox();
            lblCapType = new Label();
            cmbType = new ComboBox();
            lblCapCompany = new Label();
            txtCompany = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            backdrop = new BackdropPanel();
            backdrop.SuspendLayout();
            SuspendLayout();
            // 
            // lblNote
            // 
            lblNote.BackColor = Color.Transparent;
            lblNote.Font = new Font("Segoe UI", 9F);
            lblNote.ForeColor = Color.White;
            lblNote.Location = new Point(44, 41);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(460, 24);
            lblNote.TabIndex = 0;
            lblNote.Text = "Companies can log in after the Super Admin approves.";
            lblNote.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCapName
            // 
            lblCapName.AutoSize = true;
            lblCapName.BackColor = Color.Transparent;
            lblCapName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapName.ForeColor = Color.White;
            lblCapName.Location = new Point(93, 100);
            lblCapName.Name = "lblCapName";
            lblCapName.Size = new Size(108, 28);
            lblCapName.TabIndex = 1;
            lblCapName.Text = "Full Name";
            lblCapName.Click += lblCapName_Click;
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(120, 99, 166);
            txtName.BorderStyle = BorderStyle.None;
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.ForeColor = Color.White;
            txtName.Location = new Point(93, 150);
            txtName.Name = "txtName";
            txtName.Size = new Size(360, 27);
            txtName.TabIndex = 2;
            txtName.TextAlign = HorizontalAlignment.Center;
            txtName.Click += txtName_Click;
            // 
            // lblCapUser
            // 
            lblCapUser.AutoSize = true;
            lblCapUser.BackColor = Color.Transparent;
            lblCapUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapUser.ForeColor = Color.White;
            lblCapUser.Location = new Point(93, 213);
            lblCapUser.Name = "lblCapUser";
            lblCapUser.Size = new Size(106, 28);
            lblCapUser.TabIndex = 3;
            lblCapUser.Text = "Username";
            lblCapUser.Click += lblCapUser_Click;
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.FromArgb(129, 105, 173);
            txtUser.BorderStyle = BorderStyle.None;
            txtUser.Font = new Font("Segoe UI", 12F);
            txtUser.ForeColor = Color.White;
            txtUser.Location = new Point(93, 253);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(360, 27);
            txtUser.TabIndex = 4;
            txtUser.Click += txtUser_Click;
            // 
            // lblCapPass
            // 
            lblCapPass.AutoSize = true;
            lblCapPass.BackColor = Color.Transparent;
            lblCapPass.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapPass.ForeColor = Color.White;
            lblCapPass.Location = new Point(93, 318);
            lblCapPass.Name = "lblCapPass";
            lblCapPass.Size = new Size(101, 28);
            lblCapPass.TabIndex = 5;
            lblCapPass.Text = "Password";
            lblCapPass.Click += lblCapPass_Click;
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.FromArgb(138, 111, 178);
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Font = new Font("Segoe UI", 12F);
            txtPass.ForeColor = Color.White;
            txtPass.Location = new Point(93, 361);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(360, 27);
            txtPass.TabIndex = 6;
            txtPass.UseSystemPasswordChar = true;
            txtPass.Click += txtPass_Click;
            // 
            // lblCapType
            // 
            lblCapType.AutoSize = true;
            lblCapType.BackColor = Color.Transparent;
            lblCapType.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapType.ForeColor = Color.White;
            lblCapType.Location = new Point(93, 415);
            lblCapType.Name = "lblCapType";
            lblCapType.Size = new Size(119, 28);
            lblCapType.TabIndex = 7;
            lblCapType.Text = "Register As";
            lblCapType.Click += lblCapType_Click;
            // 
            // cmbType
            // 
            cmbType.BackColor = Color.FromArgb(70, 45, 130);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FlatStyle = FlatStyle.Flat;
            cmbType.Font = new Font("Segoe UI", 11F);
            cmbType.ForeColor = Color.White;
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "Customer", "Company (needs approval)" });
            cmbType.Location = new Point(100, 458);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(360, 33);
            cmbType.TabIndex = 8;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            // 
            // lblCapCompany
            // 
            lblCapCompany.AutoSize = true;
            lblCapCompany.BackColor = Color.Transparent;
            lblCapCompany.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCapCompany.ForeColor = Color.White;
            lblCapCompany.Location = new Point(100, 510);
            lblCapCompany.Name = "lblCapCompany";
            lblCapCompany.Size = new Size(162, 28);
            lblCapCompany.TabIndex = 9;
            lblCapCompany.Text = "Company Name";
            lblCapCompany.Visible = false;
            lblCapCompany.Click += lblCapCompany_Click;
            // 
            // txtCompany
            // 
            txtCompany.BackColor = Color.FromArgb(154, 124, 191);
            txtCompany.BorderStyle = BorderStyle.None;
            txtCompany.Font = new Font("Segoe UI", 12F);
            txtCompany.ForeColor = Color.White;
            txtCompany.Location = new Point(100, 538);
            txtCompany.Name = "txtCompany";
            txtCompany.Size = new Size(360, 27);
            txtCompany.TabIndex = 10;
            txtCompany.Visible = false;
            txtCompany.Click += txtCompany_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(100, 638);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(360, 44);
            btnSave.TabIndex = 11;
            btnSave.Text = "Register";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(160, 128, 195);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.White;
            btnBack.FlatAppearance.BorderSize = 2;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(184, 160, 210);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(100, 578);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(360, 40);
            btnBack.TabIndex = 12;
            btnBack.Text = "Back to Login";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // backdrop
            // 
            backdrop.BackColor = Color.FromArgb(52, 32, 120);
            backdrop.BottomColor = Color.FromArgb(150, 105, 190);
            backdrop.CardBounds = new Rectangle(50, 70, 460, 580);
            backdrop.Controls.Add(btnBack);
            backdrop.Controls.Add(btnSave);
            backdrop.Controls.Add(txtCompany);
            backdrop.Controls.Add(lblCapCompany);
            backdrop.Controls.Add(cmbType);
            backdrop.Controls.Add(lblCapType);
            backdrop.Controls.Add(txtPass);
            backdrop.Controls.Add(lblCapPass);
            backdrop.Controls.Add(txtUser);
            backdrop.Controls.Add(lblCapUser);
            backdrop.Controls.Add(txtName);
            backdrop.Controls.Add(lblCapName);
            backdrop.Controls.Add(lblNote);
            backdrop.Dock = DockStyle.Fill;
            backdrop.DrawCard = true;
            backdrop.Location = new Point(0, 0);
            backdrop.Name = "backdrop";
            backdrop.Size = new Size(560, 720);
            backdrop.TabIndex = 0;
            backdrop.Title = "Create Account";
            backdrop.TitleBounds = new Rectangle(50, 90, 460, 56);
            backdrop.TitleSize = 24F;
            backdrop.TitleCentered = true;
            backdrop.TopColor = Color.FromArgb(52, 32, 120);
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(52, 32, 120);
            ClientSize = new Size(560, 720);
            Controls.Add(backdrop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(540, 720);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            Resize += RegisterForm_Resize;
            backdrop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private BackdropPanel backdrop;
        private Label lblNote;
        private Label lblCapName;
        private TextBox txtName;
        private Label lblCapUser;
        private TextBox txtUser;
        private Label lblCapPass;
        private TextBox txtPass;
        private Label lblCapType;
        private ComboBox cmbType;
        private Label lblCapCompany;
        private TextBox txtCompany;
        private Button btnSave;
        private Button btnBack;
    }
}
