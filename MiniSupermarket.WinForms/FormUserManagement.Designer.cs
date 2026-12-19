namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblId = new Label();
            lblUsername = new Label();
            lblFullName = new Label();
            lblPassword = new Label();
            lblRole = new Label();
            lblStatus = new Label();
            lblTotal = new Label();

            txtId = new TextBox();
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtPassword = new TextBox();
            txtStatus = new TextBox();
            txtKeyword = new TextBox();

            cboRole = new ComboBox();

            chkShowPassword = new CheckBox();

            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();
            btnLock = new Button();
            btnUnlock = new Button();
            btnResetPassword = new Button();

            dgvUsers = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvUsers)
                .BeginInit();

            SuspendLayout();

            // ============================================
            // 1. Tiêu đề
            // ============================================

            lblTitle.Name = "lblTitle";
            lblTitle.BackColor = Color.FromArgb(27, 94, 32);
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font(
                "Segoe UI", 18F, FontStyle.Bold);

            lblTitle.Location = new Point(0, 0);
            lblTitle.Size = new Size(1150, 70);

            lblTitle.Text =
                "ĐÀ LẠT FARM - QUẢN LÝ TÀI KHOẢN";

            lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // ============================================
            // 2. Mã tài khoản
            // ============================================

            lblId.Name = "lblId";
            lblId.Text = "Mã tài khoản:";
            lblId.Location = new Point(25, 100);
            lblId.AutoSize = true;

            txtId.Name = "txtId";
            txtId.Location = new Point(185, 96);
            txtId.Size = new Size(330, 30);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.Gainsboro;
            txtId.TabStop = false;

            // ============================================
            // 3. Tên đăng nhập
            // ============================================

            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Tên đăng nhập:";
            lblUsername.Location = new Point(25, 150);
            lblUsername.AutoSize = true;

            txtUsername.Name = "txtUsername";
            txtUsername.Location = new Point(185, 146);
            txtUsername.Size = new Size(330, 30);
            txtUsername.MaxLength = 50;
            txtUsername.PlaceholderText =
                "Nhập tên đăng nhập";
            txtUsername.TabIndex = 0;

            // ============================================
            // 4. Họ và tên
            // ============================================

            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Họ và tên:";
            lblFullName.Location = new Point(25, 200);
            lblFullName.AutoSize = true;

            txtFullName.Name = "txtFullName";
            txtFullName.Location = new Point(185, 196);
            txtFullName.Size = new Size(330, 30);
            txtFullName.MaxLength = 100;
            txtFullName.PlaceholderText =
                "Nhập họ và tên nhân viên";
            txtFullName.TabIndex = 1;

            // ============================================
            // 5. Mật khẩu
            // ============================================

            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Mật khẩu:";
            lblPassword.Location = new Point(565, 100);
            lblPassword.AutoSize = true;

            txtPassword.Name = "txtPassword";
            txtPassword.Location = new Point(720, 96);
            txtPassword.Size = new Size(390, 30);
            txtPassword.MaxLength = 128;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PlaceholderText =
                "Nhập mật khẩu tối thiểu 12 ký tự";
            txtPassword.TabIndex = 2;

            // ============================================
            // 6. Chức vụ
            // ============================================

            lblRole.Name = "lblRole";
            lblRole.Text = "Chức vụ:";
            lblRole.Location = new Point(565, 150);
            lblRole.AutoSize = true;

            cboRole.Name = "cboRole";
            cboRole.Location = new Point(720, 146);
            cboRole.Size = new Size(390, 30);

            cboRole.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboRole.Items.AddRange(new object[]
            {
                "Admin",
                "Cashier", "Warehouse"
            });

            cboRole.TabIndex = 3;

            // ============================================
            // 7. Trạng thái tài khoản
            // ============================================

            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Trạng thái:";
            lblStatus.Location = new Point(565, 200);
            lblStatus.AutoSize = true;

            txtStatus.Name = "txtStatus";
            txtStatus.Location = new Point(720, 196);
            txtStatus.Size = new Size(390, 30);
            txtStatus.ReadOnly = true;
            txtStatus.BackColor = Color.Honeydew;
            txtStatus.ForeColor = Color.DarkGreen;
            txtStatus.TabStop = false;

            // ============================================
            // 8. Hiển thị mật khẩu
            // ============================================

            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Hiện mật khẩu";
            chkShowPassword.Location = new Point(720, 235);
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.DarkGreen;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.TabIndex = 4;

            // ============================================
            // 9. Nút tải dữ liệu
            // ============================================

            btnLoad.Name = "btnLoad";
            btnLoad.Text = "Tải dữ liệu";
            btnLoad.Location = new Point(25, 280);
            btnLoad.Size = new Size(150, 45);
            btnLoad.BackColor = Color.SteelBlue;
            btnLoad.ForeColor = Color.White;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.TabIndex = 5;

            // ============================================
            // 10. Nút thêm tài khoản
            // ============================================

            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(185, 280);
            btnAdd.Size = new Size(115, 45);
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.TabIndex = 6;

            // ============================================
            // 11. Nút cập nhật
            // ============================================

            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(310, 280);
            btnUpdate.Size = new Size(130, 45);
            btnUpdate.BackColor = Color.DarkOrange;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.TabIndex = 7;

            // ============================================
            // 12. Nút xóa tài khoản
            // ============================================

            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(450, 280);
            btnDelete.Size = new Size(100, 45);
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.TabIndex = 8;

            // ============================================
            // 13. Nút khóa tài khoản
            // ============================================

            btnLock.Name = "btnLock";
            btnLock.Text = "Khóa";
            btnLock.Location = new Point(560, 280);
            btnLock.Size = new Size(110, 45);
            btnLock.BackColor = Color.Crimson;
            btnLock.ForeColor = Color.White;
            btnLock.FlatStyle = FlatStyle.Flat;
            btnLock.Cursor = Cursors.Hand;
            btnLock.UseVisualStyleBackColor = false;
            btnLock.TabIndex = 9;

            // ============================================
            // 14. Nút mở khóa tài khoản
            // ============================================

            btnUnlock.Name = "btnUnlock";
            btnUnlock.Text = "Mở khóa";
            btnUnlock.Location = new Point(680, 280);
            btnUnlock.Size = new Size(120, 45);
            btnUnlock.BackColor = Color.Teal;
            btnUnlock.ForeColor = Color.White;
            btnUnlock.FlatStyle = FlatStyle.Flat;
            btnUnlock.Cursor = Cursors.Hand;
            btnUnlock.UseVisualStyleBackColor = false;
            btnUnlock.TabIndex = 10;

            // ============================================
            // 15. Nút đặt lại mật khẩu
            // ============================================

            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Text = "Đặt lại mật khẩu";
            btnResetPassword.Location = new Point(810, 280);
            btnResetPassword.Size = new Size(175, 45);
            btnResetPassword.BackColor = Color.DarkSlateBlue;
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Cursor = Cursors.Hand;
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.TabIndex = 11;

            // ============================================
            // 16. Nút làm mới
            // ============================================

            btnClear.Name = "btnClear";
            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(995, 280);
            btnClear.Size = new Size(115, 45);
            btnClear.BackColor = Color.DimGray;
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Cursor = Cursors.Hand;
            btnClear.UseVisualStyleBackColor = false;
            btnClear.TabIndex = 12;

            // ============================================
            // 17. Ô tìm kiếm
            // ============================================

            txtKeyword.Name = "txtKeyword";
            txtKeyword.Location = new Point(25, 355);
            txtKeyword.Size = new Size(500, 30);

            txtKeyword.PlaceholderText =
                "Nhập tên đăng nhập hoặc họ tên nhân viên...";

            txtKeyword.TabIndex = 13;

            // ============================================
            // 18. Nút tìm kiếm
            // ============================================

            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Location = new Point(540, 350);
            btnSearch.Size = new Size(150, 40);
            btnSearch.BackColor = Color.SeaGreen;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.TabIndex = 14;

            // ============================================
            // 19. Tổng số tài khoản
            // ============================================

            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Tổng số tài khoản: 0";
            lblTotal.Location = new Point(720, 350);
            lblTotal.Size = new Size(390, 40);

            lblTotal.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.TextAlign = ContentAlignment.MiddleRight;

            // ============================================
            // 20. Bảng danh sách tài khoản
            // ============================================

            dgvUsers.Name = "dgvUsers";
            dgvUsers.Location = new Point(25, 410);
            dgvUsers.Size = new Size(1085, 325);

            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;

            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;

            dgvUsers.ReadOnly = true;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;

            dgvUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvUsers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvUsers.EnableHeadersVisualStyles = false;

            // Màu tiêu đề bảng
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(27, 94, 32);

            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvUsers.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvUsers.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvUsers.ColumnHeadersHeight = 45;

            // Chiều cao từng dòng
            dgvUsers.RowTemplate.Height = 35;

            // Màu xen kẽ các dòng
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor =
                Color.Honeydew;

            // Màu dòng được chọn
            dgvUsers.DefaultCellStyle.SelectionBackColor =
                Color.SeaGreen;

            dgvUsers.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvUsers.GridColor = Color.LightGray;
            dgvUsers.TabIndex = 15;

            // ============================================
            // 21. Cấu hình Form quản lý tài khoản
            // ============================================

            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1150, 760);

            BackColor = Color.FromArgb(245, 250, 245);

            Font = new Font("Segoe UI", 10F);

            Name = "FormUserManagement";

            Text = "Đà Lạt Farm - Quản lý tài khoản";

            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            AutoScroll = true;

            // Thêm các Label
            Controls.Add(lblTitle);
            Controls.Add(lblId);
            Controls.Add(lblUsername);
            Controls.Add(lblFullName);
            Controls.Add(lblPassword);
            Controls.Add(lblRole);
            Controls.Add(lblStatus);
            Controls.Add(lblTotal);

            // Thêm các TextBox
            Controls.Add(txtId);
            Controls.Add(txtUsername);
            Controls.Add(txtFullName);
            Controls.Add(txtPassword);
            Controls.Add(txtStatus);
            Controls.Add(txtKeyword);

            // Thêm ComboBox và CheckBox
            Controls.Add(cboRole);
            Controls.Add(chkShowPassword);

            // Thêm các Button
            Controls.Add(btnLoad);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnLock);
            Controls.Add(btnUnlock);
            Controls.Add(btnResetPassword);

            // Thêm DataGridView
            Controls.Add(dgvUsers);

            ((System.ComponentModel.ISupportInitialize)dgvUsers)
                .EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // ============================================
        // Khai báo Label
        // ============================================

        private Label lblTitle;
        private Label lblId;
        private Label lblUsername;
        private Label lblFullName;
        private Label lblPassword;
        private Label lblRole;
        private Label lblStatus;
        private Label lblTotal;

        // ============================================
        // Khai báo TextBox
        // ============================================

        private TextBox txtId;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtPassword;
        private TextBox txtStatus;
        private TextBox txtKeyword;

        // ============================================
        // Khai báo ComboBox và CheckBox
        // ============================================

        private ComboBox cboRole;
        private CheckBox chkShowPassword;

        // ============================================
        // Khai báo Button
        // ============================================

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Button btnLock;
        private Button btnUnlock;
        private Button btnResetPassword;

        // ============================================
        // Khai báo DataGridView
        // ============================================

        private DataGridView dgvUsers;
    }
}