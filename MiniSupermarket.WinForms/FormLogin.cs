namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                // Gọi POST /api/auth/login, token và role được lưu vào SessionManager
                bool ok = await ApiClientService.LoginAsync(username, password);

                if (ok)
                {
                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở Form quản lý chính (menu Nhóm hàng / Khách hàng) và ẩn Form đăng nhập đi
                    FormMain mainForm = new FormMain();
                    this.Hide();
                    var result = mainForm.ShowDialog();

                    if (result == DialogResult.Retry)
                    {
                        // Người dùng bấm Đăng xuất: hiện lại màn hình đăng nhập với ô nhập trống
                        txtUser.Clear();
                        txtPass.Clear();
                        this.Show();
                        txtUser.Focus();
                    }
                    else
                    {
                        this.Close(); // Đóng hẳn ứng dụng khi form chính tắt
                    }
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed) btnLogin.Enabled = true;
            }
        }
    }
}
