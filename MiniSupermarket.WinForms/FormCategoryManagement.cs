using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // Danh sách các nút chức năng
        private readonly List<Button> navigationButtons = new();

        // ============================================
        // Khởi tạo Form quản lý nhóm hàng
        // ============================================

        public FormCategoryManagement()
        {
            InitializeComponent();

            // Khởi tạo các nút chức năng
            InitializeNavigationButtons();

            // Đăng ký sự kiện tải Form
            Load -= FormCategoryManagement_Load;
            Load += FormCategoryManagement_Load;

            // Nút tải dữ liệu
            btnLoad.Click -= btnLoad_Click;
            btnLoad.Click += btnLoad_Click;

            // Nút thêm
            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            // Nút cập nhật
            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            // Nút xóa
            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            // Nút tìm kiếm
            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;

            // Chọn dòng trong bảng
            dgvCategories.CellClick -= dgvCategories_CellClick;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // Nút quản lý khách hàng
            btnCustomers.Click -= btnCustomers_Click;
            btnCustomers.Click += btnCustomers_Click;

            // Tự động sắp xếp khi thay đổi kích thước
            Resize += FormCategoryManagement_Resize;
        }

        // ============================================
        // 1. Khởi tạo các nút chức năng
        // ============================================

        private void InitializeNavigationButtons()
        {
            bool isAdmin =
                SessionManager.CurrentRole == "Admin";

            bool isCashier =
                SessionManager.CurrentRole == "Cashier";

            // ============================================
            // Nút quản lý khách hàng
            // ============================================

            btnCustomers.Text = "Quản lý khách hàng";

            btnCustomers.BackColor = Color.RoyalBlue;

            btnCustomers.ForeColor = Color.White;

            btnCustomers.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);

            btnCustomers.FlatStyle = FlatStyle.Flat;

            btnCustomers.FlatAppearance.BorderSize = 0;

            btnCustomers.Cursor = Cursors.Hand;

            btnCustomers.UseVisualStyleBackColor = false;

            btnCustomers.AutoSize = false;

            btnCustomers.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            navigationButtons.Add(btnCustomers);

            // ============================================
            // Nút quản lý sản phẩm
            // ============================================

            Button btnProducts = CreateNavigationButton(
                "btnProducts",
                "Quản lý sản phẩm",
                Color.ForestGreen,
                btnProducts_Click);

            navigationButtons.Add(btnProducts);

            // ============================================
            // Nút quản lý tài khoản - Chỉ Admin
            // ============================================

            if (isAdmin)
            {
                Button btnUsers = CreateNavigationButton(
                    "btnUsers",
                    "Quản lý tài khoản",
                    Color.DarkSlateBlue,
                    btnUsers_Click);

                navigationButtons.Add(btnUsers);
            }

            // ============================================
            // Nút bán hàng POS - Admin và Cashier
            // ============================================

            if (isAdmin || isCashier)
            {
                Button btnPOS = CreateNavigationButton(
                    "btnPOS",
                    "Bán hàng (POS)",
                    Color.DarkOrange,
                    btnPOS_Click);

                navigationButtons.Add(btnPOS);
            }

            // ============================================
            // Nút quản lý hóa đơn - Admin và Cashier
            // ============================================

            if (isAdmin || isCashier)
            {
                Button btnOrders = CreateNavigationButton(
                    "btnOrders",
                    "Quản lý hóa đơn",
                    Color.Teal,
                    btnOrders_Click);

                navigationButtons.Add(btnOrders);
            }

            // ============================================
            // Nút thống kê doanh thu - Chỉ Admin
            // ============================================

            if (isAdmin)
            {
                Button btnStatistics = CreateNavigationButton(
                    "btnStatistics",
                    "Thống kê doanh thu",
                    Color.FromArgb(183, 28, 28),
                    btnStatistics_Click);

                navigationButtons.Add(btnStatistics);
            }

            // Sắp xếp các nút chức năng
            ArrangeNavigationButtons();
        }

        // ============================================
        // 2. Hàm tạo nút chức năng dùng chung
        // ============================================

        private Button CreateNavigationButton(
            string name,
            string text,
            Color backgroundColor,
            EventHandler clickEvent)
        {
            Button button = new Button();

            button.Name = name;

            button.Text = text;

            button.Size = new Size(150, 40);

            button.BackColor = backgroundColor;

            button.ForeColor = Color.White;

            button.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold);

            button.FlatStyle = FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.Cursor = Cursors.Hand;

            button.UseVisualStyleBackColor = false;

            button.AutoSize = false;

            button.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            button.Click += clickEvent;

            Controls.Add(button);

            button.BringToFront();

            return button;
        }

        // ============================================
        // 3. Tự động sắp xếp các nút chức năng
        // ============================================

        private void ArrangeNavigationButtons()
        {
            if (navigationButtons.Count == 0)
                return;

            if (WindowState == FormWindowState.Minimized)
                return;

            int margin = 15;

            int spacing = 8;

            int buttonHeight = btnCustomers.Height;

            int topPosition = btnCustomers.Top;

            int buttonCount = navigationButtons.Count;

            int availableWidth =
                ClientSize.Width
                - (margin * 2)
                - (spacing * (buttonCount - 1));

            if (availableWidth <= 0)
                return;

            int buttonWidth =
                availableWidth / buttonCount;

            for (int i = 0; i < buttonCount; i++)
            {
                Button button = navigationButtons[i];

                button.Size = new Size(
                    buttonWidth,
                    buttonHeight);

                button.Location = new Point(
                    margin + i * (buttonWidth + spacing),
                    topPosition);

                button.BringToFront();
            }
        }

        // Sắp xếp lại khi thay đổi kích thước Form
        private void FormCategoryManagement_Resize(
            object? sender, EventArgs e)
        {
            ArrangeNavigationButtons();
        }

        // ============================================
        // 4. Tạo HttpClient có đính kèm JWT Token
        // ============================================

        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(
                    "https://localhost:7267/api/")
            };

            if (!string.IsNullOrWhiteSpace(
                SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SessionManager.JwtToken);
            }

            return client;
        }

        // ============================================
        // 5. Xử lý thông báo lỗi từ API
        // ============================================

        private async Task ShowApiErrorAsync(
            HttpResponseMessage response)
        {
            // Token hết hạn hoặc chưa đăng nhập
            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                MessageBox.Show(
                    "Phiên đăng nhập đã hết hạn. " +
                    "Vui lòng đăng nhập lại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Người dùng không đủ quyền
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

                if (root.ValueKind == JsonValueKind.Object)
                {
                    // Lỗi nghiệp vụ từ Controller
                    if (root.TryGetProperty(
                        "message", out var error))
                    {
                        message = error.ToString();
                    }

                    // Lỗi kiểm tra dữ liệu từ Model
                    else if (root.TryGetProperty(
                        "errors", out var errors)
                        && errors.ValueKind ==
                        JsonValueKind.Object)
                    {
                        var errorList = new List<string>();

                        foreach (var item in
                            errors.EnumerateObject())
                        {
                            if (item.Value.ValueKind ==
                                JsonValueKind.Array)
                            {
                                foreach (var value in
                                    item.Value.EnumerateArray())
                                {
                                    errorList.Add(
                                        value.ToString());
                                }
                            }
                        }

                        if (errorList.Count > 0)
                        {
                            message = string.Join(
                                Environment.NewLine,
                                errorList);
                        }
                    }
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

        // Sự kiện Label giữ lại từ Designer
        private void label3_Click(
            object? sender, EventArgs e)
        {
        }

        // ============================================
        // 6. Tải dữ liệu khi mở Form
        // ============================================

        private async void FormCategoryManagement_Load(
            object? sender, EventArgs e)
        {
            // Không cho nhập mã nhóm hàng
            txtId.ReadOnly = true;

            txtId.BackColor = Color.Gainsboro;

            // Cấu hình bảng dữ liệu
            dgvCategories.ReadOnly = true;

            dgvCategories.AllowUserToAddRows = false;

            dgvCategories.AllowUserToDeleteRows = false;

            dgvCategories.MultiSelect = false;

            dgvCategories.RowHeadersVisible = false;

            dgvCategories.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCategories.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Sắp xếp các nút theo quyền đăng nhập
            ArrangeNavigationButtons();

            // Tải danh sách nhóm hàng
            await LoadDataAsync();
        }

        // ============================================
        // 7. Lấy danh sách nhóm hàng
        // GET /api/Categories
        // ============================================

        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                using var response = await client
                    .GetAsync("categories");

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);

                    return;
                }

                var categories = await response.Content
                    .ReadFromJsonAsync<List<CategoryDto>>()
                    ?? new List<CategoryDto>();

                dgvCategories.DataSource = categories;

                FormatDataGridView();

                dgvCategories.ClearSelection();

                ClearInputs();

                // Hiển thị tổng nhóm hàng và quyền đăng nhập
                Text =
                    $"Đà Lạt Farm - Quản lý nhóm hàng " +
                    $"({categories.Count} nhóm hàng) - " +
                    $"{SessionManager.CurrentRole}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ============================================
        // 8. Định dạng bảng danh sách nhóm hàng
        // ============================================

        private void FormatDataGridView()
        {
            if (dgvCategories.Columns.Count == 0)
                return;

            // Cột mã nhóm hàng
            if (dgvCategories.Columns.Contains("CategoryId"))
            {
                dgvCategories.Columns["CategoryId"]!
                    .HeaderText = "Mã nhóm hàng";

                dgvCategories.Columns["CategoryId"]!
                    .FillWeight = 70;
            }

            // Cột tên nhóm hàng
            if (dgvCategories.Columns.Contains("CategoryName"))
            {
                dgvCategories.Columns["CategoryName"]!
                    .HeaderText = "Tên nhóm hàng";

                dgvCategories.Columns["CategoryName"]!
                    .FillWeight = 150;
            }

            // Cột mô tả
            if (dgvCategories.Columns.Contains("Description"))
            {
                dgvCategories.Columns["Description"]!
                    .HeaderText = "Mô tả";

                dgvCategories.Columns["Description"]!
                    .FillWeight = 200;
            }

            // Màu tiêu đề bảng
            dgvCategories.EnableHeadersVisualStyles = false;

            dgvCategories.ColumnHeadersDefaultCellStyle
                .BackColor = Color.FromArgb(27, 94, 32);

            dgvCategories.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            dgvCategories.ColumnHeadersDefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCategories.ColumnHeadersHeight = 40;

            // Màu dòng xen kẽ
            dgvCategories.AlternatingRowsDefaultCellStyle
                .BackColor = Color.Honeydew;

            // Màu khi chọn dòng
            dgvCategories.DefaultCellStyle
                .SelectionBackColor = Color.SeaGreen;

            dgvCategories.DefaultCellStyle
                .SelectionForeColor = Color.White;

            dgvCategories.BackgroundColor = Color.White;

            dgvCategories.GridColor = Color.LightGray;
        }

        // ============================================
        // 9. Nút tải dữ liệu
        // ============================================

        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            txtKeyword.Clear();

            ClearInputs();

            await LoadDataAsync();
        }

        // ============================================
        // 10. Chọn dòng trong bảng
        // ============================================

        private void dgvCategories_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvCategories.Rows[e.RowIndex]
                .DataBoundItem is CategoryDto category)
            {
                txtId.Text =
                    category.CategoryId.ToString();

                txtCategoryName.Text =
                    category.CategoryName;

                txtDescription.Text =
                    category.Description ?? string.Empty;
            }
        }

        // ============================================
        // 11. Thêm nhóm hàng
        // POST /api/Categories
        // ============================================

        private async void btnAdd_Click(
            object? sender, EventArgs e)
        {
            // Kiểm tra tên nhóm hàng
            if (string.IsNullOrWhiteSpace(
                txtCategoryName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên nhóm hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCategoryName.Focus();

                return;
            }

            var category = new
            {
                CategoryName = txtCategoryName.Text.Trim(),

                Description = txtDescription.Text.Trim()
            };

            try
            {
                btnAdd.Enabled = false;

                using var client = GetAuthenticatedClient();

                using var response = await client
                    .PostAsJsonAsync("categories", category);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm nhóm hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearInputs();

                    txtKeyword.Clear();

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
                    "Lỗi thêm nhóm hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnAdd.Enabled = true;
            }
        }

        // ============================================
        // 12. Cập nhật nhóm hàng
        // PUT /api/Categories/{id}
        // ============================================

        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            // Kiểm tra nhóm hàng đã chọn
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kiểm tra tên nhóm hàng
            if (string.IsNullOrWhiteSpace(
                txtCategoryName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên nhóm hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCategoryName.Focus();

                return;
            }

            var category = new
            {
                CategoryId = id,

                CategoryName = txtCategoryName.Text.Trim(),

                Description = txtDescription.Text.Trim()
            };

            try
            {
                btnUpdate.Enabled = false;

                using var client = GetAuthenticatedClient();

                using var response = await client
                    .PutAsJsonAsync(
                        $"categories/{id}", category);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật nhóm hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearInputs();

                    txtKeyword.Clear();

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
                    "Lỗi cập nhật nhóm hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdate.Enabled = true;
            }
        }

        // ============================================
        // 13. Xóa nhóm hàng
        // DELETE /api/Categories/{id}
        // ============================================

        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            // Kiểm tra nhóm hàng đã chọn
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Xác nhận trước khi xóa
            var result = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhóm hàng mã {id} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            try
            {
                btnDelete.Enabled = false;

                using var client = GetAuthenticatedClient();

                using var response = await client
                    .DeleteAsync($"categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa nhóm hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearInputs();

                    txtKeyword.Clear();

                    await LoadDataAsync();
                }
                else
                {
                    // Hiển thị lỗi nếu nhóm hàng còn sản phẩm
                    await ShowApiErrorAsync(response);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa nhóm hàng: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        // ============================================
        // 14. Tìm kiếm nhóm hàng
        // GET /api/Categories/search
        // ============================================

        private async void btnSearch_Click(
            object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();

                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();

                using var response = await client.GetAsync(
                    $"categories/search?keyword=" +
                    Uri.EscapeDataString(keyword));

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);

                    return;
                }

                var categories = await response.Content
                    .ReadFromJsonAsync<List<CategoryDto>>()
                    ?? new List<CategoryDto>();

                dgvCategories.DataSource = categories;

                FormatDataGridView();

                dgvCategories.ClearSelection();

                ClearInputs();

                Text =
                    $"Đà Lạt Farm - Kết quả tìm kiếm " +
                    $"({categories.Count} nhóm hàng) - " +
                    $"{SessionManager.CurrentRole}";

                if (categories.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy nhóm hàng phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ============================================
        // 15. Xóa nội dung các ô nhập liệu
        // ============================================

        private void ClearInputs()
        {
            txtId.Clear();

            txtCategoryName.Clear();

            txtDescription.Clear();
        }

        // ============================================
        // 16. Mở Form quản lý khách hàng
        // ============================================

        private void btnCustomers_Click(
            object? sender, EventArgs e)
        {
            using var form = new FormCustomerManagement();

            form.ShowDialog(this);
        }

        // ============================================
        // 17. Mở Form quản lý sản phẩm
        // ============================================

        private void btnProducts_Click(
            object? sender, EventArgs e)
        {
            using var form = new FormProductManagement();

            form.ShowDialog(this);
        }

        // ============================================
        // 18. Mở Form quản lý tài khoản
        // Chỉ Admin
        // ============================================

        private void btnUsers_Click(
            object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền quản lý tài khoản!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var form = new FormUserManagement();

            form.ShowDialog(this);
        }

        // ============================================
        // 19. Mở Form bán hàng POS
        // Admin và Cashier
        // ============================================

        private void btnPOS_Click(
            object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" &&
                SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show(
                    "Bạn không có quyền bán hàng!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var form = new FormPOS();

            form.ShowDialog(this);
        }

        // ============================================
        // 20. Mở Form quản lý hóa đơn
        // Admin và Cashier
        // ============================================

        private void btnOrders_Click(
            object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" &&
                SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show(
                    "Bạn không có quyền quản lý hóa đơn!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var form = new FormOrderManagement();

            form.ShowDialog(this);
        }

        // ============================================
        // 21. Mở Form thống kê doanh thu
        // Chỉ Admin được truy cập
        // ============================================

        private void btnStatistics_Click(
            object? sender, EventArgs e)
        {
            // Kiểm tra quyền Admin
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền xem thống kê doanh thu!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Mở giao diện thống kê doanh thu
            using var form = new FormStatistics();

            form.ShowDialog(this);
        }
    }

    // ============================================
    // DTO nhận dữ liệu nhóm hàng từ Web API
    // ============================================

    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
            = string.Empty;

        public string? Description { get; set; }
    }
}