namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(60, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            // lblUser
            lblUser.AutoSize = true;
            lblUser.Location = new Point(40, 80);
            lblUser.Name = "lblUser";
            lblUser.Text = "Tài khoản:";
            // txtUser
            txtUser.Location = new Point(125, 77);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(210, 23);
            txtUser.TabIndex = 0;
            // lblPass
            lblPass.AutoSize = true;
            lblPass.Location = new Point(40, 120);
            lblPass.Name = "lblPass";
            lblPass.Text = "Mật khẩu:";
            // txtPass
            txtPass.Location = new Point(125, 117);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(210, 23);
            txtPass.TabIndex = 1;
            txtPass.UseSystemPasswordChar = true;
            // btnLogin
            btnLogin.Location = new Point(125, 165);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(210, 40);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 235);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Mini SuperMarket";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblUser;
        private TextBox txtUser;
        private Label lblPass;
        private TextBox txtPass;
        private Button btnLogin;
    }
}
