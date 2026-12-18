namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            lblBarcode = new Label();
            lblProductName = new Label();
            lblPrice = new Label();
            lblStock = new Label();
            lblCategory = new Label();

            txtId = new TextBox();
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            txtPrice = new TextBox();
            txtStockQuantity = new TextBox();
            txtKeyword = new TextBox();

            cboCategory = new ComboBox();
            cboFilterCategory = new ComboBox();

            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();
            btnFilter = new Button();
            btnOutOfStock = new Button();
            btnLowStock = new Button();

            dgvProducts = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvProducts)
                .BeginInit();

            SuspendLayout();

            // Tiêu đề
            lblTitle.BackColor = Color.FromArgb(27, 94, 32);
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Size = new Size(1150, 70);
            lblTitle.Text = "ĐÀ LẠT FARM - QUẢN LÝ SẢN PHẨM";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Name = "lblTitle";

            // Mã sản phẩm
            lblId.Text = "Mã sản phẩm:";
            lblId.Location = new Point(25, 100);
            lblId.AutoSize = true;

            txtId.Name = "txtId";
            txtId.Location = new Point(180, 96);
            txtId.Size = new Size(330, 30);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.Gainsboro;

            // Mã vạch
            lblBarcode.Text = "Mã vạch:";
            lblBarcode.Location = new Point(25, 150);
            lblBarcode.AutoSize = true;

            txtBarcode.Name = "txtBarcode";
            txtBarcode.Location = new Point(180, 146);
            txtBarcode.Size = new Size(330, 30);
            txtBarcode.MaxLength = 50;

            // Tên sản phẩm
            lblProductName.Text = "Tên sản phẩm:";
            lblProductName.Location = new Point(25, 200);
            lblProductName.AutoSize = true;

            txtProductName.Name = "txtProductName";
            txtProductName.Location = new Point(180, 196);
            txtProductName.Size = new Size(330, 30);
            txtProductName.MaxLength = 150;

            // Giá bán
            lblPrice.Text = "Giá bán (VNĐ):";
            lblPrice.Location = new Point(570, 100);
            lblPrice.AutoSize = true;

            txtPrice.Name = "txtPrice";
            txtPrice.Location = new Point(740, 96);
            txtPrice.Size = new Size(375, 30);

            // Số lượng tồn kho
            lblStock.Text = "Số lượng tồn:";
            lblStock.Location = new Point(570, 150);
            lblStock.AutoSize = true;

            txtStockQuantity.Name = "txtStockQuantity";
            txtStockQuantity.Location = new Point(740, 146);
            txtStockQuantity.Size = new Size(375, 30);

            // Nhóm hàng
            lblCategory.Text = "Nhóm hàng:";
            lblCategory.Location = new Point(570, 200);
            lblCategory.AutoSize = true;

            cboCategory.Name = "cboCategory";
            cboCategory.Location = new Point(740, 196);
            cboCategory.Size = new Size(375, 30);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // Nút tải dữ liệu
            btnLoad.Name = "btnLoad";
            btnLoad.Text = "Tải dữ liệu";
            btnLoad.Location = new Point(25, 255);
            btnLoad.Size = new Size(160, 45);
            btnLoad.BackColor = Color.SteelBlue;
            btnLoad.ForeColor = Color.White;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Cursor = Cursors.Hand;

            // Nút thêm
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(200, 255);
            btnAdd.Size = new Size(130, 45);
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Cursor = Cursors.Hand;

            // Nút sửa
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(345, 255);
            btnUpdate.Size = new Size(140, 45);
            btnUpdate.BackColor = Color.DarkOrange;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Cursor = Cursors.Hand;

            // Nút xóa
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(500, 255);
            btnDelete.Size = new Size(120, 45);
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Cursor = Cursors.Hand;

            // Nút làm mới
            btnClear.Name = "btnClear";
            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(635, 255);
            btnClear.Size = new Size(135, 45);
            btnClear.BackColor = Color.DimGray;
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Cursor = Cursors.Hand;

            // Nút hết hàng
            btnOutOfStock.Name = "btnOutOfStock";
            btnOutOfStock.Text = "Hết hàng";
            btnOutOfStock.Location = new Point(785, 255);
            btnOutOfStock.Size = new Size(145, 45);
            btnOutOfStock.BackColor = Color.Crimson;
            btnOutOfStock.ForeColor = Color.White;
            btnOutOfStock.FlatStyle = FlatStyle.Flat;
            btnOutOfStock.Cursor = Cursors.Hand;

            // Nút sắp hết hàng
            btnLowStock.Name = "btnLowStock";
            btnLowStock.Text = "Sắp hết hàng";
            btnLowStock.Location = new Point(945, 255);
            btnLowStock.Size = new Size(170, 45);
            btnLowStock.BackColor = Color.DarkGoldenrod;
            btnLowStock.ForeColor = Color.White;
            btnLowStock.FlatStyle = FlatStyle.Flat;
            btnLowStock.Cursor = Cursors.Hand;

            // Ô tìm kiếm
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Location = new Point(25, 330);
            txtKeyword.Size = new Size(370, 30);
            txtKeyword.PlaceholderText =
                "Nhập tên sản phẩm hoặc mã vạch...";

            // Nút tìm kiếm
            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Location = new Point(410, 325);
            btnSearch.Size = new Size(150, 40);
            btnSearch.BackColor = Color.SeaGreen;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Cursor = Cursors.Hand;

            // ComboBox lọc nhóm hàng
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Location = new Point(590, 330);
            cboFilterCategory.Size = new Size(355, 30);
            cboFilterCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Nút lọc nhóm hàng
            btnFilter.Name = "btnFilter";
            btnFilter.Text = "Lọc nhóm hàng";
            btnFilter.Location = new Point(960, 325);
            btnFilter.Size = new Size(155, 40);
            btnFilter.BackColor = Color.SeaGreen;
            btnFilter.ForeColor = Color.White;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Cursor = Cursors.Hand;

            // Bảng danh sách sản phẩm
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Location = new Point(25, 390);
            dgvProducts.Size = new Size(1090, 345);

            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.FixedSingle;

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

            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(27, 94, 32);

            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvProducts.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvProducts.ColumnHeadersHeight = 45;
            dgvProducts.RowTemplate.Height = 35;

            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor =
                Color.Honeydew;

            dgvProducts.DefaultCellStyle.SelectionBackColor =
                Color.SeaGreen;

            dgvProducts.DefaultCellStyle.SelectionForeColor =
                Color.White;

            // Cấu hình Form
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1150, 760);
            BackColor = Color.FromArgb(245, 250, 245);
            Font = new Font("Segoe UI", 10F);

            Name = "FormProductManagement";
            Text = "Đà Lạt Farm - Quản lý sản phẩm";

            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoScroll = true;

            Controls.Add(lblTitle);
            Controls.Add(lblId);
            Controls.Add(lblBarcode);
            Controls.Add(lblProductName);
            Controls.Add(lblPrice);
            Controls.Add(lblStock);
            Controls.Add(lblCategory);

            Controls.Add(txtId);
            Controls.Add(txtBarcode);
            Controls.Add(txtProductName);
            Controls.Add(txtPrice);
            Controls.Add(txtStockQuantity);
            Controls.Add(txtKeyword);

            Controls.Add(cboCategory);
            Controls.Add(cboFilterCategory);

            Controls.Add(btnLoad);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(btnFilter);
            Controls.Add(btnOutOfStock);
            Controls.Add(btnLowStock);

            Controls.Add(dgvProducts);

            ((System.ComponentModel.ISupportInitialize)dgvProducts)
                .EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblId;
        private Label lblBarcode;
        private Label lblProductName;
        private Label lblPrice;
        private Label lblStock;
        private Label lblCategory;

        private TextBox txtId;
        private TextBox txtBarcode;
        private TextBox txtProductName;
        private TextBox txtPrice;
        private TextBox txtStockQuantity;
        private TextBox txtKeyword;

        private ComboBox cboCategory;
        private ComboBox cboFilterCategory;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Button btnFilter;
        private Button btnOutOfStock;
        private Button btnLowStock;

        private DataGridView dgvProducts;
    }
}