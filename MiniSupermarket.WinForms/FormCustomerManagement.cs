using static MiniSupermarket.WinForms.UITheme;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private void BuildWorkspace()
        {
            Prepare(this, 900, 475);
            var create = new Button();
            var tools = Tools("khách hàng", "Tìm theo tên hoặc số điện thoại…", txtKeyword, btnSearch, create, btnLoad);
            var fields = Inputs(("Mã khách hàng", txtCustomerId), ("Họ tên", txtCustomerName),
                ("Số điện thoại", txtPhoneNumber), ("Địa chỉ", txtAddress),
                ("Điểm tích lũy", txtRewardPoints), ("Hạng thành viên", cboMembershipRank));
            Management(this, null, tools, dgvCustomers, create, btnAdd, btnUpdate, btnDelete, ClearInputs, fields, 132);
        }

        public FormCustomerManagement()
        {
            InitializeComponent();

            // Đăng ký sự kiện, tránh đăng ký trùng
            Load -= FormCustomerManagement_Load;
            Load += FormCustomerManagement_Load;

            btnLoad.Click -= btnLoad_Click;
            btnLoad.Click += btnLoad_Click;

            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;

            dgvCustomers.CellClick -= dgvCustomers_CellClick;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            BuildWorkspace();
        }

        // Tạo HttpClient có đính kèm JWT Token
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7267/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        // Tự động tải dữ liệu khi mở Form
        private async void FormCustomerManagement_Load(
            object? sender, EventArgs e)
        {
            // Phân quyền giao diện
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }
            else
            {
                btnDelete.Enabled = true;
                btnDelete.Text = "Xóa";
            }

            // Hiển thị quyền hiện tại trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            txtCustomerId.ReadOnly = true;

            if (cboMembershipRank.Items.Count == 0)
            {
                cboMembershipRank.Items.AddRange(
                    new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            }

            cboMembershipRank.SelectedIndex = 0;
            txtRewardPoints.Text = "0";

            await LoadCustomersAsync();
        }

        // 1. Lấy danh sách khách hàng
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                var customers = await client
                    .GetFromJsonAsync<List<CustomerDto>>("customers");

                dgvCustomers.DataSource = customers;

                dgvCustomers.ClearSelection();
            }
            catch (Exception ex)
            {
                RetailDialog.Show(
                    "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Nút tải lại dữ liệu
        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();

            await LoadCustomersAsync();
        }

        // Chọn một khách hàng trong bảng
        private void dgvCustomers_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvCustomers.Rows[e.RowIndex].DataBoundItem
                is not CustomerDto customer)
                return;

            txtCustomerId.Text = customer.CustomerId.ToString();
            txtCustomerName.Text = customer.CustomerName;
            txtPhoneNumber.Text = customer.PhoneNumber;
            txtAddress.Text = customer.Address ?? "";
            txtRewardPoints.Text = customer.RewardPoints.ToString();
            cboMembershipRank.Text = customer.MembershipRank;
        }

        // Kiểm tra dữ liệu nhập
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                RetailDialog.Show("Vui lòng nhập tên khách hàng!");
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                RetailDialog.Show("Vui lòng nhập số điện thoại!");
                txtPhoneNumber.Focus();
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text, out int points)
                || points < 0)
            {
                RetailDialog.Show(
                    "Điểm tích lũy phải là số nguyên không âm!");

                txtRewardPoints.Focus();
                return false;
            }

            if (cboMembershipRank.SelectedIndex < 0)
            {
                RetailDialog.Show("Vui lòng chọn hạng thành viên!");
                return false;
            }

            return true;
        }

        // 2. Thêm khách hàng
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = int.Parse(txtRewardPoints.Text),
                    MembershipRank = cboMembershipRank.Text
                };

                using var response = await client
                    .PostAsJsonAsync("customers", newCustomer);

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show("Thêm khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else if (response.StatusCode ==
                    System.Net.HttpStatusCode.Conflict)
                {
                    RetailDialog.Show("Số điện thoại đã tồn tại!");
                }
                else
                {
                    await ShowApiErrorAsync(response,
                        "Thêm khách hàng thất bại!");
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show("Lỗi: " + ex.Message);
            }
        }

        // 3. Cập nhật khách hàng
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                RetailDialog.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            if (!ValidateInputs())
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                var updateCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = int.Parse(txtRewardPoints.Text),
                    MembershipRank = cboMembershipRank.Text
                };

                using var response = await client
                    .PutAsJsonAsync($"customers/{id}", updateCustomer);

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show("Cập nhật khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else if (response.StatusCode ==
                    System.Net.HttpStatusCode.Conflict)
                {
                    RetailDialog.Show("Số điện thoại đã tồn tại!");
                }
                else
                {
                    await ShowApiErrorAsync(response,
                        "Cập nhật khách hàng thất bại!");
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show("Lỗi: " + ex.Message);
            }
        }

        // 4. Xóa khách hàng
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            // Kiểm tra quyền Admin
            if (SessionManager.CurrentRole != "Admin")
            {
                RetailDialog.Show(
                    "Bạn không có quyền xóa khách hàng!",
                    "Từ chối truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                RetailDialog.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            var confirm = RetailDialog.Show(
                $"Bạn có chắc muốn xóa khách hàng {txtCustomerName.Text}?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                using var response = await client
                    .DeleteAsync($"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show("Xóa khách hàng thành công!");

                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    await ShowApiErrorAsync(response,
                        "Xóa khách hàng thất bại!");
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show("Lỗi: " + ex.Message);
            }
        }

        // 5. Tìm kiếm khách hàng
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            ClearInputs();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();

                var result = await client
                    .GetFromJsonAsync<List<CustomerDto>>(
                        $"customers/search?keyword={Uri.EscapeDataString(keyword)}");

                dgvCustomers.DataSource = result;
                dgvCustomers.ClearSelection();

                if (result == null || result.Count == 0)
                {
                    RetailDialog.Show("Không tìm thấy khách hàng phù hợp!");
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // Hiển thị lỗi trả về từ Backend
        private async Task ShowApiErrorAsync(
            HttpResponseMessage response, string defaultMessage)
        {
            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                RetailDialog.Show(
                    "Phiên đăng nhập đã hết hạn hoặc chưa đăng nhập!");
            }
            else if (response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden)
            {
                RetailDialog.Show("Bạn không có quyền thực hiện chức năng này!");
            }
            else if (response.StatusCode ==
                System.Net.HttpStatusCode.BadRequest)
            {
                string error = await response.Content.ReadAsStringAsync();

                RetailDialog.Show(
                    "Dữ liệu không hợp lệ!\n" + error,
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                RetailDialog.Show(defaultMessage);
            }
        }

        // Xóa dữ liệu trên các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";

            cboMembershipRank.SelectedIndex = 0;
            dgvCustomers.ClearSelection();
        }

        private void cboMembershipRank_SelectedIndexChanged(
            object sender, EventArgs e)
        {
        }
    }

    // DTO nhận dữ liệu JSON từ Backend
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Address { get; set; }

        public int RewardPoints { get; set; }

        public string MembershipRank { get; set; } = "Chuẩn";
    }
}