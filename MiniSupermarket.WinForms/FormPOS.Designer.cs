namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            lblEmployee = new Label();
            lblProductTitle = new Label();
            lblCartTitle = new Label();
            lblCustomer = new Label();
            lblCategory = new Label();
            lblQuantity = new Label();
            lblTotal = new Label();
            lblTotalAmount = new Label();
            lblCash = new Label();
            lblChange = new Label();
            lblChangeAmount = new Label();
            lblCartCount = new Label();

            txtKeyword = new TextBox();
            txtCash = new TextBox();

            txtCustomerPhone = new TextBox
            {
                Name = "txtCustomerPhone",
                Location = new Point(787, 77),
                Size = new Size(154, 30),
                PlaceholderText = "SĐT + Enter",
                MaxLength = 10
            };
            cboCustomer = new ComboBox();
            cboCategory = new ComboBox();

            nudQuantity = new NumericUpDown();

            btnSearch = new Button();
            btnLoad = new Button();
            btnFilter = new Button();
            btnAddToCart = new Button();
            btnIncrease = new Button();
            btnDecrease = new Button();
            btnRemove = new Button();
            btnClearCart = new Button();
            btnCheckout = new Button();

            dgvProducts = new DataGridView();
            dgvCart = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)
                nudQuantity).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                dgvProducts).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                dgvCart).BeginInit();

            SuspendLayout();

            // ============================================
            // 1. Tiêu đề hệ thống
            // ============================================

            lblTitle.Name = "lblTitle";

            lblTitle.Text =
                "ĐÀ LẠT FARM - HỆ THỐNG BÁN HÀNG";

            lblTitle.BackColor = Color.FromArgb(27, 94, 32);

            lblTitle.ForeColor = Color.White;

            lblTitle.Font = new Font(
                "Segoe UI", 18F, FontStyle.Bold);

            lblTitle.Location = new Point(0, 0);

            lblTitle.Size = new Size(1280, 65);

            lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // ============================================
            // 2. Thông tin nhân viên
            // ============================================

            lblEmployee.Name = "lblEmployee";

            lblEmployee.Text = "Nhân viên: ";

            lblEmployee.Location = new Point(20, 75);

            lblEmployee.Size = new Size(580, 35);

            lblEmployee.ForeColor = Color.DarkGreen;

            lblEmployee.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            lblEmployee.TextAlign =
                ContentAlignment.MiddleLeft;

            // ============================================
            // 3. Tiêu đề danh sách sản phẩm
            // ============================================

            lblProductTitle.Name = "lblProductTitle";

            lblProductTitle.Text = "DANH SÁCH SẢN PHẨM";

            lblProductTitle.Location = new Point(20, 120);

            lblProductTitle.Size = new Size(600, 45);

            lblProductTitle.BackColor =
                Color.FromArgb(46, 125, 50);

            lblProductTitle.ForeColor = Color.White;

            lblProductTitle.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            lblProductTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // ============================================
            // 4. Ô tìm kiếm sản phẩm
            // ============================================

            txtKeyword.Name = "txtKeyword";

            txtKeyword.Location = new Point(20, 180);

            txtKeyword.Size = new Size(340, 30);

            txtKeyword.PlaceholderText =
                "Tên SP hoặc mã vạch (Enter để quét)";

            txtKeyword.TabIndex = 0;

            // ============================================
            // 5. Nút tìm kiếm
            // ============================================

            btnSearch.Name = "btnSearch";

            btnSearch.Text = "Tìm kiếm";

            btnSearch.Location = new Point(370, 175);

            btnSearch.Size = new Size(120, 40);

            btnSearch.BackColor = Color.SeaGreen;

            btnSearch.ForeColor = Color.White;

            btnSearch.FlatStyle = FlatStyle.Flat;

            btnSearch.Cursor = Cursors.Hand;

            btnSearch.UseVisualStyleBackColor = false;

            btnSearch.TabIndex = 1;

            // ============================================
            // 6. Nút tải lại sản phẩm
            // ============================================

            btnLoad.Name = "btnLoad";

            btnLoad.Text = "Tải lại";

            btnLoad.Location = new Point(500, 175);

            btnLoad.Size = new Size(120, 40);

            btnLoad.BackColor = Color.SteelBlue;

            btnLoad.ForeColor = Color.White;

            btnLoad.FlatStyle = FlatStyle.Flat;

            btnLoad.Cursor = Cursors.Hand;

            btnLoad.UseVisualStyleBackColor = false;

            btnLoad.TabIndex = 2;

            // ============================================
            // 7. Nhãn nhóm hàng
            // ============================================

            lblCategory.Name = "lblCategory";

            lblCategory.Text = "Nhóm hàng:";

            lblCategory.Location = new Point(20, 233);

            lblCategory.AutoSize = true;

            // ============================================
            // 8. ComboBox nhóm hàng
            // ============================================

            cboCategory.Name = "cboCategory";

            cboCategory.Location = new Point(150, 230);

            cboCategory.Size = new Size(340, 30);

            cboCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboCategory.TabIndex = 3;

            // ============================================
            // 9. Nút lọc nhóm hàng
            // ============================================

            btnFilter.Name = "btnFilter";

            btnFilter.Text = "Lọc";

            btnFilter.Location = new Point(500, 225);

            btnFilter.Size = new Size(120, 40);

            btnFilter.BackColor = Color.Teal;

            btnFilter.ForeColor = Color.White;

            btnFilter.FlatStyle = FlatStyle.Flat;

            btnFilter.Cursor = Cursors.Hand;

            btnFilter.UseVisualStyleBackColor = false;

            btnFilter.TabIndex = 4;

            // ============================================
            // 10. Bảng danh sách sản phẩm
            // ============================================

            dgvProducts.Name = "dgvProducts";

            dgvProducts.Location = new Point(20, 280);

            dgvProducts.Size = new Size(600, 350);

            dgvProducts.BackgroundColor = Color.White;

            dgvProducts.BorderStyle =
                BorderStyle.FixedSingle;

            dgvProducts.AllowUserToAddRows = false;

            dgvProducts.AllowUserToDeleteRows = false;

            dgvProducts.ReadOnly = true;

            dgvProducts.MultiSelect = false;

            dgvProducts.RowHeadersVisible = false;

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.EnableHeadersVisualStyles = false;

            dgvProducts.ColumnHeadersDefaultCellStyle
                .BackColor = Color.FromArgb(27, 94, 32);

            dgvProducts.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            dgvProducts.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold);

            dgvProducts.ColumnHeadersDefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvProducts.ColumnHeadersHeight = 45;

            dgvProducts.RowTemplate.Height = 35;

            dgvProducts.AlternatingRowsDefaultCellStyle
                .BackColor = Color.Honeydew;

            dgvProducts.DefaultCellStyle
                .SelectionBackColor = Color.SeaGreen;

            dgvProducts.DefaultCellStyle
                .SelectionForeColor = Color.White;

            dgvProducts.GridColor = Color.LightGray;

            dgvProducts.TabIndex = 5;

            // ============================================
            // 11. Nhãn số lượng
            // ============================================

            lblQuantity.Name = "lblQuantity";

            lblQuantity.Text = "Số lượng:";

            lblQuantity.Location = new Point(20, 660);

            lblQuantity.AutoSize = true;

            lblQuantity.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            // ============================================
            // 12. Ô chọn số lượng
            // ============================================

            nudQuantity.Name = "nudQuantity";

            nudQuantity.Location = new Point(140, 655);

            nudQuantity.Size = new Size(140, 35);

            nudQuantity.Minimum = 1;

            nudQuantity.Maximum = 100000;

            nudQuantity.Value = 1;

            nudQuantity.Font = new Font(
                "Segoe UI", 12F);

            nudQuantity.TextAlign =
                HorizontalAlignment.Center;

            nudQuantity.TabIndex = 6;

            // ============================================
            // 13. Nút thêm vào giỏ hàng
            // ============================================

            btnAddToCart.Name = "btnAddToCart";

            btnAddToCart.Text = "THÊM VÀO GIỎ HÀNG";

            btnAddToCart.Location = new Point(300, 645);

            btnAddToCart.Size = new Size(320, 55);

            btnAddToCart.BackColor = Color.ForestGreen;

            btnAddToCart.ForeColor = Color.White;

            btnAddToCart.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            btnAddToCart.FlatStyle = FlatStyle.Flat;

            btnAddToCart.Cursor = Cursors.Hand;

            btnAddToCart.UseVisualStyleBackColor = false;

            btnAddToCart.TabIndex = 7;

            // ============================================
            // 14. Nhãn khách hàng
            // ============================================

            lblCustomer.Name = "lblCustomer";

            lblCustomer.Text = "Khách hàng:";

            lblCustomer.Location = new Point(650, 80);

            lblCustomer.AutoSize = true;

            lblCustomer.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            // ============================================
            // 15. ComboBox khách hàng
            // ============================================

            cboCustomer.Name = "cboCustomer";

            cboCustomer.Location = new Point(947, 77);

            cboCustomer.Size = new Size(313, 30);

            cboCustomer.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboCustomer.TabIndex = 8;

            // ============================================
            // 16. Tiêu đề giỏ hàng
            // ============================================

            lblCartTitle.Name = "lblCartTitle";

            lblCartTitle.Text = "GIỎ HÀNG";

            lblCartTitle.Location = new Point(650, 120);

            lblCartTitle.Size = new Size(610, 45);

            lblCartTitle.BackColor =
                Color.FromArgb(46, 125, 50);

            lblCartTitle.ForeColor = Color.White;

            lblCartTitle.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            lblCartTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // ============================================
            // 17. Bảng giỏ hàng
            // ============================================

            dgvCart.Name = "dgvCart";

            dgvCart.Location = new Point(650, 180);

            dgvCart.Size = new Size(610, 250);

            dgvCart.BackgroundColor = Color.White;

            dgvCart.BorderStyle =
                BorderStyle.FixedSingle;

            dgvCart.AllowUserToAddRows = false;

            dgvCart.AllowUserToDeleteRows = false;

            dgvCart.ReadOnly = true;

            dgvCart.MultiSelect = false;

            dgvCart.RowHeadersVisible = false;

            dgvCart.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCart.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCart.EnableHeadersVisualStyles = false;

            dgvCart.ColumnHeadersDefaultCellStyle
                .BackColor = Color.FromArgb(27, 94, 32);

            dgvCart.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            dgvCart.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold);

            dgvCart.ColumnHeadersDefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCart.ColumnHeadersHeight = 45;

            dgvCart.RowTemplate.Height = 35;

            dgvCart.AlternatingRowsDefaultCellStyle
                .BackColor = Color.Honeydew;

            dgvCart.DefaultCellStyle
                .SelectionBackColor = Color.SeaGreen;

            dgvCart.DefaultCellStyle
                .SelectionForeColor = Color.White;

            dgvCart.GridColor = Color.LightGray;

            dgvCart.TabIndex = 9;

            // ============================================
            // 18. Nút tăng số lượng
            // ============================================

            btnIncrease.Name = "btnIncrease";

            btnIncrease.Text = "+ Tăng";

            btnIncrease.Location = new Point(650, 445);

            btnIncrease.Size = new Size(130, 40);

            btnIncrease.BackColor = Color.ForestGreen;

            btnIncrease.ForeColor = Color.White;

            btnIncrease.FlatStyle = FlatStyle.Flat;

            btnIncrease.Cursor = Cursors.Hand;

            btnIncrease.UseVisualStyleBackColor = false;

            btnIncrease.TabIndex = 10;

            // ============================================
            // 19. Nút giảm số lượng
            // ============================================

            btnDecrease.Name = "btnDecrease";

            btnDecrease.Text = "- Giảm";

            btnDecrease.Location = new Point(790, 445);

            btnDecrease.Size = new Size(130, 40);

            btnDecrease.BackColor = Color.DarkOrange;

            btnDecrease.ForeColor = Color.White;

            btnDecrease.FlatStyle = FlatStyle.Flat;

            btnDecrease.Cursor = Cursors.Hand;

            btnDecrease.UseVisualStyleBackColor = false;

            btnDecrease.TabIndex = 11;

            // ============================================
            // 20. Nút xóa sản phẩm khỏi giỏ
            // ============================================

            btnRemove.Name = "btnRemove";

            btnRemove.Text = "Xóa sản phẩm";

            btnRemove.Location = new Point(930, 445);

            btnRemove.Size = new Size(155, 40);

            btnRemove.BackColor = Color.Firebrick;

            btnRemove.ForeColor = Color.White;

            btnRemove.FlatStyle = FlatStyle.Flat;

            btnRemove.Cursor = Cursors.Hand;

            btnRemove.UseVisualStyleBackColor = false;

            btnRemove.TabIndex = 12;

            // ============================================
            // 21. Nút xóa toàn bộ giỏ hàng
            // ============================================

            btnClearCart.Name = "btnClearCart";

            btnClearCart.Text = "Xóa giỏ hàng";

            btnClearCart.Location = new Point(1095, 445);

            btnClearCart.Size = new Size(165, 40);

            btnClearCart.BackColor = Color.DimGray;

            btnClearCart.ForeColor = Color.White;

            btnClearCart.FlatStyle = FlatStyle.Flat;

            btnClearCart.Cursor = Cursors.Hand;

            btnClearCart.UseVisualStyleBackColor = false;

            btnClearCart.TabIndex = 13;

            // ============================================
            // 22. Tổng số sản phẩm trong giỏ
            // ============================================

            lblCartCount.Name = "lblCartCount";

            lblCartCount.Text = "Tổng số lượng: 0";

            lblCartCount.Location = new Point(650, 495);

            lblCartCount.Size = new Size(610, 30);

            lblCartCount.ForeColor = Color.DarkGreen;

            lblCartCount.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            lblCartCount.TextAlign =
                ContentAlignment.MiddleLeft;

            // ============================================
            // 23. Nhãn tổng tiền
            // ============================================

            lblTotal.Name = "lblTotal";

            lblTotal.Text = "TỔNG TIỀN:";

            lblTotal.Location = new Point(650, 530);

            lblTotal.Size = new Size(220, 40);

            lblTotal.Font = new Font(
                "Segoe UI", 13F, FontStyle.Bold);

            lblTotal.ForeColor = Color.DarkGreen;

            lblTotal.TextAlign =
                ContentAlignment.MiddleLeft;

            // ============================================
            // 24. Giá trị tổng tiền
            // ============================================

            lblTotalAmount.Name = "lblTotalAmount";

            lblTotalAmount.Text = "0 VNĐ";

            lblTotalAmount.Location = new Point(875, 530);

            lblTotalAmount.Size = new Size(385, 40);

            lblTotalAmount.ForeColor = Color.Red;

            lblTotalAmount.Font = new Font(
                "Segoe UI", 16F, FontStyle.Bold);

            lblTotalAmount.TextAlign =
                ContentAlignment.MiddleRight;

            // ============================================
            // 25. Nhãn tiền khách đưa
            // ============================================

            lblCash.Name = "lblCash";

            lblCash.Text = "Tiền khách đưa:";

            lblCash.Location = new Point(650, 580);

            lblCash.Size = new Size(210, 35);

            lblCash.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            lblCash.TextAlign =
                ContentAlignment.MiddleLeft;

            // ============================================
            // 26. Ô nhập tiền khách đưa
            // ============================================

            txtCash.Name = "txtCash";

            txtCash.Location = new Point(875, 580);

            txtCash.Size = new Size(385, 35);

            txtCash.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            txtCash.TextAlign = HorizontalAlignment.Right;

            txtCash.PlaceholderText = "Nhập số tiền";

            txtCash.MaxLength = 16;

            txtCash.TabIndex = 14;

            // ============================================
            // 27. Nhãn tiền thừa
            // ============================================

            lblChange.Name = "lblChange";

            lblChange.Text = "Tiền thừa:";

            lblChange.Location = new Point(650, 625);

            lblChange.Size = new Size(210, 35);

            lblChange.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            lblChange.TextAlign =
                ContentAlignment.MiddleLeft;

            // ============================================
            // 28. Giá trị tiền thừa
            // ============================================

            lblChangeAmount.Name = "lblChangeAmount";

            lblChangeAmount.Text = "0 VNĐ";

            lblChangeAmount.Location = new Point(875, 625);

            lblChangeAmount.Size = new Size(385, 35);

            lblChangeAmount.ForeColor = Color.DarkBlue;

            lblChangeAmount.Font = new Font(
                "Segoe UI", 14F, FontStyle.Bold);

            lblChangeAmount.TextAlign =
                ContentAlignment.MiddleRight;

            // ============================================
            // 29. Nút thanh toán
            // ============================================

            btnCheckout.Name = "btnCheckout";

            btnCheckout.Text = "THANH TOÁN (F9)";

            btnCheckout.Location = new Point(650, 675);

            btnCheckout.Size = new Size(610, 60);

            btnCheckout.BackColor =
                Color.FromArgb(27, 94, 32);

            btnCheckout.ForeColor = Color.White;

            btnCheckout.Font = new Font(
                "Segoe UI", 16F, FontStyle.Bold);

            btnCheckout.FlatStyle = FlatStyle.Flat;

            btnCheckout.Cursor = Cursors.Hand;

            btnCheckout.UseVisualStyleBackColor = false;

            btnCheckout.TabIndex = 15;

            // ============================================
            // 30. Cấu hình Form bán hàng
            // ============================================

            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1280, 760);

            BackColor = Color.FromArgb(245, 250, 245);

            Font = new Font("Segoe UI", 10F);

            Name = "FormPOS";

            Text = "Đà Lạt Farm - Bán hàng tại quầy";

            StartPosition = FormStartPosition.CenterScreen;

            FormBorderStyle = FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            AutoScroll = true;

            // Thêm Label vào Form
            Controls.Add(lblTitle);
            Controls.Add(lblEmployee);
            Controls.Add(lblProductTitle);
            Controls.Add(lblCartTitle);
            Controls.Add(lblCustomer);
            Controls.Add(lblCategory);
            Controls.Add(lblQuantity);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalAmount);
            Controls.Add(lblCash);
            Controls.Add(lblChange);
            Controls.Add(lblChangeAmount);
            Controls.Add(lblCartCount);

            // Thêm TextBox
            Controls.Add(txtKeyword);
            Controls.Add(txtCash);

            // Thêm ComboBox
            Controls.Add(txtCustomerPhone);
            Controls.Add(cboCustomer);
            Controls.Add(cboCategory);

            // Thêm NumericUpDown
            Controls.Add(nudQuantity);

            // Thêm các Button
            Controls.Add(btnSearch);
            Controls.Add(btnLoad);
            Controls.Add(btnFilter);
            Controls.Add(btnAddToCart);
            Controls.Add(btnIncrease);
            Controls.Add(btnDecrease);
            Controls.Add(btnRemove);
            Controls.Add(btnClearCart);
            Controls.Add(btnCheckout);

            // Thêm bảng dữ liệu
            Controls.Add(dgvProducts);
            Controls.Add(dgvCart);

            ((System.ComponentModel.ISupportInitialize)
                nudQuantity).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                dgvProducts).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                dgvCart).EndInit();

            ResumeLayout(false);

            PerformLayout();
        }

        #endregion

        // ============================================
        // Khai báo Label
        // ============================================

        private Label lblTitle;
        private Label lblEmployee;
        private Label lblProductTitle;
        private Label lblCartTitle;
        private Label lblCustomer;
        private Label lblCategory;
        private Label lblQuantity;
        private Label lblTotal;
        private Label lblTotalAmount;
        private Label lblCash;
        private Label lblChange;
        private Label lblChangeAmount;
        private Label lblCartCount;

        // ============================================
        // Khai báo TextBox
        // ============================================

        private TextBox txtKeyword;
        private TextBox txtCash;

        // ============================================
        // Khai báo ComboBox
        // ============================================

        private TextBox txtCustomerPhone;
        private ComboBox cboCustomer;
        private ComboBox cboCategory;

        // ============================================
        // Khai báo ô số lượng
        // ============================================

        private NumericUpDown nudQuantity;

        // ============================================
        // Khai báo Button
        // ============================================

        private Button btnSearch;
        private Button btnLoad;
        private Button btnFilter;
        private Button btnAddToCart;
        private Button btnIncrease;
        private Button btnDecrease;
        private Button btnRemove;
        private Button btnClearCart;
        private Button btnCheckout;

        // ============================================
        // Khai báo DataGridView
        // ============================================

        private DataGridView dgvProducts;
        private DataGridView dgvCart;
    }
}