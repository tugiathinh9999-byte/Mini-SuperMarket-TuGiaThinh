using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();

            Load -= FormCategoryManagement_Load;
            Load += FormCategoryManagement_Load;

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

            dgvCategories.CellClick -= dgvCategories_CellClick;
            dgvCategories.CellClick += dgvCategories_CellClick;

            btnCustomers.Click -= btnCustomers_Click;
            btnCustomers.Click += btnCustomers_Click;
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

        private void label3_Click(object? sender, EventArgs e)
        {
        }

        // Tải dữ liệu khi mở Form
        private async void FormCategoryManagement_Load(
            object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Lấy danh sách nhóm hàng
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();

                var categories = await client
                    .GetFromJsonAsync<List<CategoryDto>>("categories");

                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message);
            }
        }

        // Nút tải dữ liệu
        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Chọn dòng trong bảng
        private void dgvCategories_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvCategories.Rows[e.RowIndex];

                txtId.Text = row.Cells["CategoryId"]
                    .Value?.ToString() ?? "";

                txtCategoryName.Text = row.Cells["CategoryName"]
                    .Value?.ToString() ?? "";

                txtDescription.Text = row.Cells["Description"]
                    .Value?.ToString() ?? "";
            }
        }

        // Thêm nhóm hàng
        private async void btnAdd_Click(
            object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!");
                return;
            }

            var category = new
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = GetAuthenticatedClient();

                var response = await client
                    .PostAsJsonAsync("categories", category);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm nhóm hàng thành công!");
                    ClearInputs();
                    await LoadDataAsync();
                }
                else
                {
                    MessageBox.Show("Thêm nhóm hàng thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Sửa nhóm hàng
        private async void btnUpdate_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!");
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
                using var client = GetAuthenticatedClient();

                var response = await client
                    .PutAsJsonAsync($"categories/{id}", category);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!");
                    ClearInputs();
                    await LoadDataAsync();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Xóa nhóm hàng
        private async void btnDelete_Click(
            object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!");
                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa nhóm hàng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using var client = GetAuthenticatedClient();

                var response = await client
                    .DeleteAsync($"categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!");
                    ClearInputs();
                    await LoadDataAsync();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Tìm kiếm nhóm hàng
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

                var categories = await client
                    .GetFromJsonAsync<List<CategoryDto>>(
                        $"categories/search?keyword={Uri.EscapeDataString(keyword)}");

                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // Xóa nội dung ô nhập liệu
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        // Mở Form quản lý khách hàng
        private void btnCustomers_Click(
            object? sender, EventArgs e)
        {
            using var form = new FormCustomerManagement();
            form.ShowDialog();
        }
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}