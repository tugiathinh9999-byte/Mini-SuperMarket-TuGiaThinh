using static MiniSupermarket.WinForms.UITheme;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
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
        private readonly Label[] totals = Enumerable.Range(0, 3).Select(_ => Caption("—")).ToArray();
        private readonly ComboBox roleFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox statusFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private List<UserDto> loadedUsers = new();

        private void BuildWorkspace()
        {
            Prepare(this, 985, 540);
            var cards = Table([-1, -1, -1], [-100],
                Metric("Tổng tài khoản", totals[0], "Customer", Info, Hex("E6F1FE")),
                Metric("Đang hoạt động", totals[1], "Check", Primary, Mint),
                Metric("Đã khóa", totals[2], "Lock", Danger, Hex("FDEBEC")));
            roleFilter.Items.AddRange(["Tất cả vai trò", "Admin", "Cashier", "Warehouse"]);
            statusFilter.Items.AddRange(["Mọi trạng thái", "Đang hoạt động", "Đã khóa"]);
            roleFilter.SelectedIndex = statusFilter.SelectedIndex = 0;
            roleFilter.SelectionChangeCommitted += (_, _) => FilterUsers();
            statusFilter.SelectionChangeCommitted += (_, _) => FilterUsers();
            var create = new Button();
            var filter = Table([-1, -1], [-100], Field(roleFilter), Field(statusFilter));
            var tools = Tools("tài khoản", "Tìm tên đăng nhập hoặc họ tên…", txtKeyword, btnSearch, create, btnLoad, filter, 338);
            var fields = Inputs(("Mã tài khoản", txtId), ("Tên đăng nhập", txtUsername), ("Họ tên", txtFullName),
                ("Mật khẩu", txtPassword), ("Vai trò", cboRole), ("Trạng thái", txtStatus));
            chkShowPassword.Dock = DockStyle.Fill;
            chkShowPassword.Font = Face(9.5f);
            chkShowPassword.Text = "Hiện mật khẩu";
            var extra = Table([147, 95, 102, 168, 110, -1], [-100], chkShowPassword,
                Style(btnLock, "Khóa", "Lock"), Style(btnUnlock, "Mở khóa"),
                Style(btnResetPassword, "Đặt lại mật khẩu"), Style(btnClear, "Làm mới"));
            Management(this, cards, tools, dgvUsers, create, btnAdd, btnUpdate, btnDelete, ClearInputs, fields, 132, extra);
        }

        private void FilterUsers()
        {
            var visible = loadedUsers.Where(user =>
                (roleFilter.SelectedIndex == 0 || user.Role == roleFilter.Text) &&
                (statusFilter.SelectedIndex == 0 || user.IsActive == (statusFilter.SelectedIndex == 1))).ToList();
            dgvUsers.DataSource = visible;
            FormatDataGridView();
            dgvUsers.ClearSelection();
            ClearInputs();
        }

        public FormUserManagement()
        {
            InitializeComponent();

            // Đăng ký sự kiện
            Load += FormUserManagement_Load;

            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            btnLock.Click += btnLock_Click;
            btnUnlock.Click += btnUnlock_Click;

            btnResetPassword.Click += btnResetPassword_Click;

            chkShowPassword.CheckedChanged +=
                chkShowPassword_CheckedChanged;

            dgvUsers.CellClick += dgvUsers_CellClick;
            BuildWorkspace();
        }

        // ============================================
        // 1. Khởi chạy Form
        // ============================================

        private async void FormUserManagement_Load(
            object? sender, EventArgs e)
        {
            // Chỉ Admin được truy cập
            if (!IsAdmin)
            {
                RetailDialog.Show(
                    "Bạn không có quyền quản lý tài khoản!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            txtId.ReadOnly = true;
            txtStatus.ReadOnly = true;

            cboRole.SelectedItem = "Cashier";

            await LoadDataAsync();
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

            if (!IsAdmin)
            {
                throw new Exception(
                    "Bạn không có quyền quản lý tài khoản!");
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
        // 3. Xử lý thông báo lỗi từ API
        // ============================================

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
                        message = error.GetString() ?? message;
                    }

                    // Lỗi kiểm tra dữ liệu từ DTO
                    else if (root.TryGetProperty(
                        "errors", out var errors)
                        && errors.ValueKind ==
                        JsonValueKind.Object)
                    {
                        var errorList = new List<string>();

                        foreach (var item in
                            errors.EnumerateObject())
                        {
                            foreach (var value in
                                item.Value.EnumerateArray())
                            {
                                errorList.Add(
                                    value.GetString() ?? "");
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

        // ============================================
        // 4. Tải danh sách tài khoản
        // ============================================

        private async Task LoadDataAsync(
            string endpoint = "Users")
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

                var users = await response.Content
                    .ReadFromJsonAsync<List<UserDto>>()
                    ?? new List<UserDto>();

                loadedUsers = users;
                if (endpoint == "Users")
                {
                    roleFilter.SelectedIndex = statusFilter.SelectedIndex = 0;
                    totals[0].Text = users.Count.ToString();
                    totals[1].Text = users.Count(u => u.IsActive).ToString();
                    totals[2].Text = users.Count(u => !u.IsActive).ToString();
                }
                FilterUsers();

                lblTotal.Text =
                    $"Tổng số tài khoản: {users.Count}";

                if (users.Count == 0)
                {
                    RetailDialog.Show(
                        "Không tìm thấy tài khoản phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show(
                    "Lỗi tải danh sách tài khoản: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ============================================
        // 5. Định dạng DataGridView
        // ============================================

        private void FormatDataGridView()
        {
            dgvUsers.Columns["IsActive"]!.Visible = false;
            Columns(dgvUsers);
        }

        // ============================================
        // 6. Nút tải dữ liệu
        // ============================================

        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            txtKeyword.Clear();

            await LoadDataAsync();
        }

        // ============================================
        // 7. Chọn tài khoản trong bảng
        // ============================================

        private void dgvUsers_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvUsers.Rows[e.RowIndex]
                .DataBoundItem is UserDto user)
            {
                txtId.Text = user.UserId.ToString();

                txtUsername.Text = user.Username;

                txtFullName.Text = user.FullName;

                cboRole.SelectedItem = user.Role;

                txtStatus.Text = user.StatusText;

                // Không hiển thị mật khẩu cũ
                txtPassword.Clear();

                chkShowPassword.Checked = false;

                // Hiển thị màu trạng thái
                if (user.IsActive)
                {
                    txtStatus.ForeColor = Color.DarkGreen;

                    txtStatus.BackColor = Color.Honeydew;
                }
                else
                {
                    txtStatus.ForeColor = Color.DarkRed;

                    txtStatus.BackColor = Color.MistyRose;
                }

                // Điều chỉnh nút khóa và mở khóa
                btnLock.Enabled = user.IsActive;

                btnUnlock.Enabled = !user.IsActive;

                // Chỉ đặt lại mật khẩu cho Cashier và Warehouse
                btnResetPassword.Enabled =
                    user.Role is "Cashier" or "Warehouse";

                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        // ============================================
        // 8. Kiểm tra dữ liệu nhập
        // ============================================

        private bool ValidateInput(bool requirePassword)
        {
            // Kiểm tra tên đăng nhập
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                RetailDialog.Show(
                    "Vui lòng nhập tên đăng nhập!");

                txtUsername.Focus();

                return false;
            }

            if (txtUsername.Text.Trim().Length < 3)
            {
                RetailDialog.Show(
                    "Tên đăng nhập phải có ít nhất 3 ký tự!");

                txtUsername.Focus();

                return false;
            }

            // Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                RetailDialog.Show(
                    "Vui lòng nhập họ tên nhân viên!");

                txtFullName.Focus();

                return false;
            }

            if (txtFullName.Text.Trim().Length < 2)
            {
                RetailDialog.Show(
                    "Họ tên phải có ít nhất 2 ký tự!");

                txtFullName.Focus();

                return false;
            }

            // Kiểm tra mật khẩu khi thêm mới
            if (requirePassword)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    RetailDialog.Show(
                        "Vui lòng nhập mật khẩu!");

                    txtPassword.Focus();

                    return false;
                }

                if (txtPassword.Text.Length < 12)
                {
                    RetailDialog.Show(
                        "Mật khẩu phải có ít nhất 12 ký tự!");

                    txtPassword.Focus();

                    return false;
                }
            }

            // Kiểm tra chức vụ
            if (cboRole.SelectedIndex < 0)
            {
                RetailDialog.Show(
                    "Vui lòng chọn chức vụ!");

                cboRole.Focus();

                return false;
            }

            return true;
        }

        // ============================================
        // 9. Thêm tài khoản
        // POST /api/Users
        // ============================================

        private async void btnAdd_Click(
            object? sender, EventArgs e)
        {
            if (!ValidateInput(true))
                return;

            var user = new
            {
                Username = txtUsername.Text.Trim(),

                FullName = txtFullName.Text.Trim(),

                Password = txtPassword.Text,

                Role = cboRole.SelectedItem!.ToString()
            };

            try
            {
                btnAdd.Enabled = false;

                using var response = await SendApiAsync(
                    HttpMethod.Post,
                    "Users",
                    user);

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show(
                        "Thêm tài khoản thành công!",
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
                    "Lỗi thêm tài khoản: " + ex.Message);
            }
            finally
            {
                btnAdd.Enabled = IsAdmin;
            }
        }

        // ============================================
        // 10. Cập nhật tài khoản
        // PUT /api/Users/{id}
        // ============================================

        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                RetailDialog.Show(
                    "Vui lòng chọn tài khoản cần sửa!");

                return;
            }

            if (!ValidateInput(false))
                return;

            // Mật khẩu được thay đổi bằng chức năng riêng
            var user = new
            {
                Username = txtUsername.Text.Trim(),

                FullName = txtFullName.Text.Trim(),

                Role = cboRole.SelectedItem!.ToString()
            };

            try
            {
                btnUpdate.Enabled = false;

                using var response = await SendApiAsync(
                    HttpMethod.Put,
                    $"Users/{id}",
                    user);

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show(
                        "Cập nhật tài khoản thành công!",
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
                    "Lỗi cập nhật tài khoản: " + ex.Message);
            }
            finally
            {
                btnUpdate.Enabled =
                    !string.IsNullOrWhiteSpace(txtId.Text);
            }
        }

        // ============================================
        // 11. Xóa tài khoản
        // DELETE /api/Users/{id}
        // ============================================

        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                RetailDialog.Show(
                    "Vui lòng chọn tài khoản cần xóa!");

                return;
            }

            var result = RetailDialog.Show(
                $"Bạn có chắc muốn xóa tài khoản mã {id} không?",
                "Xác nhận xóa tài khoản",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            try
            {
                btnDelete.Enabled = false;

                using var response = await SendApiAsync(
                    HttpMethod.Delete,
                    $"Users/{id}");

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show(
                        "Xóa tài khoản thành công!",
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
                    "Lỗi xóa tài khoản: " + ex.Message);
            }
            finally
            {
                btnDelete.Enabled =
                    !string.IsNullOrWhiteSpace(txtId.Text);
            }
        }

        // ============================================
        // 12. Khóa tài khoản
        // PATCH /api/Users/{id}/lock
        // ============================================

        private async void btnLock_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                RetailDialog.Show(
                    "Vui lòng chọn tài khoản cần khóa!");

                return;
            }

            var result = RetailDialog.Show(
                $"Bạn có chắc muốn khóa tài khoản mã {id} không?",
                "Xác nhận khóa tài khoản",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Patch,
                    $"Users/{id}/lock");

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show(
                        "Khóa tài khoản thành công!",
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
                    "Lỗi khóa tài khoản: " + ex.Message);
            }
        }

        // ============================================
        // 13. Mở khóa tài khoản
        // PATCH /api/Users/{id}/unlock
        // ============================================

        private async void btnUnlock_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                RetailDialog.Show(
                    "Vui lòng chọn tài khoản cần mở khóa!");

                return;
            }

            var result = RetailDialog.Show(
                $"Bạn có chắc muốn mở khóa tài khoản mã {id} không?",
                "Xác nhận mở khóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Patch,
                    $"Users/{id}/unlock");

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show(
                        "Mở khóa tài khoản thành công!",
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
                    "Lỗi mở khóa tài khoản: " + ex.Message);
            }
        }

        // ============================================
        // 14. Đặt lại mật khẩu nhân viên
        // PUT /api/Users/{id}/reset-password
        // ============================================

        private async void btnResetPassword_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                RetailDialog.Show(
                    "Vui lòng chọn tài khoản cần đặt lại mật khẩu!");

                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                RetailDialog.Show(
                    "Vui lòng nhập mật khẩu mới!");

                txtPassword.Focus();

                return;
            }

            if (txtPassword.Text.Length < 12)
            {
                RetailDialog.Show(
                    "Mật khẩu mới phải có ít nhất 12 ký tự!");

                txtPassword.Focus();

                return;
            }

            var result = RetailDialog.Show(
                $"Bạn có muốn đặt lại mật khẩu cho tài khoản mã {id}?",
                "Xác nhận đặt lại mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            var data = new
            {
                NewPassword = txtPassword.Text
            };

            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Put,
                    $"Users/{id}/reset-password",
                    data);

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show(
                        "Đặt lại mật khẩu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtPassword.Clear();

                    chkShowPassword.Checked = false;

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
                    "Lỗi đặt lại mật khẩu: " + ex.Message);
            }
        }

        // ============================================
        // 15. Tìm kiếm tài khoản
        // GET /api/Users/search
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

            await LoadDataAsync(
                $"Users/search?keyword=" +
                Uri.EscapeDataString(keyword));
        }

        // ============================================
        // 16. Hiện hoặc ẩn mật khẩu
        // ============================================

        private void chkShowPassword_CheckedChanged(
            object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        // ============================================
        // 17. Nút làm mới
        // ============================================

        private async void btnClear_Click(
            object? sender, EventArgs e)
        {
            ClearInputs();

            txtKeyword.Clear();

            dgvUsers.ClearSelection();

            await LoadDataAsync();
        }

        // ============================================
        // 18. Xóa nội dung các ô nhập liệu
        // ============================================

        private void ClearInputs()
        {
            txtId.Clear();

            txtUsername.Clear();

            txtFullName.Clear();

            txtPassword.Clear();

            txtStatus.Clear();

            cboRole.SelectedItem = "Cashier";

            chkShowPassword.Checked = false;

            txtPassword.UseSystemPasswordChar = true;

            txtStatus.BackColor = Color.Honeydew;

            txtStatus.ForeColor = Color.DarkGreen;

            // Vô hiệu hóa khi chưa chọn tài khoản
            btnLock.Enabled = false;

            btnUnlock.Enabled = false;

            btnResetPassword.Enabled = false;

            btnUpdate.Enabled = false;

            btnDelete.Enabled = false;
        }
    }

    // ============================================
    // DTO nhận dữ liệu tài khoản từ Web API
    // ============================================

    public class UserDto
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        // Chuyển trạng thái sang tiếng Việt
        public string StatusText =>
            IsActive ? "Đang hoạt động" : "Đã khóa";
    }
}