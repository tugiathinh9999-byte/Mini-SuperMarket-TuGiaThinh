using static MiniSupermarket.WinForms.UITheme;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        private void BuildWorkspace()
        {
            Prepare(this, 820, 410);
            var create = new Button();
            var tools = Tools("nhóm hàng", "Tìm tên nhóm hàng…", txtKeyword, btnSearch, create, btnLoad);
            var fields = Inputs(("Mã nhóm", txtId), ("Tên nhóm hàng", txtCategoryName), ("Mô tả", txtDescription));
            Management(this, null, tools, dgvCategories, create, btnAdd, btnUpdate, btnDelete, ClearInputs, fields, 66);
        }

        public FormCategoryManagement()
        {
            InitializeComponent();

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

            BuildWorkspace();
        }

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
                RetailDialog.Show(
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
                RetailDialog.Show(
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

            RetailDialog.Show(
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
                RetailDialog.Show(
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
            Columns(dgvCategories);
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
                RetailDialog.Show(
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
                    RetailDialog.Show(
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
                RetailDialog.Show(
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
                RetailDialog.Show(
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
                RetailDialog.Show(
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
                    RetailDialog.Show(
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
                RetailDialog.Show(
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
                RetailDialog.Show(
                    "Vui lòng chọn nhóm hàng cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Xác nhận trước khi xóa
            var result = RetailDialog.Show(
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
                    RetailDialog.Show(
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
                RetailDialog.Show(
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
                    RetailDialog.Show(
                        "Không tìm thấy nhóm hàng phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show(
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


    }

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