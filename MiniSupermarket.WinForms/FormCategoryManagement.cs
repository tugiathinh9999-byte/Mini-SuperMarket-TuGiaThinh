using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7267/api/")
        };

        public FormCategoryManagement()
        {
            InitializeComponent();

            Load += FormCategoryManagement_Load;
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            dgvCategories.CellClick += dgvCategories_CellClick;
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
                var categories = await _client
                    .GetFromJsonAsync<List<CategoryDto>>("categories");

                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message);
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
                var response = await _client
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
                var response = await _client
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
                var response = await _client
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
                var categories = await _client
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

        private void btnCustomers_Click(object sender, EventArgs e)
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