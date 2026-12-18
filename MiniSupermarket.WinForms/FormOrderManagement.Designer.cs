namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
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
            lblOrderTitle = new Label();
            lblDetailTitle = new Label();
            lblFromDate = new Label();
            lblToDate = new Label();
            lblTotalOrders = new Label();
            lblOrderId = new Label();
            lblCustomer = new Label();
            lblEmployee = new Label();
            lblStatus = new Label();
            lblTotalAmount = new Label();
            lblTotalQuantity = new Label();

            txtKeyword = new TextBox();

            dtpFromDate = new DateTimePicker();
            dtpToDate = new DateTimePicker();

            btnLoad = new Button();
            btnSearch = new Button();
            btnFilterDate = new Button();
            btnCancelOrder = new Button();
            btnClear = new Button();

            dgvOrders = new DataGridView();
            dgvOrderDetails = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)
                dgvOrders).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                dgvOrderDetails).BeginInit();

            SuspendLayout();

            // ============================================
            // 1. Tiêu đề hệ thống
            // ============================================

            lblTitle.Name = "lblTitle";

            lblTitle.Text =
                "ĐÀ LẠT FARM - QUẢN LÝ HÓA ĐƠN";

            lblTitle.BackColor = Color.FromArgb(27, 94, 32);

            lblTitle.ForeColor = Color.White;

            lblTitle.Font = new Font(
                "Segoe UI", 18F, FontStyle.Bold);

            lblTitle.Location = new Point(0, 0);

            lblTitle.Size = new Size(1280, 65);

            lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // ============================================
            // 2. Ô tìm kiếm hóa đơn
            // ============================================

            txtKeyword.Name = "txtKeyword";

            txtKeyword.Location = new Point(20, 85);

            txtKeyword.Size = new Size(460, 30);

            txtKeyword.PlaceholderText =
                "Nhập mã hóa đơn, khách hàng, SĐT hoặc nhân viên...";

            txtKeyword.TabIndex = 0;

            // ============================================
            // 3. Nút tìm kiếm
            // ============================================

            btnSearch.Name = "btnSearch";

            btnSearch.Text = "Tìm kiếm";

            btnSearch.Location = new Point(495, 80);

            btnSearch.Size = new Size(140, 40);

            btnSearch.BackColor = Color.SeaGreen;

            btnSearch.ForeColor = Color.White;

            btnSearch.FlatStyle = FlatStyle.Flat;

            btnSearch.Cursor = Cursors.Hand;

            btnSearch.UseVisualStyleBackColor = false;

            btnSearch.TabIndex = 1;

            // ============================================
            // 4. Nút tải dữ liệu
            // ============================================

            btnLoad.Name = "btnLoad";

            btnLoad.Text = "Tải dữ liệu";

            btnLoad.Location = new Point(650, 80);

            btnLoad.Size = new Size(145, 40);

            btnLoad.BackColor = Color.SteelBlue;

            btnLoad.ForeColor = Color.White;

            btnLoad.FlatStyle = FlatStyle.Flat;

            btnLoad.Cursor = Cursors.Hand;

            btnLoad.UseVisualStyleBackColor = false;

            btnLoad.TabIndex = 2;

            // ============================================
            // 5. Nút làm mới
            // ============================================

            btnClear.Name = "btnClear";

            btnClear.Text = "Làm mới";

            btnClear.Location = new Point(810, 80);

            btnClear.Size = new Size(140, 40);

            btnClear.BackColor = Color.DimGray;

            btnClear.ForeColor = Color.White;

            btnClear.FlatStyle = FlatStyle.Flat;

            btnClear.Cursor = Cursors.Hand;

            btnClear.UseVisualStyleBackColor = false;

            btnClear.TabIndex = 3;

            // ============================================
            // 6. Nút hủy hóa đơn
            // ============================================

            btnCancelOrder.Name = "btnCancelOrder";

            btnCancelOrder.Text = "HỦY HÓA ĐƠN";

            btnCancelOrder.Location = new Point(970, 80);

            btnCancelOrder.Size = new Size(290, 40);

            btnCancelOrder.BackColor = Color.Firebrick;

            btnCancelOrder.ForeColor = Color.White;

            btnCancelOrder.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            btnCancelOrder.FlatStyle = FlatStyle.Flat;

            btnCancelOrder.Cursor = Cursors.Hand;

            btnCancelOrder.UseVisualStyleBackColor = false;

            btnCancelOrder.Enabled = false;

            btnCancelOrder.TabIndex = 4;

            // ============================================
            // 7. Nhãn từ ngày
            // ============================================

            lblFromDate.Name = "lblFromDate";

            lblFromDate.Text = "Từ ngày:";

            lblFromDate.Location = new Point(20, 145);

            lblFromDate.AutoSize = true;

            lblFromDate.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            // ============================================
            // 8. Chọn ngày bắt đầu
            // ============================================

            dtpFromDate.Name = "dtpFromDate";

            dtpFromDate.Location = new Point(115, 140);

            dtpFromDate.Size = new Size(200, 30);

            dtpFromDate.Format = DateTimePickerFormat.Custom;

            dtpFromDate.CustomFormat = "dd/MM/yyyy";

            dtpFromDate.TabIndex = 5;

            // ============================================
            // 9. Nhãn đến ngày
            // ============================================

            lblToDate.Name = "lblToDate";

            lblToDate.Text = "Đến ngày:";

            lblToDate.Location = new Point(335, 145);

            lblToDate.AutoSize = true;

            lblToDate.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            // ============================================
            // 10. Chọn ngày kết thúc
            // ============================================

            dtpToDate.Name = "dtpToDate";

            dtpToDate.Location = new Point(450, 140);

            dtpToDate.Size = new Size(200, 30);

            dtpToDate.Format = DateTimePickerFormat.Custom;

            dtpToDate.CustomFormat = "dd/MM/yyyy";

            dtpToDate.TabIndex = 6;

            // ============================================
            // 11. Nút lọc hóa đơn theo ngày
            // ============================================

            btnFilterDate.Name = "btnFilterDate";

            btnFilterDate.Text = "Lọc theo ngày";

            btnFilterDate.Location = new Point(665, 135);

            btnFilterDate.Size = new Size(180, 40);

            btnFilterDate.BackColor = Color.Teal;

            btnFilterDate.ForeColor = Color.White;

            btnFilterDate.FlatStyle = FlatStyle.Flat;

            btnFilterDate.Cursor = Cursors.Hand;

            btnFilterDate.UseVisualStyleBackColor = false;

            btnFilterDate.TabIndex = 7;

            // ============================================
            // 12. Tổng số hóa đơn
            // ============================================

            lblTotalOrders.Name = "lblTotalOrders";

            lblTotalOrders.Text = "Tổng số hóa đơn: 0";

            lblTotalOrders.Location = new Point(865, 135);

            lblTotalOrders.Size = new Size(395, 40);

            lblTotalOrders.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            lblTotalOrders.ForeColor = Color.DarkGreen;

            lblTotalOrders.TextAlign =
                ContentAlignment.MiddleRight;

            // ============================================
            // 13. Tiêu đề danh sách hóa đơn
            // ============================================

            lblOrderTitle.Name = "lblOrderTitle";

            lblOrderTitle.Text = "DANH SÁCH HÓA ĐƠN";

            lblOrderTitle.Location = new Point(20, 190);

            lblOrderTitle.Size = new Size(1240, 40);

            lblOrderTitle.BackColor =
                Color.FromArgb(46, 125, 50);

            lblOrderTitle.ForeColor = Color.White;

            lblOrderTitle.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            lblOrderTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // ============================================
            // 14. Bảng danh sách hóa đơn
            // ============================================

            dgvOrders.Name = "dgvOrders";

            dgvOrders.Location = new Point(20, 230);

            dgvOrders.Size = new Size(1240, 210);

            dgvOrders.BackgroundColor = Color.White;

            dgvOrders.BorderStyle = BorderStyle.FixedSingle;

            dgvOrders.AllowUserToAddRows = false;

            dgvOrders.AllowUserToDeleteRows = false;

            dgvOrders.ReadOnly = true;

            dgvOrders.MultiSelect = false;

            dgvOrders.RowHeadersVisible = false;

            dgvOrders.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrders.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrders.EnableHeadersVisualStyles = false;

            dgvOrders.ColumnHeadersDefaultCellStyle
                .BackColor = Color.FromArgb(27, 94, 32);

            dgvOrders.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            dgvOrders.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold);

            dgvOrders.ColumnHeadersDefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvOrders.ColumnHeadersHeight = 40;

            dgvOrders.RowTemplate.Height = 32;

            dgvOrders.AlternatingRowsDefaultCellStyle
                .BackColor = Color.Honeydew;

            dgvOrders.DefaultCellStyle
                .SelectionBackColor = Color.SeaGreen;

            dgvOrders.DefaultCellStyle
                .SelectionForeColor = Color.White;

            dgvOrders.GridColor = Color.LightGray;

            dgvOrders.TabIndex = 8;

            // ============================================
            // 15. Mã hóa đơn đang chọn
            // ============================================

            lblOrderId.Name = "lblOrderId";

            lblOrderId.Text = "Mã hóa đơn: ---";

            lblOrderId.Location = new Point(20, 450);

            lblOrderId.Size = new Size(210, 35);

            lblOrderId.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            lblOrderId.ForeColor = Color.DarkGreen;

            lblOrderId.TextAlign =
                ContentAlignment.MiddleLeft;

            // ============================================
            // 16. Thông tin khách hàng
            // ============================================

            lblCustomer.Name = "lblCustomer";

            lblCustomer.Text = "Khách hàng: ---";

            lblCustomer.Location = new Point(230, 450);

            lblCustomer.Size = new Size(340, 35);

            lblCustomer.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            lblCustomer.ForeColor = Color.DarkSlateGray;

            lblCustomer.TextAlign =
                ContentAlignment.MiddleLeft;

            lblCustomer.AutoEllipsis = true;

            // ============================================
            // 17. Thông tin nhân viên
            // ============================================

            lblEmployee.Name = "lblEmployee";

            lblEmployee.Text = "Nhân viên: ---";

            lblEmployee.Location = new Point(570, 450);

            lblEmployee.Size = new Size(350, 35);

            lblEmployee.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            lblEmployee.ForeColor = Color.DarkSlateGray;

            lblEmployee.TextAlign =
                ContentAlignment.MiddleLeft;

            lblEmployee.AutoEllipsis = true;

            // ============================================
            // 18. Trạng thái hóa đơn
            // ============================================

            lblStatus.Name = "lblStatus";

            lblStatus.Text = "Trạng thái: ---";

            lblStatus.Location = new Point(920, 450);

            lblStatus.Size = new Size(340, 35);

            lblStatus.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            lblStatus.ForeColor = Color.DarkGreen;

            lblStatus.TextAlign =
                ContentAlignment.MiddleRight;

            // ============================================
            // 19. Tiêu đề chi tiết hóa đơn
            // ============================================

            lblDetailTitle.Name = "lblDetailTitle";

            lblDetailTitle.Text = "CHI TIẾT HÓA ĐƠN";

            lblDetailTitle.Location = new Point(20, 490);

            lblDetailTitle.Size = new Size(1240, 40);

            lblDetailTitle.BackColor =
                Color.FromArgb(46, 125, 50);

            lblDetailTitle.ForeColor = Color.White;

            lblDetailTitle.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            lblDetailTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // ============================================
            // 20. Bảng chi tiết hóa đơn
            // ============================================

            dgvOrderDetails.Name = "dgvOrderDetails";

            dgvOrderDetails.Location = new Point(20, 530);

            dgvOrderDetails.Size = new Size(1240, 175);

            dgvOrderDetails.BackgroundColor = Color.White;

            dgvOrderDetails.BorderStyle =
                BorderStyle.FixedSingle;

            dgvOrderDetails.AllowUserToAddRows = false;

            dgvOrderDetails.AllowUserToDeleteRows = false;

            dgvOrderDetails.ReadOnly = true;

            dgvOrderDetails.MultiSelect = false;

            dgvOrderDetails.RowHeadersVisible = false;

            dgvOrderDetails.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrderDetails.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrderDetails.EnableHeadersVisualStyles = false;

            dgvOrderDetails.ColumnHeadersDefaultCellStyle
                .BackColor = Color.FromArgb(27, 94, 32);

            dgvOrderDetails.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            dgvOrderDetails.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold);

            dgvOrderDetails.ColumnHeadersDefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvOrderDetails.ColumnHeadersHeight = 40;

            dgvOrderDetails.RowTemplate.Height = 32;

            dgvOrderDetails.AlternatingRowsDefaultCellStyle
                .BackColor = Color.Honeydew;

            dgvOrderDetails.DefaultCellStyle
                .SelectionBackColor = Color.SeaGreen;

            dgvOrderDetails.DefaultCellStyle
                .SelectionForeColor = Color.White;

            dgvOrderDetails.GridColor = Color.LightGray;

            dgvOrderDetails.TabIndex = 9;

            // ============================================
            // 21. Tổng số lượng sản phẩm
            // ============================================

            lblTotalQuantity.Name = "lblTotalQuantity";

            lblTotalQuantity.Text = "Tổng số lượng: 0";

            lblTotalQuantity.Location = new Point(20, 715);

            lblTotalQuantity.Size = new Size(500, 45);

            lblTotalQuantity.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            lblTotalQuantity.ForeColor = Color.DarkGreen;

            lblTotalQuantity.TextAlign =
                ContentAlignment.MiddleLeft;

            // ============================================
            // 22. Tổng tiền hóa đơn
            // ============================================

            lblTotalAmount.Name = "lblTotalAmount";

            lblTotalAmount.Text = "TỔNG TIỀN: 0 VNĐ";

            lblTotalAmount.Location = new Point(550, 715);

            lblTotalAmount.Size = new Size(710, 45);

            lblTotalAmount.Font = new Font(
                "Segoe UI", 15F, FontStyle.Bold);

            lblTotalAmount.ForeColor = Color.Firebrick;

            lblTotalAmount.TextAlign =
                ContentAlignment.MiddleRight;

            // ============================================
            // 23. Cấu hình Form quản lý hóa đơn
            // ============================================

            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1280, 780);

            BackColor = Color.FromArgb(245, 250, 245);

            Font = new Font("Segoe UI", 10F);

            Name = "FormOrderManagement";

            Text = "Đà Lạt Farm - Quản lý hóa đơn";

            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            AutoScroll = true;

            // Thêm Label
            Controls.Add(lblTitle);
            Controls.Add(lblOrderTitle);
            Controls.Add(lblDetailTitle);
            Controls.Add(lblFromDate);
            Controls.Add(lblToDate);
            Controls.Add(lblTotalOrders);
            Controls.Add(lblOrderId);
            Controls.Add(lblCustomer);
            Controls.Add(lblEmployee);
            Controls.Add(lblStatus);
            Controls.Add(lblTotalAmount);
            Controls.Add(lblTotalQuantity);

            // Thêm TextBox
            Controls.Add(txtKeyword);

            // Thêm DateTimePicker
            Controls.Add(dtpFromDate);
            Controls.Add(dtpToDate);

            // Thêm Button
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(btnFilterDate);
            Controls.Add(btnCancelOrder);
            Controls.Add(btnClear);

            // Thêm DataGridView
            Controls.Add(dgvOrders);
            Controls.Add(dgvOrderDetails);

            ((System.ComponentModel.ISupportInitialize)
                dgvOrders).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                dgvOrderDetails).EndInit();

            ResumeLayout(false);

            PerformLayout();
        }

        #endregion

        // ============================================
        // Khai báo Label
        // ============================================

        private Label lblTitle;
        private Label lblOrderTitle;
        private Label lblDetailTitle;
        private Label lblFromDate;
        private Label lblToDate;
        private Label lblTotalOrders;
        private Label lblOrderId;
        private Label lblCustomer;
        private Label lblEmployee;
        private Label lblStatus;
        private Label lblTotalAmount;
        private Label lblTotalQuantity;

        // ============================================
        // Khai báo TextBox
        // ============================================

        private TextBox txtKeyword;

        // ============================================
        // Khai báo DateTimePicker
        // ============================================

        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;

        // ============================================
        // Khai báo Button
        // ============================================

        private Button btnLoad;
        private Button btnSearch;
        private Button btnFilterDate;
        private Button btnCancelOrder;
        private Button btnClear;

        // ============================================
        // Khai báo DataGridView
        // ============================================

        private DataGridView dgvOrders;
        private DataGridView dgvOrderDetails;
    }
}