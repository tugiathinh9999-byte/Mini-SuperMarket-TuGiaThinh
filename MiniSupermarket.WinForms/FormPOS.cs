using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        // Kết nối Web API
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7267/api/")
        };

        // Danh sách sản phẩm trong giỏ hàng
        private readonly List<CartItemDto> _cart = new();

        // Định dạng tiền Việt Nam
        private readonly CultureInfo _culture =
            CultureInfo.GetCultureInfo("vi-VN");

        // Kiểm tra trạng thái thanh toán
        private bool _isCheckingOut = false;

        // Khởi tạo Form
        public FormPOS()
        {
            InitializeComponent();

            // Đăng ký sự kiện
            Load += FormPOS_Load;

            btnLoad.Click += btnLoad_Click;

            btnSearch.Click += btnSearch_Click;

            btnFilter.Click += btnFilter_Click;

            btnAddToCart.Click += btnAddToCart_Click;

            btnIncrease.Click += btnIncrease_Click;

            btnDecrease.Click += btnDecrease_Click;

            btnRemove.Click += btnRemove_Click;

            btnClearCart.Click += btnClearCart_Click;

            btnCheckout.Click += btnCheckout_Click;

            txtCash.TextChanged += txtCash_TextChanged;

            txtCash.KeyPress += txtCash_KeyPress;

            dgvProducts.CellDoubleClick +=
                dgvProducts_CellDoubleClick;

            FormClosing += FormPOS_FormClosing;
        }

        // ============================================
        // 1. Khởi chạy Form bán hàng
        // ============================================

        private async void FormPOS_Load(
            object? sender, EventArgs e)
        {
            // Kiểm tra đăng nhập
            if (string.IsNullOrWhiteSpace(
                SessionManager.JwtToken))
            {
                MessageBox.Show(
                    "Vui lòng đăng nhập hệ thống!");

                Close();
                return;
            }

            // Kiểm tra quyền
            if (SessionManager.CurrentRole != "Admin" &&
                SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show(
                    "Bạn không có quyền bán hàng!");

                Close();
                return;
            }

            // Tải dữ liệu
            await LoadEmployeeAsync();

            await LoadCustomersAsync();

            await LoadCategoriesAsync();

            await LoadProductsAsync();

            RefreshCart();
        }

        // ============================================
        // 2. Gửi yêu cầu API kèm JWT Token
        // ============================================

        private async Task<HttpResponseMessage> SendApiAsync(
            HttpMethod method,
            string endpoint,
            object? data = null)
        {
            if (string.IsNullOrWhiteSpace(
                SessionManager.JwtToken))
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

        // ============================================
        // 3. Xử lý thông báo lỗi API
        // ============================================

        private async Task ShowApiErrorAsync(
            HttpResponseMessage response)
        {
            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                MessageBox.Show(
                    "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại!",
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

            string json = await response.Content
                .ReadAsStringAsync();

            string message =
                $"Lỗi API: {(int)response.StatusCode}";

            try
            {
                using var doc = JsonDocument.Parse(json);

                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.Object &&
                    root.TryGetProperty(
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

        // ============================================
        // 4. Lấy thông tin nhân viên đăng nhập
        // GET /api/Auth/profile
        // ============================================

        private async Task LoadEmployeeAsync()
        {
            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    "Auth/profile");

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);

                    lblEmployee.Text =
                        "Nhân viên: Chưa xác định";

                    return;
                }

                var employee = await response.Content
                    .ReadFromJsonAsync<POSEmployeeDto>();

                if (employee != null)
                {
                    lblEmployee.Text =
                        $"Nhân viên: {employee.FullName} " +
                        $"({employee.Role})";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải thông tin nhân viên: "
                    + ex.Message);
            }
        }

        // ============================================
        // 5. Tải danh sách khách hàng
        // GET /api/Customers
        // ============================================

        private async Task LoadCustomersAsync()
        {
            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    "Customers");

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);
                    return;
                }

                var customers = await response.Content
                    .ReadFromJsonAsync<List<POSCustomerDto>>()
                    ?? new List<POSCustomerDto>();

                cboCustomer.DisplayMember = "DisplayName";

                cboCustomer.ValueMember = "CustomerId";

                cboCustomer.DataSource = customers;

                cboCustomer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải khách hàng: " + ex.Message);
            }
        }

        // ============================================
        // 6. Tải danh sách nhóm hàng
        // GET /api/Categories
        // ============================================

        private async Task LoadCategoriesAsync()
        {
            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    "Categories");

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);
                    return;
                }

                var categories = await response.Content
                    .ReadFromJsonAsync<List<CategoryDto>>()
                    ?? new List<CategoryDto>();

                // Thêm lựa chọn tất cả nhóm hàng
                categories.Insert(0, new CategoryDto
                {
                    CategoryId = 0,
                    CategoryName = "Tất cả nhóm hàng"
                });

                cboCategory.DisplayMember = "CategoryName";

                cboCategory.ValueMember = "CategoryId";

                cboCategory.DataSource = categories;

                cboCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải nhóm hàng: " + ex.Message);
            }
        }

        // ============================================
        // 7. Tải danh sách sản phẩm
        // GET /api/Products
        // ============================================

        private async Task LoadProductsAsync(
            string endpoint = "Products")
        {
            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    endpoint);

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);
                    return;
                }

                var products = await response.Content
                    .ReadFromJsonAsync<List<ProductDto>>()
                    ?? new List<ProductDto>();

                dgvProducts.DataSource = products;

                FormatProductsGrid();

                dgvProducts.ClearSelection();

                lblProductTitle.Text =
                    $"DANH SÁCH SẢN PHẨM ({products.Count})";

                if (products.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy sản phẩm phù hợp!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải sản phẩm: " + ex.Message);
            }
        }

        // ============================================
        // 8. Định dạng bảng sản phẩm
        // ============================================

        private void FormatProductsGrid()
        {
            if (dgvProducts.Columns.Count == 0)
                return;

            // Ẩn các cột không cần thiết
            dgvProducts.Columns["ProductId"]!.Visible = false;

            dgvProducts.Columns["CategoryId"]!.Visible = false;

            dgvProducts.Columns["CategoryName"]!.Visible = false;

            // Đổi tên tiêu đề
            dgvProducts.Columns["Barcode"]!.HeaderText =
                "Mã vạch";

            dgvProducts.Columns["ProductName"]!.HeaderText =
                "Tên sản phẩm";

            dgvProducts.Columns["Price"]!.HeaderText =
                "Giá bán";

            dgvProducts.Columns["StockQuantity"]!.HeaderText =
                "Tồn kho";

            // Độ rộng cột
            dgvProducts.Columns["Barcode"]!.FillWeight = 110;

            dgvProducts.Columns["ProductName"]!.FillWeight = 160;

            dgvProducts.Columns["Price"]!.FillWeight = 90;

            dgvProducts.Columns["StockQuantity"]!.FillWeight = 65;

            // Định dạng tiền
            dgvProducts.Columns["Price"]!
                .DefaultCellStyle.Format = "#,##0.##";

            dgvProducts.Columns["Price"]!
                .DefaultCellStyle.FormatProvider = _culture;

            // Cảnh báo tồn kho
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.DataBoundItem is ProductDto product)
                {
                    // Hết hàng
                    if (product.StockQuantity == 0)
                    {
                        row.DefaultCellStyle.BackColor =
                            Color.MistyRose;

                        row.DefaultCellStyle.ForeColor =
                            Color.DarkRed;
                    }
                    // Sắp hết hàng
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

        // ============================================
        // 9. Tìm kiếm sản phẩm
        // ============================================

        private async void btnSearch_Click(
            object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadProductsAsync();
                return;
            }

            await LoadProductsAsync(
                $"Products/search?keyword=" +
                Uri.EscapeDataString(keyword));
        }

        // ============================================
        // 10. Lọc sản phẩm theo nhóm hàng
        // ============================================

        private async void btnFilter_Click(
            object? sender, EventArgs e)
        {
            txtKeyword.Clear();

            if (cboCategory.SelectedValue is not int categoryId)
                return;

            if (categoryId == 0)
            {
                await LoadProductsAsync();
            }
            else
            {
                await LoadProductsAsync(
                    $"Products/category/{categoryId}");
            }
        }

        // ============================================
        // 11. Tải lại dữ liệu
        // ============================================

        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            txtKeyword.Clear();

            nudQuantity.Value = 1;

            await LoadCategoriesAsync();

            await LoadProductsAsync();
        }

        // ============================================
        // 12. Thêm sản phẩm vào giỏ hàng
        // ============================================

        private void btnAddToCart_Click(
            object? sender, EventArgs e)
        {
            if (_isCheckingOut)
                return;

            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần mua!");

                return;
            }

            if (dgvProducts.SelectedRows[0]
                .DataBoundItem is not ProductDto product)
            {
                return;
            }

            int quantity = (int)nudQuantity.Value;

            AddToCart(product, quantity);
        }

        // ============================================
        // 13. Hàm xử lý thêm vào giỏ hàng
        // ============================================

        private void AddToCart(
            ProductDto product,
            int quantity)
        {
            if (_isCheckingOut)
                return;

            // Kiểm tra sản phẩm hết hàng
            if (product.StockQuantity <= 0)
            {
                MessageBox.Show(
                    "Sản phẩm đã hết hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kiểm tra số lượng
            if (quantity <= 0)
            {
                MessageBox.Show(
                    "Số lượng phải lớn hơn 0!");

                return;
            }

            // Tìm sản phẩm trong giỏ
            var existingItem = _cart.FirstOrDefault(
                item => item.ProductId == product.ProductId);

            if (existingItem != null)
            {
                // Kiểm tra tổng số lượng
                if ((long)existingItem.Quantity + quantity >
                    product.StockQuantity)
                {
                    MessageBox.Show(
                        $"Số lượng vượt quá tồn kho!\n" +
                        $"Tồn kho: {product.StockQuantity}\n" +
                        $"Trong giỏ: {existingItem.Quantity}");

                    return;
                }

                // Cộng thêm số lượng
                existingItem.Quantity += quantity;

                existingItem.StockQuantity =
                    product.StockQuantity;

                existingItem.UnitPrice = product.Price;
            }
            else
            {
                if (quantity > product.StockQuantity)
                {
                    MessageBox.Show(
                        $"Không đủ hàng!\n" +
                        $"Tồn kho: {product.StockQuantity}");

                    return;
                }

                // Thêm sản phẩm mới vào giỏ
                _cart.Add(new CartItemDto
                {
                    ProductId = product.ProductId,

                    ProductName = product.ProductName,

                    UnitPrice = product.Price,

                    Quantity = quantity,

                    StockQuantity = product.StockQuantity
                });
            }

            nudQuantity.Value = 1;

            RefreshCart(product.ProductId);
        }

        // ============================================
        // 14. Nhấp đúp sản phẩm để thêm nhanh
        // ============================================

        private void dgvProducts_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvProducts.Rows[e.RowIndex]
                .DataBoundItem is ProductDto product)
            {
                AddToCart(product, 1);
            }
        }

        // ============================================
        // 15. Làm mới bảng giỏ hàng
        // ============================================

        private void RefreshCart(int? selectedProductId = null)
        {
            dgvCart.DataSource = null;

            dgvCart.DataSource = _cart.ToList();

            if (dgvCart.Columns.Count > 0)
            {
                dgvCart.Columns["ProductId"]!.Visible = false;

                dgvCart.Columns["StockQuantity"]!.Visible = false;

                dgvCart.Columns["ProductName"]!.HeaderText =
                    "Tên sản phẩm";

                dgvCart.Columns["Quantity"]!.HeaderText =
                    "SL";

                dgvCart.Columns["UnitPrice"]!.HeaderText =
                    "Đơn giá";

                dgvCart.Columns["SubTotal"]!.HeaderText =
                    "Thành tiền";

                // Độ rộng cột
                dgvCart.Columns["ProductName"]!.FillWeight = 160;

                dgvCart.Columns["Quantity"]!.FillWeight = 45;

                dgvCart.Columns["UnitPrice"]!.FillWeight = 95;

                dgvCart.Columns["SubTotal"]!.FillWeight = 105;

                // Định dạng đơn giá
                dgvCart.Columns["UnitPrice"]!
                    .DefaultCellStyle.Format = "#,##0.##";

                dgvCart.Columns["UnitPrice"]!
                    .DefaultCellStyle.FormatProvider = _culture;

                // Định dạng thành tiền
                dgvCart.Columns["SubTotal"]!
                    .DefaultCellStyle.Format = "#,##0.##";

                dgvCart.Columns["SubTotal"]!
                    .DefaultCellStyle.FormatProvider = _culture;
            }

            dgvCart.ClearSelection();

            // Giữ dòng đang chọn khi tăng giảm số lượng
            if (selectedProductId.HasValue)
            {
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    if (row.DataBoundItem is CartItemDto item &&
                        item.ProductId == selectedProductId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            // Tính tổng số lượng
            long totalQuantity = _cart.Sum(
                item => (long)item.Quantity);

            // Tính tổng tiền
            decimal totalAmount = _cart.Sum(
                item => item.SubTotal);

            lblCartCount.Text =
                $"Tổng số lượng: {totalQuantity}";

            lblTotalAmount.Text =
                totalAmount.ToString("#,##0.##", _culture)
                + " VNĐ";

            // Tự động cập nhật tiền thừa
            CalculateChange();

            // Chỉ bật thanh toán khi có sản phẩm
            btnCheckout.Enabled =
                _cart.Count > 0 && !_isCheckingOut;
        }

        // ============================================
        // 16. Lấy sản phẩm đang chọn trong giỏ
        // ============================================

        private CartItemDto? GetSelectedCartItem()
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm trong giỏ hàng!");

                return null;
            }

            return dgvCart.SelectedRows[0]
                .DataBoundItem as CartItemDto;
        }

        // ============================================
        // 17. Tăng số lượng sản phẩm
        // ============================================

        private void btnIncrease_Click(
            object? sender, EventArgs e)
        {
            if (_isCheckingOut)
                return;

            var item = GetSelectedCartItem();

            if (item == null)
                return;

            if (item.Quantity >= item.StockQuantity)
            {
                MessageBox.Show(
                    "Số lượng đã đạt giới hạn tồn kho!");

                return;
            }

            item.Quantity++;

            RefreshCart(item.ProductId);
        }

        // ============================================
        // 18. Giảm số lượng sản phẩm
        // ============================================

        private void btnDecrease_Click(
            object? sender, EventArgs e)
        {
            if (_isCheckingOut)
                return;

            var item = GetSelectedCartItem();

            if (item == null)
                return;

            if (item.Quantity <= 1)
            {
                MessageBox.Show(
                    "Số lượng tối thiểu là 1!\n" +
                    "Nếu muốn bỏ sản phẩm, hãy nhấn Xóa sản phẩm.");

                return;
            }

            item.Quantity--;

            RefreshCart(item.ProductId);
        }

        // ============================================
        // 19. Xóa một sản phẩm khỏi giỏ hàng
        // ============================================

        private void btnRemove_Click(
            object? sender, EventArgs e)
        {
            if (_isCheckingOut)
                return;

            var item = GetSelectedCartItem();

            if (item == null)
                return;

            var result = MessageBox.Show(
                $"Xóa {item.ProductName} khỏi giỏ hàng?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            _cart.Remove(item);

            RefreshCart();
        }

        // ============================================
        // 20. Xóa toàn bộ giỏ hàng
        // ============================================

        private void btnClearCart_Click(
            object? sender, EventArgs e)
        {
            if (_isCheckingOut)
                return;

            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");

                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa toàn bộ giỏ hàng?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            _cart.Clear();

            txtCash.Clear();

            nudQuantity.Value = 1;

            RefreshCart();
        }

        // ============================================
        // 21. Chỉ cho nhập số vào ô tiền khách đưa
        // ============================================

        private void txtCash_KeyPress(
            object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // ============================================
        // 22. Tự động tính tiền thừa
        // ============================================

        private void txtCash_TextChanged(
            object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal totalAmount = _cart.Sum(
                item => item.SubTotal);

            if (!decimal.TryParse(
                txtCash.Text.Trim(),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out decimal cash))
            {
                lblChangeAmount.Text = "0 VNĐ";

                lblChangeAmount.ForeColor = Color.DarkBlue;

                return;
            }

            decimal change = cash - totalAmount;

            if (change < 0)
            {
                lblChangeAmount.ForeColor = Color.Red;

                lblChangeAmount.Text =
                    "Thiếu " +
                    Math.Abs(change).ToString(
                        "#,##0.##", _culture)
                    + " VNĐ";
            }
            else
            {
                lblChangeAmount.ForeColor = Color.DarkBlue;

                lblChangeAmount.Text =
                    change.ToString("#,##0.##", _culture)
                    + " VNĐ";
            }
        }

        // ============================================
        // 23. Thanh toán và tạo hóa đơn
        // POST /api/Orders
        // ============================================

        private async void btnCheckout_Click(
            object? sender, EventArgs e)
        {
            // Ngăn nhấn thanh toán nhiều lần
            if (_isCheckingOut)
                return;

            // Kiểm tra khách hàng
            if (cboCustomer.SelectedValue
                is not int customerId)
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cboCustomer.Focus();

                return;
            }

            // Kiểm tra giỏ hàng
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!");

                return;
            }

            // Tính tổng tiền
            decimal totalAmount = _cart.Sum(
                item => item.SubTotal);

            // Kiểm tra tiền khách đưa
            if (!decimal.TryParse(
                txtCash.Text.Trim(),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out decimal cash))
            {
                MessageBox.Show(
                    "Vui lòng nhập số tiền khách đưa!");

                txtCash.Focus();

                return;
            }

            if (cash < totalAmount)
            {
                MessageBox.Show(
                    "Tiền khách đưa chưa đủ để thanh toán!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCash.Focus();

                return;
            }

            decimal change = cash - totalAmount;

            // Xác nhận trước khi thanh toán
            var result = MessageBox.Show(
                "XÁC NHẬN THANH TOÁN\n\n" +

                $"Khách hàng: {cboCustomer.Text}\n" +

                $"Số loại sản phẩm: {_cart.Count}\n" +

                $"Tổng tiền: {totalAmount.ToString("#,##0.##", _culture)} VNĐ\n" +

                $"Khách đưa: {cash.ToString("#,##0.##", _culture)} VNĐ\n" +

                $"Tiền thừa: {change.ToString("#,##0.##", _culture)} VNĐ\n\n" +

                "Bạn có muốn thanh toán không?",

                "Đà Lạt Farm",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question,

                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            // Tạo dữ liệu gửi lên API
            var order = new
            {
                CustomerId = customerId,

                Items = _cart.Select(item => new
                {
                    ProductId = item.ProductId,

                    Quantity = item.Quantity
                }).ToList()
            };

            try
            {
                _isCheckingOut = true;

                btnCheckout.Enabled = false;

                btnCheckout.Text = "ĐANG THANH TOÁN...";

                cboCustomer.Enabled = false;

                txtCash.Enabled = false;

                // Gửi hóa đơn lên Web API
                using var response = await SendApiAsync(
                    HttpMethod.Post,
                    "Orders",
                    order);

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);

                    await LoadProductsAsync();

                    return;
                }

                // Nhận thông tin hóa đơn từ API
                var invoice = await response.Content
                    .ReadFromJsonAsync<POSOrderResultDto>();

                if (invoice == null)
                {
                    MessageBox.Show(
                        "API đã báo thành công nhưng không đọc được hóa đơn.\n" +
                        "Hãy kiểm tra danh sách hóa đơn trước khi thanh toán lại.");

                    _cart.Clear();

                    RefreshCart();

                    return;
                }

                // Sử dụng tổng tiền thực tế do Server trả về
                decimal actualTotal = invoice.TotalAmount;

                decimal actualChange = cash - actualTotal;

                string paymentInfo;

                if (actualChange >= 0)
                {
                    paymentInfo =
                        $"Tiền thừa: " +
                        $"{actualChange.ToString("#,##0.##", _culture)} VNĐ";
                }
                else
                {
                    paymentInfo =
                        $"Cần thu thêm: " +
                        $"{Math.Abs(actualChange).ToString("#,##0.##", _culture)} VNĐ";
                }

                string priceNotice =
                    actualTotal != totalAmount
                    ? "\nGiá trên Server đã thay đổi. Vui lòng kiểm tra lại."
                    : "";

                // Thông báo kết quả
                MessageBox.Show(
                    "ĐÃ TẠO HÓA ĐƠN THÀNH CÔNG!\n\n" +

                    $"Mã hóa đơn: {invoice.OrderId}\n" +

                    $"Nhân viên: {invoice.EmployeeName}\n" +

                    $"Khách hàng: {cboCustomer.Text}\n" +

                    $"Ngày lập: {invoice.OrderDate:dd/MM/yyyy HH:mm:ss}\n" +

                    $"Tổng tiền: {actualTotal.ToString("#,##0.##", _culture)} VNĐ\n" +

                    $"Khách đưa: {cash.ToString("#,##0.##", _culture)} VNĐ\n" +

                    $"{paymentInfo}\n" +

                    $"Trạng thái: {invoice.Status}" +

                    priceNotice,

                    "Đà Lạt Farm",

                    MessageBoxButtons.OK,

                    actualChange < 0
                        ? MessageBoxIcon.Warning
                        : MessageBoxIcon.Information);

                // Làm mới giao diện sau thanh toán
                _cart.Clear();

                txtCash.Clear();

                txtKeyword.Clear();

                cboCustomer.SelectedIndex = -1;

                nudQuantity.Value = 1;

                if (cboCategory.Items.Count > 0)
                {
                    cboCategory.SelectedIndex = 0;
                }

                RefreshCart();

                // Tải lại tồn kho từ SQL Server
                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không xác nhận được kết quả thanh toán.\n" +
                    "Hãy kiểm tra danh sách hóa đơn trước khi thử lại.\n\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isCheckingOut = false;

                btnCheckout.Enabled = _cart.Count > 0;

                btnCheckout.Text = "THANH TOÁN";

                cboCustomer.Enabled = true;

                txtCash.Enabled = true;
            }
        }

        // ============================================
        // 24. Xác nhận khi đóng Form bán hàng
        // ============================================

        private void FormPOS_FormClosing(
            object? sender,
            FormClosingEventArgs e)
        {
            if (_isCheckingOut)
            {
                MessageBox.Show(
                    "Đang xử lý thanh toán. Vui lòng chờ!");

                e.Cancel = true;

                return;
            }

            if (_cart.Count > 0)
            {
                var result = MessageBox.Show(
                    "Giỏ hàng vẫn còn sản phẩm.\n" +
                    "Bạn có chắc muốn thoát không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }
    }

    // ============================================
    // DTO thông tin nhân viên
    // ============================================

    public class POSEmployeeDto
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }

    // ============================================
    // DTO khách hàng
    // ============================================

    public class POSCustomerDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        // Hiển thị tên và số điện thoại
        public string DisplayName =>
            $"{CustomerName} - {PhoneNumber}";
    }

    // ============================================
    // DTO sản phẩm trong giỏ hàng
    // ============================================

    public class CartItemDto
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }
            = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public int StockQuantity { get; set; }

        // Tự động tính thành tiền
        public decimal SubTotal =>
            Quantity * UnitPrice;
    }

    // ============================================
    // DTO kết quả thanh toán
    // ============================================

    public class POSOrderResultDto
    {
        public bool Success { get; set; }

        public string Message { get; set; }
            = string.Empty;

        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public int UserId { get; set; }

        public string EmployeeName { get; set; }
            = string.Empty;

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }
            = string.Empty;
    }
}