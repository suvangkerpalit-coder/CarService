namespace CarService
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnShow = new Button();
            chkRemember = new CheckBox();
            lnkForgot = new Label();
            btnLogin = new Button();
            lblNoAccount = new Label();
            btnRegister = new Button();
            backdrop = new LoginBackdrop();
            backdrop.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(280, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Login";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.FromArgb(119, 97, 166);
            txtUser.BorderStyle = BorderStyle.None;
            txtUser.Font = new Font("Segoe UI", 12F);
            txtUser.ForeColor = Color.White;
            txtUser.Location = new Point(310, 150);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Username";
            txtUser.Size = new Size(280, 26);
            txtUser.TabIndex = 1;
            txtUser.Click += txtUser_Click;
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.FromArgb(130, 106, 174);
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Font = new Font("Segoe UI", 12F);
            txtPass.ForeColor = Color.White;
            txtPass.Location = new Point(310, 235);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "Password";
            txtPass.Size = new Size(210, 26);
            txtPass.TabIndex = 2;
            txtPass.UseSystemPasswordChar = true;
            txtPass.Click += txtPass_Click;
            // 
            // btnShow
            // 
            btnShow.BackColor = Color.FromArgb(130, 106, 173);
            btnShow.Cursor = Cursors.Hand;
            btnShow.FlatAppearance.BorderSize = 0;
            btnShow.FlatAppearance.MouseDownBackColor = Color.FromArgb(130, 106, 173);
            btnShow.FlatAppearance.MouseOverBackColor = Color.FromArgb(130, 106, 173);
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShow.ForeColor = Color.White;
            btnShow.Location = new Point(526, 232);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(64, 28);
            btnShow.TabIndex = 3;
            btnShow.Text = "Show";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.BackColor = Color.Transparent;
            chkRemember.Font = new Font("Segoe UI", 9F);
            chkRemember.ForeColor = Color.White;
            chkRemember.Location = new Point(310, 297);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(107, 23);
            chkRemember.TabIndex = 4;
            chkRemember.Text = "Remember Me";
            chkRemember.UseVisualStyleBackColor = false;
            chkRemember.CheckedChanged += chkRemember_CheckedChanged;
            // 
            // lnkForgot
            // 
            lnkForgot.AutoSize = true;
            lnkForgot.BackColor = Color.Transparent;
            lnkForgot.Cursor = Cursors.Hand;
            lnkForgot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkForgot.ForeColor = Color.White;
            lnkForgot.Location = new Point(470, 299);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(118, 20);
            lnkForgot.TabIndex = 5;
            lnkForgot.Text = "Forget Password";
            lnkForgot.Click += lnkForgot_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.White;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.Black;
            btnLogin.Location = new Point(310, 350);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(280, 42);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblNoAccount
            // 
            lblNoAccount.AutoSize = true;
            lblNoAccount.BackColor = Color.Transparent;
            lblNoAccount.Font = new Font("Segoe UI", 9F);
            lblNoAccount.ForeColor = Color.White;
            lblNoAccount.Location = new Point(345, 421);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(143, 20);
            lblNoAccount.TabIndex = 7;
            lblNoAccount.Text = "Don't have an account";
            lblNoAccount.Click += lblNoAccount_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(153, 123, 190);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 123, 190);
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(153, 123, 190);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(480, 416);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(80, 28);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // backdrop
            // 
            backdrop.BackColor = Color.FromArgb(52, 32, 120);
            backdrop.BottomColor = Color.FromArgb(150, 105, 190);
            backdrop.CardBounds = new Rectangle(280, 25, 340, 490);
            backdrop.Controls.Add(btnRegister);
            backdrop.Controls.Add(lblNoAccount);
            backdrop.Controls.Add(btnLogin);
            backdrop.Controls.Add(lnkForgot);
            backdrop.Controls.Add(chkRemember);
            backdrop.Controls.Add(btnShow);
            backdrop.Controls.Add(txtPass);
            backdrop.Controls.Add(txtUser);
            backdrop.Controls.Add(lblTitle);
            backdrop.Dock = DockStyle.Fill;
            backdrop.DrawCard = true;
            backdrop.Location = new Point(0, 0);
            backdrop.Name = "backdrop";
            backdrop.Size = new Size(900, 540);
            backdrop.TabIndex = 0;
            backdrop.Title = "";
            backdrop.TitleBounds = new Rectangle(280, 50, 340, 60);
            backdrop.TitleSize = 26F;
            backdrop.TopColor = Color.FromArgb(52, 32, 120);
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(52, 32, 120);
            ClientSize = new Size(900, 540);
            Controls.Add(backdrop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            backdrop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LoginBackdrop backdrop;
        private Label lblTitle;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnShow;
        private CheckBox chkRemember;
        private Label lnkForgot;
        private Button btnLogin;
        private Label lblNoAccount;
        private Button btnRegister;
    }
}
