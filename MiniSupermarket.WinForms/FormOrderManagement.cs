using static MiniSupermarket.WinForms.UITheme;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        // Kết nối Web API
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7267/api/")
        };

        // Định dạng tiền Việt Nam
        private readonly CultureInfo _culture =
            CultureInfo.GetCultureInfo("vi-VN");

        // Hóa đơn đang được chọn
        private OrderDto? _selectedOrder;

        // Kiểm tra quyền Admin
        private bool IsAdmin =>
            SessionManager.CurrentRole == "Admin";

        // Trạng thái xử lý dữ liệu
        private bool _isBusy = false;

        // Khởi tạo Form
        public FormOrderManagement()
        {
            InitializeComponent();

            // Đăng ký sự kiện
            Load += FormOrderManagement_Load;

            btnLoad.Click += btnLoad_Click;

            btnSearch.Click += btnSearch_Click;

            btnFilterDate.Click += btnFilterDate_Click;

            btnCancelOrder.Click += btnCancelOrder_Click;

            btnClear.Click += btnClear_Click;

            dgvOrders.CellClick += dgvOrders_CellClick;

            txtKeyword.KeyDown += txtKeyword_KeyDown;
            BuildWorkspace();
        }

        private readonly Button reprint = new() { Enabled = false, Name = "btnReprint" };

        private void BuildWorkspace()
        {
            Prepare(this, 980, 555);
            Grid(dgvOrders);
            Grid(dgvOrderDetails);
            txtKeyword.PlaceholderText = "Tìm theo số hóa đơn, tên khách hàng hoặc SĐT";
            var search = Table([-100, 109, 110, 116], [-100], Field(txtKeyword),
                Style(btnSearch, "Tìm", "Search", true), Style(btnLoad, "Tải lại", "Load"),
                Style(btnClear, "Làm mới"));
            var dates = Table([85, 152, 90, 152, 135, -100], [-100],
                Caption("Từ ngày"), Field(dtpFromDate), Caption("Đến ngày"), Field(dtpToDate),
                Style(btnFilterDate, "Lọc ngày"), Summary(lblTotalOrders));
            var details = Table([-1, -1, -1, -1], [-100], Summary(lblOrderId), Summary(lblCustomer),
                Summary(lblEmployee), Summary(lblStatus));
            var footer = Table([-1, -2, 150, 190], [-100], Summary(lblTotalQuantity),
                Summary(lblTotalAmount), Style(btnCancelOrder, "Hủy hóa đơn", danger: true),
                Style(reprint, "In lại hóa đơn", "Bill", true));
            reprint.Click += Reprint_Click;
            var layout = Table([-100], [50, 46, -52, 36, -48, 52], search, dates,
                dgvOrders, details, dgvOrderDetails, footer);
            layout.BackColor = Color.White;
            layout.Padding = Gap(10);
            ApplyPermissions();
            Finish(this, layout);

            static Label Summary(Label label)
            {
                label.AutoSize = false;
                label.AutoEllipsis = true;
                label.Dock = DockStyle.Fill;
                label.Font = Face(10, true);
                label.BackColor = Color.White;
                label.ForeColor = Ink;
                label.TextAlign = ContentAlignment.MiddleLeft;
                return label;
            }
        }



        private async void Reprint_Click(object? sender, EventArgs e)
        {
            if (_isBusy || _selectedOrder is not { Status: "Đã thanh toán" } selected) return;
            try
            {
                SetBusy(true);
                // Đọc lại trạng thái và đơn giá lúc bán, không tạo giao dịch mới.
                using var response = await SendApiAsync(HttpMethod.Get, $"Orders/{selected.OrderId}");
                if (IsDisposed) return;
                if (!response.IsSuccessStatusCode)
                {
                    ClearOrderDetails();
                    await ShowApiErrorAsync(response);
                    return;
                }
                var receipt = await response.Content.ReadFromJsonAsync<ReceiptData>();
                if (IsDisposed) return;
                if (receipt?.Order is not { Status: "Đã thanh toán" } order ||
                    order.OrderId != selected.OrderId || receipt.Details is not { Count: > 0 })
                {
                    ClearOrderDetails();
                    RetailDialog.Show("Không thể in lại. Hãy tải lại danh sách và kiểm tra trạng thái hóa đơn.");
                    return;
                }
                ReceiptPrinter.Reprint(this, receipt);
            }
            catch (Exception ex)
            {
                if (!IsDisposed) RetailDialog.Show("Không thể tải hóa đơn để in lại. " + ex.Message);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
        }

        // ============================================
        // 1. Khởi chạy Form quản lý hóa đơn
        // ============================================

        private async void FormOrderManagement_Load(
            object? sender, EventArgs e)
        {
            // Kiểm tra đăng nhập
            if (string.IsNullOrWhiteSpace(
                SessionManager.JwtToken))
            {
                RetailDialog.Show(
                    "Vui lòng đăng nhập hệ thống!");

                Close();
                return;
            }

            // Kiểm tra quyền truy cập
            if (SessionManager.CurrentRole is not ("Admin" or "Cashier"))
            {
                RetailDialog.Show(
                    "Bạn không có quyền quản lý hóa đơn!");

                Close();
                return;
            }

            // Phân quyền giao diện
            ApplyPermissions();

            // Thiết lập ngày mặc định
            dtpFromDate.Value = DateTime.Today.AddDays(-30);

            dtpToDate.Value = DateTime.Today;

            // Tải danh sách hóa đơn
            await LoadOrdersAsync();
            if (!IsDisposed) txtKeyword.Focus();
        }

        // ============================================
        // 2. Phân quyền quản lý hóa đơn
        // ============================================

        private void ApplyPermissions()
        {
            // Chỉ Admin được hủy hóa đơn
            btnCancelOrder.Visible = IsAdmin;

            btnCancelOrder.Enabled = false;

            Text = "Đà Lạt Farm - Quản lý hóa đơn - "
                + SessionManager.CurrentRole;
        }

        // ============================================
        // 3. Gửi yêu cầu API kèm JWT Token
        // ============================================

        private async Task<HttpResponseMessage> SendApiAsync(
            HttpMethod method,
            string endpoint)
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

            return await _client.SendAsync(request);
        }

        // ============================================
        // 4. Xử lý thông báo lỗi từ API
        // ============================================

        private async Task ShowApiErrorAsync(
            HttpResponseMessage response)
        {
            // Lỗi Token hết hạn
            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                RetailDialog.Show(
                    "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Lỗi không đủ quyền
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

                if (root.ValueKind == JsonValueKind.Object &&
                    root.TryGetProperty(
                        "message", out var error))
                {
                    message = error.ToString();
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
        // 5. Điều khiển trạng thái giao diện
        // ============================================

        private void SetBusy(bool busy)
        {
            if (IsDisposed) return;
            _isBusy = busy;
            txtKeyword.ReadOnly = busy;
            reprint.Enabled = !busy && _selectedOrder?.Status == "Đã thanh toán" &&
                dgvOrderDetails.Rows.Count > 0;

            btnLoad.Enabled = !busy;

            btnSearch.Enabled = !busy;

            btnClear.Enabled = !busy;

            btnFilterDate.Enabled = !busy;

            dgvOrders.Enabled = !busy;

            btnCancelOrder.Enabled =
                !busy &&
                IsAdmin &&
                _selectedOrder != null &&
                _selectedOrder.Status == "Đã thanh toán";

            UseWaitCursor = busy;
        }

        // ============================================
        // 6. Tải danh sách hóa đơn
        // GET /api/Orders
        // ============================================

        private async Task LoadOrdersAsync(
            string endpoint = "Orders", int? exactId = null)
        {
            try
            {
                SetBusy(true);

                ClearOrderDetails();

                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    endpoint);

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);

                    return;
                }

                var orders = await response.Content
                    .ReadFromJsonAsync<List<OrderDto>>()
                    ?? new List<OrderDto>();

                if (IsDisposed) return;
                if (exactId.HasValue) orders = orders.Where(o => o.OrderId == exactId.Value).ToList();
                dgvOrders.DataSource = orders;

                FormatOrdersGrid();

                dgvOrders.ClearSelection();

                // Hiển thị tổng số hóa đơn
                lblTotalOrders.Text =
                    $"Tổng số hóa đơn: {orders.Count}";

                if (orders.Count == 1 && exactId.HasValue)
                {
                    dgvOrders.Rows[0].Selected = true;
                    await SelectOrderAsync(orders[0]);
                }
                if (orders.Count == 0)
                {
                    RetailDialog.Show(
                        "Không tìm thấy hóa đơn phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show(
                    "Lỗi tải danh sách hóa đơn: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ============================================
        // 7. Định dạng bảng danh sách hóa đơn
        // ============================================

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns.Count == 0)
                return;

            // Đổi tên tiêu đề cột
            dgvOrders.Columns["OrderId"]!.HeaderText =
                "Mã HĐ";

            dgvOrders.Columns["CustomerName"]!.HeaderText =
                "Khách hàng";

            dgvOrders.Columns["PhoneNumber"]!.HeaderText =
                "Số điện thoại";

            dgvOrders.Columns["EmployeeName"]!.HeaderText =
                "Nhân viên";

            dgvOrders.Columns["OrderDate"]!.HeaderText =
                "Ngày lập";

            dgvOrders.Columns["TotalAmount"]!.HeaderText =
                "Tổng tiền (VNĐ)";

            dgvOrders.Columns["Status"]!.HeaderText =
                "Trạng thái";

            // Ẩn các cột mã không cần thiết
            dgvOrders.Columns["CustomerId"]!.Visible = false;

            dgvOrders.Columns["UserId"]!.Visible = false;

            // Điều chỉnh độ rộng cột
            dgvOrders.Columns["OrderId"]!.FillWeight = 55;

            dgvOrders.Columns["CustomerName"]!.FillWeight = 135;

            dgvOrders.Columns["PhoneNumber"]!.FillWeight = 105;

            dgvOrders.Columns["EmployeeName"]!.FillWeight = 135;

            dgvOrders.Columns["OrderDate"]!.FillWeight = 145;

            dgvOrders.Columns["TotalAmount"]!.FillWeight = 110;

            dgvOrders.Columns["Status"]!.FillWeight = 115;

            // Định dạng ngày tháng
            dgvOrders.Columns["OrderDate"]!
                .DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm";

            // Định dạng tiền Việt Nam
            dgvOrders.Columns["TotalAmount"]!
                .DefaultCellStyle.Format = "#,##0.##";

            dgvOrders.Columns["TotalAmount"]!
                .DefaultCellStyle.FormatProvider = _culture;

            // Căn phải cột tổng tiền
            dgvOrders.Columns["TotalAmount"]!
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // Căn giữa mã hóa đơn
            dgvOrders.Columns["OrderId"]!
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Căn giữa trạng thái
            dgvOrders.Columns["Status"]!
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Hiển thị màu theo trạng thái hóa đơn
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (row.DataBoundItem is OrderDto order)
                {
                    // Hóa đơn đã hủy
                    if (order.Status == "Đã hủy")
                    {
                        row.DefaultCellStyle.BackColor =
                            Color.MistyRose;

                        row.DefaultCellStyle.ForeColor =
                            Color.DarkRed;
                    }

                    // Hóa đơn đã thanh toán
                    else if (order.Status == "Đã thanh toán")
                    {
                        row.Cells["Status"].Style.ForeColor =
                            Color.ForestGreen;

                        row.Cells["Status"].Style.BackColor =
                            Color.Honeydew;
                    }
                }
            }
        }

        // ============================================
        // 8. Chọn hóa đơn trong bảng
        // ============================================

        private async void dgvOrders_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _isBusy)
                return;

            if (dgvOrders.Rows[e.RowIndex]
                .DataBoundItem is not OrderDto order)
            {
                return;
            }

            await SelectOrderAsync(order);
        }

        private async Task SelectOrderAsync(OrderDto order)
        {
            // Lưu hóa đơn đang chọn
            _selectedOrder = order;

            // Xóa chi tiết cũ
            dgvOrderDetails.DataSource = null;

            lblTotalQuantity.Text = "Tổng số lượng: 0";

            // Hiển thị thông tin hóa đơn
            lblOrderId.Text =
                $"Mã hóa đơn: {order.OrderId}";

            lblCustomer.Text =
                $"Khách hàng: {order.CustomerName}";

            lblEmployee.Text =
                $"Nhân viên: {order.EmployeeName}";

            lblStatus.Text =
                $"Trạng thái: {order.Status}";

            lblTotalAmount.Text =
                "TỔNG TIỀN: " +
                order.TotalAmount.ToString(
                    "#,##0.##", _culture) +
                " VNĐ";

            // Hiển thị màu trạng thái
            if (order.Status == "Đã hủy")
            {
                lblStatus.ForeColor = Color.Red;

                lblTotalAmount.ForeColor = Color.DimGray;
            }
            else
            {
                lblStatus.ForeColor = Color.DarkGreen;

                lblTotalAmount.ForeColor = Color.Firebrick;
            }

            // Tải chi tiết hóa đơn
            await LoadOrderDetailsAsync(order.OrderId);
        }

        // ============================================
        // 9. Tải chi tiết hóa đơn
        // GET /api/Orders/{id}/details
        // ============================================

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            try
            {
                SetBusy(true);

                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    $"Orders/{orderId}/details");

                if (!response.IsSuccessStatusCode)
                {
                    await ShowApiErrorAsync(response);

                    ClearOrderDetails();

                    return;
                }

                var details = await response.Content
                    .ReadFromJsonAsync<List<OrderDetailDto>>()
                    ?? new List<OrderDetailDto>();

                dgvOrderDetails.DataSource = details;

                FormatOrderDetailsGrid();

                dgvOrderDetails.ClearSelection();

                // Tính tổng số lượng sản phẩm
                long totalQuantity = details.Sum(
                    d => (long)d.Quantity);

                lblTotalQuantity.Text =
                    $"Tổng số lượng: {totalQuantity}";

                lblDetailTitle.Text =
                    $"CHI TIẾT HÓA ĐƠN #{orderId}";

                if (details.Count == 0)
                {
                    RetailDialog.Show(
                        "Hóa đơn không có sản phẩm!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ClearOrderDetails();

                RetailDialog.Show(
                    "Lỗi tải chi tiết hóa đơn: " +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ============================================
        // 10. Định dạng bảng chi tiết hóa đơn
        // ============================================

        private void FormatOrderDetailsGrid()
        {
            if (dgvOrderDetails.Columns.Count == 0)
                return;

            // Ẩn các cột không cần thiết
            dgvOrderDetails.Columns["OrderDetailId"]!
                .Visible = false;

            dgvOrderDetails.Columns["OrderId"]!
                .Visible = false;

            // Đổi tên các cột
            dgvOrderDetails.Columns["ProductId"]!
                .HeaderText = "Mã SP";

            dgvOrderDetails.Columns["ProductName"]!
                .HeaderText = "Tên sản phẩm";

            dgvOrderDetails.Columns["Barcode"]!
                .HeaderText = "Mã vạch";

            dgvOrderDetails.Columns["Quantity"]!
                .HeaderText = "Số lượng";

            dgvOrderDetails.Columns["UnitPrice"]!
                .HeaderText = "Đơn giá (VNĐ)";

            dgvOrderDetails.Columns["SubTotal"]!
                .HeaderText = "Thành tiền (VNĐ)";

            // Độ rộng cột
            dgvOrderDetails.Columns["ProductId"]!
                .FillWeight = 60;

            dgvOrderDetails.Columns["ProductName"]!
                .FillWeight = 170;

            dgvOrderDetails.Columns["Barcode"]!
                .FillWeight = 120;

            dgvOrderDetails.Columns["Quantity"]!
                .FillWeight = 75;

            dgvOrderDetails.Columns["UnitPrice"]!
                .FillWeight = 110;

            dgvOrderDetails.Columns["SubTotal"]!
                .FillWeight = 125;

            // Định dạng đơn giá
            dgvOrderDetails.Columns["UnitPrice"]!
                .DefaultCellStyle.Format = "#,##0.##";

            dgvOrderDetails.Columns["UnitPrice"]!
                .DefaultCellStyle.FormatProvider = _culture;

            // Định dạng thành tiền
            dgvOrderDetails.Columns["SubTotal"]!
                .DefaultCellStyle.Format = "#,##0.##";

            dgvOrderDetails.Columns["SubTotal"]!
                .DefaultCellStyle.FormatProvider = _culture;

            // Căn giữa mã sản phẩm
            dgvOrderDetails.Columns["ProductId"]!
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Căn giữa số lượng
            dgvOrderDetails.Columns["Quantity"]!
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Căn phải đơn giá
            dgvOrderDetails.Columns["UnitPrice"]!
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // Căn phải thành tiền
            dgvOrderDetails.Columns["SubTotal"]!
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        // ============================================
        // 11. Nút tải dữ liệu
        // ============================================

        private async void btnLoad_Click(
            object? sender, EventArgs e)
        {
            if (_isBusy)
                return;

            txtKeyword.Clear();

            await LoadOrdersAsync();
        }

        // ============================================
        // 12. Tìm kiếm hóa đơn
        // GET /api/Orders/search
        // ============================================

        private async void btnSearch_Click(
            object? sender, EventArgs e)
        {
            if (_isBusy)
                return;

            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadOrdersAsync();

                return;
            }

            int? exactId = null;
            if (!keyword.StartsWith('0') && int.TryParse(keyword.TrimStart('#'),
                NumberStyles.None, CultureInfo.InvariantCulture, out int manual) && manual > 0)
            {
                exactId = manual;
            }
            string query = exactId?.ToString(CultureInfo.InvariantCulture) ?? keyword;
            await LoadOrdersAsync("Orders/search?keyword=" + Uri.EscapeDataString(query), exactId);
            if (!IsDisposed)
            {
                txtKeyword.Focus();
                txtKeyword.SelectAll();
            }
        }

        // ============================================
        // 13. Nhấn Enter để tìm kiếm
        // ============================================

        private void txtKeyword_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                btnSearch.PerformClick();
            }
        }

        // ============================================
        // 14. Lọc hóa đơn theo ngày
        // GET /api/Orders/filter-date
        // ============================================

        private async void btnFilterDate_Click(
            object? sender, EventArgs e)
        {
            if (_isBusy)
                return;

            DateTime fromDate = dtpFromDate.Value.Date;

            DateTime toDate = dtpToDate.Value.Date;

            // Kiểm tra khoảng thời gian
            if (fromDate > toDate)
            {
                RetailDialog.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            txtKeyword.Clear();

            // Định dạng ngày gửi lên Web API
            string startDate = fromDate.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            string endDate = toDate.ToString(
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            await LoadOrdersAsync(
                $"Orders/filter-date?fromDate={startDate}" +
                $"&toDate={endDate}");
        }

        // ============================================
        // 15. Hủy hóa đơn - Chỉ Admin
        // PATCH /api/Orders/{id}/cancel
        // ============================================

        private async void btnCancelOrder_Click(
            object? sender, EventArgs e)
        {
            if (_isBusy)
                return;

            // Kiểm tra quyền Admin
            if (!IsAdmin)
            {
                RetailDialog.Show(
                    "Bạn không có quyền hủy hóa đơn!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Kiểm tra hóa đơn đang chọn
            if (_selectedOrder == null)
            {
                RetailDialog.Show(
                    "Vui lòng chọn hóa đơn cần hủy!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvOrders.SelectedRows.Count == 0 ||
                dgvOrders.SelectedRows[0].DataBoundItem
                    is not OrderDto selectedRow ||
                selectedRow.OrderId != _selectedOrder.OrderId)
            {
                RetailDialog.Show(
                    "Vui lòng nhấn chọn lại dòng hóa đơn cần hủy!");

                return;
            }

            // Kiểm tra hóa đơn đã hủy
            if (_selectedOrder.Status == "Đã hủy")
            {
                RetailDialog.Show(
                    "Hóa đơn đã được hủy trước đó!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_selectedOrder.Status != "Đã thanh toán")
            {
                RetailDialog.Show(
                    "Trạng thái hóa đơn không cho phép hủy!");

                return;
            }

            int orderId = _selectedOrder.OrderId;

            // Xác nhận hủy hóa đơn
            var result = RetailDialog.Show(
                "XÁC NHẬN HỦY HÓA ĐƠN\n\n" +

                $"Mã hóa đơn: {_selectedOrder.OrderId}\n" +

                $"Khách hàng: {_selectedOrder.CustomerName}\n" +

                $"Nhân viên: {_selectedOrder.EmployeeName}\n" +

                $"Ngày lập: {_selectedOrder.OrderDate:dd/MM/yyyy HH:mm}\n" +

                $"Tổng tiền: {_selectedOrder.TotalAmount.ToString("#,##0.##", _culture)} VNĐ\n\n" +

                "Số lượng sản phẩm sẽ được hoàn lại kho.\n" +

                "Bạn có chắc chắn muốn hủy hóa đơn này không?",

                "Xác nhận hủy hóa đơn",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Warning,

                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            try
            {
                SetBusy(true);

                btnCancelOrder.Text = "ĐANG XỬ LÝ...";

                using var response = await SendApiAsync(
                    HttpMethod.Patch,
                    $"Orders/{orderId}/cancel");

                if (response.IsSuccessStatusCode)
                {
                    RetailDialog.Show(
                        "Hủy hóa đơn và hoàn lại tồn kho thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtKeyword.Clear();

                    ClearOrderDetails();

                    await LoadOrdersAsync();
                }
                else
                {
                    await ShowApiErrorAsync(response);
                }
            }
            catch (Exception ex)
            {
                RetailDialog.Show(
                    "Không xác nhận được kết quả hủy hóa đơn.\n" +
                    "Vui lòng tải lại danh sách để kiểm tra.\n\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnCancelOrder.Text = "HỦY HÓA ĐƠN";

                SetBusy(false);
            }
        }

        // ============================================
        // 16. Làm mới giao diện
        // ============================================

        private async void btnClear_Click(
            object? sender, EventArgs e)
        {
            if (_isBusy)
                return;

            txtKeyword.Clear();

            dtpFromDate.Value = DateTime.Today.AddDays(-30);

            dtpToDate.Value = DateTime.Today;

            dgvOrders.ClearSelection();

            ClearOrderDetails();

            await LoadOrdersAsync();
        }

        // ============================================
        // 17. Xóa thông tin hóa đơn đang chọn
        // ============================================

        private void ClearOrderDetails()
        {
            reprint.Enabled = false;
            _selectedOrder = null;

            dgvOrderDetails.DataSource = null;

            lblOrderId.Text = "Mã hóa đơn: ---";

            lblCustomer.Text = "Khách hàng: ---";

            lblEmployee.Text = "Nhân viên: ---";

            lblStatus.Text = "Trạng thái: ---";

            lblStatus.ForeColor = Color.DarkGreen;

            lblDetailTitle.Text = "CHI TIẾT HÓA ĐƠN";

            lblTotalQuantity.Text = "Tổng số lượng: 0";

            lblTotalAmount.Text = "TỔNG TIỀN: 0 VNĐ";

            lblTotalAmount.ForeColor = Color.Firebrick;

            btnCancelOrder.Enabled = false;
        }
    }

    // ============================================
    // DTO nhận thông tin hóa đơn từ Web API
    // ============================================

    public class OrderDto
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        public int UserId { get; set; }

        public string EmployeeName { get; set; }
            = string.Empty;

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }
            = string.Empty;
    }

    // ============================================
    // DTO nhận chi tiết hóa đơn từ Web API
    // ============================================

    public class OrderDetailDto
    {
        public int OrderDetailId { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; }
            = string.Empty;

        public string Barcode { get; set; }
            = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal SubTotal { get; set; }
    }
}