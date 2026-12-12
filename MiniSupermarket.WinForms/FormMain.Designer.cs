namespace MiniSupermarket.WinForms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnCategories = new Button();
            btnCustomers = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(40, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
            // btnCategories
            btnCategories.Location = new Point(70, 85);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(300, 45);
            btnCategories.Text = "Quản lý Nhóm hàng";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;
            // btnCustomers
            btnCustomers.Location = new Point(70, 145);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(300, 45);
            btnCustomers.Text = "Quản lý Khách hàng";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // btnLogout
            btnLogout.Location = new Point(70, 205);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(300, 40);
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 270);
            Controls.Add(lblTitle);
            Controls.Add(btnCategories);
            Controls.Add(btnCustomers);
            Controls.Add(btnLogout);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini SuperMarket";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Button btnCategories;
        private Button btnCustomers;
        private Button btnLogout;
    }
}
