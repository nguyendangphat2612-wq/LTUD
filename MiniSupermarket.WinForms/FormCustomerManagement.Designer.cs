namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCustomers = new DataGridView();
            lblId = new Label();
            txtCustomerId = new TextBox();
            lblName = new Label();
            txtCustomerName = new TextBox();
            lblPhone = new Label();
            txtPhoneNumber = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblPoints = new Label();
            txtRewardPoints = new TextBox();
            lblRank = new Label();
            cboMembershipRank = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT";
            // lblKeyword
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(12, 52);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Text = "Tên / SĐT:";
            // txtKeyword
            txtKeyword.Location = new Point(90, 48);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(300, 23);
            // btnSearch
            btnSearch.Location = new Point(400, 46);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 28);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // btnLoad
            btnLoad.Location = new Point(500, 46);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 28);
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(12, 85);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(920, 250);
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // lblId
            lblId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblId.AutoSize = true;
            lblId.Location = new Point(12, 358);
            lblId.Name = "lblId";
            lblId.Text = "Mã khách hàng:";
            // txtCustomerId
            txtCustomerId.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtCustomerId.Location = new Point(130, 354);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(120, 23);
            // lblName
            lblName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 393);
            lblName.Name = "lblName";
            lblName.Text = "Họ và tên:";
            // txtCustomerName
            txtCustomerName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtCustomerName.Location = new Point(130, 389);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(300, 23);
            // lblPhone
            lblPhone.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(12, 428);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Số điện thoại:";
            // txtPhoneNumber
            txtPhoneNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtPhoneNumber.Location = new Point(130, 424);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(300, 23);
            // lblAddress
            lblAddress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(480, 358);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Địa chỉ:";
            // txtAddress
            txtAddress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtAddress.Location = new Point(580, 354);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(340, 23);
            // lblPoints
            lblPoints.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPoints.AutoSize = true;
            lblPoints.Location = new Point(480, 393);
            lblPoints.Name = "lblPoints";
            lblPoints.Text = "Điểm tích lũy:";
            // txtRewardPoints
            txtRewardPoints.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtRewardPoints.Location = new Point(580, 389);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(120, 23);
            txtRewardPoints.Text = "0";
            // lblRank
            lblRank.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRank.AutoSize = true;
            lblRank.Location = new Point(480, 428);
            lblRank.Name = "lblRank";
            lblRank.Text = "Hạng thẻ:";
            // cboMembershipRank
            cboMembershipRank.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(580, 424);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(150, 23);
            // btnAdd
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAdd.Location = new Point(130, 470);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 32);
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // btnUpdate
            btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdate.Location = new Point(250, 470);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 32);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // btnDelete
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Location = new Point(370, 470);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 32);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 520);
            Controls.Add(lblTitle);
            Controls.Add(lblKeyword);
            Controls.Add(txtKeyword);
            Controls.Add(btnSearch);
            Controls.Add(btnLoad);
            Controls.Add(dgvCustomers);
            Controls.Add(lblId);
            Controls.Add(txtCustomerId);
            Controls.Add(lblName);
            Controls.Add(txtCustomerName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblPoints);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblRank);
            Controls.Add(cboMembershipRank);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private Button btnLoad;
        private DataGridView dgvCustomers;
        private Label lblId;
        private TextBox txtCustomerId;
        private Label lblName;
        private TextBox txtCustomerName;
        private Label lblPhone;
        private TextBox txtPhoneNumber;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPoints;
        private TextBox txtRewardPoints;
        private Label lblRank;
        private ComboBox cboMembershipRank;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
