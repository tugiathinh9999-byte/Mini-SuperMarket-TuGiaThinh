using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        // Kết nối Web API
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7267/api/")
        };

        // Kiểm tra quyền Admin
        private bool IsAdmin =>
            SessionManager.CurrentRole == "Admin";

        // Khởi tạo Form
        public FormProductManagement()
        {
            InitializeComponent();

            // Đăng ký sự kiện
            Load += FormProductManagement_Load;

            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnFilter.Click += btnFilter_Click;
            btnOutOfStock.Click += btnOutOfStock_Click;
            btnLowStock.Click += btnLowStock_Click;

            dgvProducts.CellClick += dgvProducts_CellClick;
        }

        // 1. Khởi chạy Form
        private async void FormProductManagement_Load(
            object? sender, EventArgs e)
        {
            ApplyPermissions();

            await LoadCategoriesAsync();
            await LoadDataAsync();
        }

        // 2. Phân quyền Admin và Cashier
        private void ApplyPermissions()
        {
            btnAdd.Enabled = IsAdmin;
            btnUpdate.Enabled = IsAdmin;
            btnDelete.Enabled = IsAdmin;

            txtId.ReadOnly = true;
            txtBarcode.ReadOnly = !IsAdmin;
            txtProductName.ReadOnly = !IsAdmin;
            txtPrice.ReadOnly = !IsAdmin;
            txtStockQuantity.ReadOnly = !IsAdmin;

            cboCategory.Enabled = IsAdmin;
        }

        // 3. Gửi yêu cầu API kèm JWT Token
        private async Task<HttpResponseMessage> SendApiAsync(
            HttpMethod method,
            string endpoint,
            object? data = null)
        {
            if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                throw new Exception(
                    "Bạn chưa đăng nhập hệ thống!");
            }

            using var request =
                new HttpRequestMessage(method, endpoint);

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken);

            if (data != null)
            {
                request.Content = JsonContent.Create(data);
            }

            return await _client.SendAsync(request);
        }

        // 4. Xử lý thông báo lỗi từ API
        private async Task ShowApiErrorAsync(
            HttpResponseMessage response)
        {
            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                MessageBox.Show(
                    "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden)
            {
                MessageBox.Show(
                    "Bạn không có quyền thực hiện chức năng này!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string json =
                await response.Content.ReadAsStringAsync();

            string message =
                $"Lỗi API: {(int)response.StatusCode}";

            try
            {
                using var doc = JsonDocument.Parse(json);

                if (doc.RootElement.ValueKind ==
                    JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty(
                        "message", out var error))
                {
                    message = error.GetString() ?? message;
                }
            }
            catch (JsonException)
            {
                // Giữ thông báo lỗi mặc định
            }

            MessageBox.Show(
                message,
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // 5. Tải danh sách nhóm hàng vào ComboBox
        private async Task LoadCategoriesAsync()
        {
            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get, "Categories");

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);
                    return;
                }

                var categories = await response.Content
                    .ReadFromJsonAsync<List<CategoryDto>>()
                    ?? new List<CategoryDto>();

                // ComboBox thêm và sửa sản phẩm
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
                cboCategory.DataSource = categories.ToList();
                cboCategory.SelectedIndex = -1;

                // ComboBox lọc nhóm hàng
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
                cboFilterCategory.DataSource = categories.ToList();
                cboFilterCategory.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải nhóm hàng: " + ex.Message);
            }
        }

        // 6. Tải danh sách sản phẩm
        private async Task LoadDataAsync(
            string endpoint = "Products")
        {
            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get, endpoint);

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);
                    return;
                }

                var products = await response.Content
                    .ReadFromJsonAsync<List<ProductDto>>()
                    ?? new List<ProductDto>();

                dgvProducts.DataSource = products;

                FormatDataGridView();

                dgvProducts.ClearSelection();

                ClearInputs();

                Text = $"Đà Lạt Farm - Quản lý sản phẩm " +
                       $"({products.Count} sản phẩm)";

                if (products.Count == 0)
                {
                    MessageBox.Show(
                        "Không có sản phẩm phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải sản phẩm: " + ex.Message);
            }
        }

        // 7. Định dạng bảng sản phẩm
        private void FormatDataGridView()
        {
            if (dgvProducts.Columns.Count == 0)
                return;

            dgvProducts.Columns["ProductId"]!.HeaderText =
                "Mã SP";

            dgvProducts.Columns["Barcode"]!.HeaderText =
                "Mã vạch";

            dgvProducts.Columns["ProductName"]!.HeaderText =
                "Tên sản phẩm";

            dgvProducts.Columns["Price"]!.HeaderText =
                "Giá bán (VNĐ)";

            dgvProducts.Columns["StockQuantity"]!.HeaderText =
                "Tồn kho";

            dgvProducts.Columns["CategoryName"]!.HeaderText =
                "Nhóm hàng";

            // Ẩn mã nhóm hàng
            dgvProducts.Columns["CategoryId"]!.Visible = false;

            // Định dạng tiền Việt Nam
            dgvProducts.Columns["Price"]!
                .DefaultCellStyle.Format = "#,##0.##";

            dgvProducts.Columns["Price"]!
                .DefaultCellStyle.FormatProvider =
                CultureInfo.GetCultureInfo("vi-VN");

            // Điều chỉnh độ rộng cột
            dgvProducts.Columns["ProductId"]!.FillWeight = 55;

            dgvProducts.Columns["Barcode"]!.FillWeight = 120;

            dgvProducts.Columns["ProductName"]!.FillWeight = 180;

            dgvProducts.Columns["Price"]!.FillWeight = 100;

            dgvProducts.Columns["StockQuantity"]!.FillWeight = 80;

            dgvProducts.Columns["CategoryName"]!.FillWeight = 120;

            // Cảnh báo màu theo số lượng tồn kho
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.DataBoundItem is ProductDto product)
                {
                    // Hết hàng - màu đỏ
                    if (product.StockQuantity == 0)
                    {
                        row.DefaultCellStyle.BackColor =
                            Color.MistyRose;

                        row.DefaultCellStyle.ForeColor =
                            Color.DarkRed;
                    }

                    // Sắp hết hàng - màu vàng
                    else if (product.StockQuantity <= 10)
                    {
                        row.DefaultCellStyle.BackColor =
                            Color.LightYellow;

                        row.DefaultCellStyle.ForeColor =
                            Color.DarkOrange;
                    }
                }
            }
        }

        // 8. Nút tải dữ liệu
        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            txtKeyword.Clear();

            await LoadCategoriesAsync();
            await LoadDataAsync();
        }

        // 9. Chọn sản phẩm trong DataGridView
        private void dgvProducts_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProducts.Rows[e.RowIndex].DataBoundItem
                is ProductDto product)
            {
                txtId.Text = product.ProductId.ToString();

                txtBarcode.Text = product.Barcode;

                txtProductName.Text = product.ProductName;

                txtPrice.Text = product.Price.ToString("0.##");

                txtStockQuantity.Text =
                    product.StockQuantity.ToString();

                cboCategory.SelectedValue =
                    product.CategoryId;
            }
        }

        // 10. Kiểm tra dữ liệu nhập
        private bool ValidateInput(
            out decimal price,
            out int stockQuantity,
            out int categoryId)
        {
            price = 0;
            stockQuantity = 0;
            categoryId = 0;

            // Kiểm tra mã vạch
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                MessageBox.Show("Vui lòng nhập mã vạch!");

                txtBarcode.Focus();
                return false;
            }

            // Kiểm tra tên sản phẩm
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm!");

                txtProductName.Focus();
                return false;
            }

            // Kiểm tra giá bán
            if (!decimal.TryParse(
                    txtPrice.Text.Trim(),
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.CurrentCulture,
                    out price)
                || price <= 0
                || price >= 10000000000000000m
                || decimal.Round(price, 2) != price)
            {
                MessageBox.Show(
                    "Giá bán phải lớn hơn 0 và có tối đa 2 số lẻ!" +
                    "\nVí dụ: 35000");

                txtPrice.Focus();
                return false;
            }

            // Kiểm tra số lượng tồn kho
            if (!int.TryParse(
                    txtStockQuantity.Text.Trim(),
                    out stockQuantity)
                || stockQuantity < 0)
            {
                MessageBox.Show(
                    "Số lượng tồn kho phải là số nguyên không âm!");

                txtStockQuantity.Focus();
                return false;
            }

            // Kiểm tra nhóm hàng
            if (cboCategory.SelectedValue is not int selectedId)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!");

                cboCategory.Focus();
                return false;
            }

            categoryId = selectedId;

            return true;
        }

        // 11. Thêm sản phẩm
        private async void btnAdd_Click(
            object? sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền thêm sản phẩm!");
                return;
            }

            if (!ValidateInput(
                out decimal price,
                out int stockQuantity,
                out int categoryId))
            {
                return;
            }

            var product = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = price,
                StockQuantity = stockQuantity,
                CategoryId = categoryId
            };

            try
            {
                btnAdd.Enabled = false;

                using var response = await SendApiAsync(
                    HttpMethod.Post,
                    "Products",
                    product);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm sản phẩm thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearInputs();

                    await LoadDataAsync();
                }
                else
                {
                    await ShowApiErrorAsync(response);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm sản phẩm: " + ex.Message);
            }
            finally
            {
                btnAdd.Enabled = IsAdmin;
            }
        }

        // 12. Cập nhật sản phẩm
        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền sửa sản phẩm!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần sửa!");

                return;
            }

            if (!ValidateInput(
                out decimal price,
                out int stockQuantity,
                out int categoryId))
            {
                return;
            }

            var product = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = price,
                StockQuantity = stockQuantity,
                CategoryId = categoryId
            };

            try
            {
                btnUpdate.Enabled = false;

                using var response = await SendApiAsync(
                    HttpMethod.Put,
                    $"Products/{id}",
                    product);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật sản phẩm thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearInputs();

                    await LoadDataAsync();
                }
                else
                {
                    await ShowApiErrorAsync(response);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật sản phẩm: " + ex.Message);
            }
            finally
            {
                btnUpdate.Enabled = IsAdmin;
            }
        }

        // 13. Xóa sản phẩm
        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                MessageBox.Show("Bạn không có quyền xóa sản phẩm!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần xóa!");

                return;
            }

            var result = MessageBox.Show(
                $"Bạn có chắc muốn xóa sản phẩm mã {id} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            try
            {
                btnDelete.Enabled = false;

                using var response = await SendApiAsync(
                    HttpMethod.Delete,
                    $"Products/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa sản phẩm thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearInputs();

                    await LoadDataAsync();
                }
                else
                {
                    await ShowApiErrorAsync(response);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa sản phẩm: " + ex.Message);
            }
            finally
            {
                btnDelete.Enabled = IsAdmin;
            }
        }

        // 14. Tìm kiếm sản phẩm
        private async void btnSearch_Click(
            object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            cboFilterCategory.SelectedIndex = -1;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }

            await LoadDataAsync(
                $"Products/search?keyword=" +
                Uri.EscapeDataString(keyword));
        }

        // 15. Lọc sản phẩm theo nhóm hàng
        private async void btnFilter_Click(
            object? sender, EventArgs e)
        {
            if (cboFilterCategory.SelectedValue
                is not int categoryId)
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần lọc!");

                return;
            }

            txtKeyword.Clear();

            await LoadDataAsync(
                $"Products/category/{categoryId}");
        }

        // 16. Hiển thị sản phẩm hết hàng
        private async void btnOutOfStock_Click(
            object? sender, EventArgs e)
        {
            txtKeyword.Clear();

            cboFilterCategory.SelectedIndex = -1;

            await LoadDataAsync(
                "Products/out-of-stock");
        }

        // 17. Hiển thị sản phẩm sắp hết hàng
        private async void btnLowStock_Click(
            object? sender, EventArgs e)
        {
            txtKeyword.Clear();

            cboFilterCategory.SelectedIndex = -1;

            await LoadDataAsync(
                "Products/low-stock?threshold=10");
        }

        // 18. Làm mới giao diện
        private async void btnClear_Click(
            object? sender, EventArgs e)
        {
            ClearInputs();

            txtKeyword.Clear();

            cboFilterCategory.SelectedIndex = -1;

            dgvProducts.ClearSelection();

            await LoadDataAsync();
        }

        // 19. Xóa nội dung các ô nhập liệu
        private void ClearInputs()
        {
            txtId.Clear();

            txtBarcode.Clear();

            txtProductName.Clear();

            txtPrice.Clear();

            txtStockQuantity.Clear();

            cboCategory.SelectedIndex = -1;
        }
    }

    // DTO nhận dữ liệu sản phẩm từ Web API
    public class ProductDto
    {
        public int ProductId { get; set; }

        public string Barcode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;
    }
}