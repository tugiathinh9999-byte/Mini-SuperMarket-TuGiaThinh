using static MiniSupermarket.WinForms.UITheme;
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

        // Quyền quản lý sản phẩm
        private bool CanManageProducts =>
            SessionManager.CurrentRole is "Admin" or "Warehouse";

        // Khởi tạo Form
        private readonly Label[] totals = Enumerable.Range(0, 4).Select(_ => Caption("—")).ToArray();

        private void BuildWorkspace()
        {
            Prepare(this, 1000, 545);
            var cards = Table([-1, -1, -1, -1], [-100],
                Metric("Tổng sản phẩm", totals[0], "Product", Primary, Mint),
                Metric("Còn hàng", totals[1], "Check", Info, Hex("E6F1FE")),
                Metric("Sắp hết hàng", totals[2], "Warning", Warning, Hex("FFF1DC")),
                Metric("Hết hàng", totals[3], "Product", Danger, Hex("FDEBEC")));
            var create = new Button();
            var filter = Table([-100, 62, 105, 115], [-100], Field(cboFilterCategory),
                Style(btnFilter, "Lọc"), Style(btnLowStock, "Sắp hết"), Style(btnOutOfStock, "Hết hàng"));
            var tools = Tools("sản phẩm", "Tên hoặc mã vạch…", txtKeyword, btnSearch, create, btnLoad, filter, 446);
            var fields = Inputs(("Mã sản phẩm", txtId), ("Mã vạch", txtBarcode), ("Tên sản phẩm", txtProductName),
                ("Nhóm hàng", cboCategory), ("Giá bán (₫)", txtPrice), ("Tồn kho", txtStockQuantity));
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "StockStatus", ReadOnly = true });
            Management(this, cards, tools, dgvProducts, create, btnAdd, btnUpdate, btnDelete, ClearInputs, fields, 132,
                Table([135, -100], [-100], Style(btnClear, "Làm mới", "Load")));
        }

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
            BuildWorkspace();
        }

        // 1. Khởi chạy Form
        private async void FormProductManagement_Load(
            object? sender, EventArgs e)
        {
            ApplyPermissions();

            await LoadCategoriesAsync();
            await LoadDataAsync();
        }

        // 2. Phân quyền quản lý sản phẩm
        private void ApplyPermissions()
        {
            btnAdd.Enabled = CanManageProducts;
            btnUpdate.Enabled = CanManageProducts;
            btnDelete.Enabled = CanManageProducts;

            txtId.ReadOnly = true;
            txtBarcode.ReadOnly = !CanManageProducts;
            txtProductName.ReadOnly = !CanManageProducts;
            txtPrice.ReadOnly = !CanManageProducts;
            txtStockQuantity.ReadOnly = !CanManageProducts;

            cboCategory.Enabled = CanManageProducts;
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
                RetailDialog.Show(
                    "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden)
            {
                RetailDialog.Show(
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

            RetailDialog.Show(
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
                RetailDialog.Show(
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

                if (endpoint == "Products")
                {
                    totals[0].Text = products.Count.ToString();
                    totals[1].Text = products.Count(p => p.StockQuantity > 10).ToString();
                    totals[2].Text = products.Count(p => p.StockQuantity is > 0 and <= 10).ToString();
                    totals[3].Text = products.Count(p => p.StockQuantity == 0).ToString();
                }
                dgvProducts.DataSource = products;

                FormatDataGridView();

                dgvProducts.ClearSelection();

                ClearInputs();

                Text = $"Đà Lạt Farm - Quản lý sản phẩm " +
                       $"({products.Count} sản phẩm)";

                if (products.Count == 0)
                {
                    RetailDialog.Show(
                        "Không có sản phẩm phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show(
                    "Lỗi tải sản phẩm: " + ex.Message);
            }
        }

        // 7. Định dạng bảng sản phẩm
        private void FormatDataGridView()
        {
            dgvProducts.Columns["CategoryId"]!.Visible = false;
            Columns(dgvProducts);
            dgvProducts.Columns["CategoryName"]!.DisplayIndex = 3;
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
                RetailDialog.Show("Vui lòng nhập mã vạch!");

                txtBarcode.Focus();
                return false;
            }

            // Kiểm tra tên sản phẩm
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                RetailDialog.Show("Vui lòng nhập tên sản phẩm!");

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
                RetailDialog.Show(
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
                RetailDialog.Show(
                    "Số lượng tồn kho phải là số nguyên không âm!");

                txtStockQuantity.Focus();
                return false;
            }

            // Kiểm tra nhóm hàng
            if (cboCategory.SelectedValue is not int selectedId)
            {
                RetailDialog.Show("Vui lòng chọn nhóm hàng!");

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
            if (!CanManageProducts)
            {
                RetailDialog.Show("Bạn không có quyền thêm sản phẩm!");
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
                    RetailDialog.Show(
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
                RetailDialog.Show(
                    "Lỗi thêm sản phẩm: " + ex.Message);
            }
            finally
            {
                btnAdd.Enabled = CanManageProducts;
            }
        }

        // 12. Cập nhật sản phẩm
        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            if (!CanManageProducts)
            {
                RetailDialog.Show("Bạn không có quyền sửa sản phẩm!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                RetailDialog.Show(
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
                    RetailDialog.Show(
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
                RetailDialog.Show(
                    "Lỗi cập nhật sản phẩm: " + ex.Message);
            }
            finally
            {
                btnUpdate.Enabled = CanManageProducts;
            }
        }

        // 13. Xóa sản phẩm
        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            if (!CanManageProducts)
            {
                RetailDialog.Show("Bạn không có quyền xóa sản phẩm!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                RetailDialog.Show(
                    "Vui lòng chọn sản phẩm cần xóa!");

                return;
            }

            var result = RetailDialog.Show(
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
                    RetailDialog.Show(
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
                RetailDialog.Show(
                    "Lỗi xóa sản phẩm: " + ex.Message);
            }
            finally
            {
                btnDelete.Enabled = CanManageProducts;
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
                RetailDialog.Show(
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