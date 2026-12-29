namespace CarService
{
    partial class OverviewForm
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
            if (disposing && components != null)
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
            backdrop = new OverviewBackdrop();
            btnRefresh = new Button();
            btnClose = new Button();
            backdrop.SuspendLayout();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 230, 250);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.Black;
            btnRefresh.Location = new Point(810, 35);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 40);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(102, 84, 153);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.White;
            btnClose.FlatAppearance.BorderSize = 2;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(140, 127, 179);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(930, 35);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // backdrop
            // 
            backdrop.BackColor = Color.FromArgb(52, 32, 120);
            backdrop.BottomColor = Color.FromArgb(150, 105, 190);
            backdrop.CardBounds = new Rectangle(20, 15, 1060, 710);
            backdrop.Controls.Add(btnClose);
            backdrop.Controls.Add(btnRefresh);
            backdrop.Dock = DockStyle.Fill;
            backdrop.DrawCard = true;
            backdrop.Location = new Point(0, 0);
            backdrop.Name = "backdrop";
            backdrop.Size = new Size(1100, 740);
            backdrop.TabIndex = 0;
            backdrop.Title = "System Overview";
            backdrop.TitleBounds = new Rectangle(60, 27, 730, 56);
            backdrop.TitleSize = 22F;
            backdrop.TopColor = Color.FromArgb(52, 32, 120);
            // 
            // OverviewForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(52, 32, 120);
            ClientSize = new Size(1100, 740);
            Controls.Add(backdrop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(1000, 720);
            Name = "OverviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "System Overview";
            Load += OverviewForm_Load;
            Resize += OverviewForm_Resize;
            backdrop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private OverviewBackdrop backdrop;
        private Button btnRefresh;
        private Button btnClose;
    }
}
