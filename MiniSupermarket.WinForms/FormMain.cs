namespace MiniSupermarket.WinForms
{
    // Form menu chính: mở 2 phân hệ Nhóm hàng và Khách hàng
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Text = $"Mini SuperMarket - Quyền hiện tại: {SessionManager.CurrentRole}";
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            new FormCategoryManagement().Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new FormCustomerManagement().Show();
        }

        // Nút ĐĂNG XUẤT: xóa phiên làm việc, đóng các form quản lý và quay về màn hình đăng nhập
        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // Xóa Token và vai trò đang lưu trong SessionManager
            SessionManager.Clear();

            // Đóng các form quản lý đang mở để không còn thao tác bằng phiên cũ
            foreach (var form in Application.OpenForms.Cast<Form>().ToList())
            {
                if (form is FormCategoryManagement || form is FormCustomerManagement)
                    form.Close();
            }

            // Trả kết quả Retry về FormLogin để hiện lại màn hình đăng nhập
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}
