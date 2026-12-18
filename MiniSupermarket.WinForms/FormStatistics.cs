using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormStatistics : Form
    {
        private readonly CultureInfo vietnamCulture =
            CultureInfo.GetCultureInfo("vi-VN");

        private readonly Label lblTotalOrders = new();
        private readonly Label lblPaidOrders = new();
        private readonly Label lblCancelledOrders = new();
        private readonly Label lblTotalRevenue = new();
        private readonly Label lblTodayRevenue = new();
        private readonly Label lblTodayOrders = new();
        private readonly Label lblTotalProductsSold = new();
        private readonly Label lblLastUpdate = new();

        private readonly Button btnRefresh = new();
        private readonly Button btnClose = new();

        // ============================================
        // 1. Khởi tạo Form thống kê
        // ============================================

        public FormStatistics()
        {
            InitializeComponent();

            InitializeStatisticsUI();

            Load -= FormStatistics_Load;
            Load += FormStatistics_Load;
        }

        // ============================================
        // 2. Xây dựng giao diện thống kê
        // ============================================

        private void InitializeStatisticsUI()
        {
            Text = "Đà Lạt Farm - Thống kê doanh thu";

            ClientSize = new Size(1150, 700);

            MinimumSize = new Size(1000, 700);

            StartPosition = FormStartPosition.CenterParent;

            BackColor = Color.FromArgb(240, 245, 242);

            Font = new Font("Segoe UI", 10F);

            // Bố cục chính
            TableLayoutPanel mainLayout = new();

            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 1;
            mainLayout.RowCount = 4;

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 110));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 75));

            Controls.Add(mainLayout);

            // ============================================
            // Tiêu đề
            // ============================================

            Panel headerPanel = new Panel();

            headerPanel.Dock = DockStyle.Fill;

            headerPanel.BackColor =
                Color.FromArgb(27, 94, 32);

            headerPanel.Margin = new Padding(0);

            Label lblTitle = new Label();

            lblTitle.Text = "THỐNG KÊ DOANH THU";

            lblTitle.Font = new Font(
                "Segoe UI", 22F, FontStyle.Bold);

            lblTitle.ForeColor = Color.White;

            lblTitle.AutoSize = true;

            lblTitle.Location = new Point(25, 12);

            headerPanel.Controls.Add(lblTitle);

            Label lblSubtitle = new Label();

            lblSubtitle.Text =
                "Siêu thị Mini Rau sạch Đà Lạt Farm";

            lblSubtitle.Font = new Font(
                "Segoe UI", 12F);

            lblSubtitle.ForeColor = Color.Honeydew;

            lblSubtitle.AutoSize = true;

            lblSubtitle.Location = new Point(30, 65);

            headerPanel.Controls.Add(lblSubtitle);

            Label lblRole = new Label();

            lblRole.Text =
                $"Quyền truy cập: {SessionManager.CurrentRole}";

            lblRole.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            lblRole.ForeColor = Color.White;

            lblRole.Dock = DockStyle.Right;

            lblRole.Width = 250;

            lblRole.TextAlign =
                ContentAlignment.MiddleCenter;

            headerPanel.Controls.Add(lblRole);

            mainLayout.Controls.Add(headerPanel, 0, 0);

            // ============================================
            // Khu vực các thẻ thống kê
            // ============================================

            TableLayoutPanel statisticsLayout = new();

            statisticsLayout.Dock = DockStyle.Fill;

            statisticsLayout.Padding = new Padding(15);

            statisticsLayout.ColumnCount = 3;

            statisticsLayout.RowCount = 3;

            for (int i = 0; i < 3; i++)
            {
                statisticsLayout.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        100F / 3));

                statisticsLayout.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent,
                        100F / 3));
            }

            // Thẻ 1 - Tổng hóa đơn
            Panel cardTotalOrders = CreateCard(
                "TỔNG HÓA ĐƠN",
                lblTotalOrders,
                Color.FromArgb(30, 136, 229));

            statisticsLayout.Controls.Add(
                cardTotalOrders, 0, 0);

            // Thẻ 2 - Đã thanh toán
            Panel cardPaidOrders = CreateCard(
                "ĐÃ THANH TOÁN",
                lblPaidOrders,
                Color.FromArgb(46, 125, 50));

            statisticsLayout.Controls.Add(
                cardPaidOrders, 1, 0);

            // Thẻ 3 - Đã hủy
            Panel cardCancelledOrders = CreateCard(
                "HÓA ĐƠN ĐÃ HỦY",
                lblCancelledOrders,
                Color.FromArgb(198, 40, 40));

            statisticsLayout.Controls.Add(
                cardCancelledOrders, 2, 0);

            // Thẻ 4 - Tổng doanh thu
            Panel cardTotalRevenue = CreateCard(
                "TỔNG DOANH THU",
                lblTotalRevenue,
                Color.FromArgb(0, 121, 107));

            statisticsLayout.Controls.Add(
                cardTotalRevenue, 0, 1);

            // Thẻ 5 - Doanh thu hôm nay
            Panel cardTodayRevenue = CreateCard(
                "DOANH THU HÔM NAY",
                lblTodayRevenue,
                Color.FromArgb(239, 108, 0));

            statisticsLayout.Controls.Add(
                cardTodayRevenue, 1, 1);

            // Thẻ 6 - Hóa đơn hôm nay
            Panel cardTodayOrders = CreateCard(
                "HÓA ĐƠN HÔM NAY",
                lblTodayOrders,
                Color.FromArgb(94, 53, 177));

            statisticsLayout.Controls.Add(
                cardTodayOrders, 2, 1);

            // Thẻ 7 - Tổng sản phẩm đã bán
            Panel cardProductsSold = CreateCard(
                "TỔNG SỐ SẢN PHẨM ĐÃ BÁN",
                lblTotalProductsSold,
                Color.FromArgb(0, 105, 92));

            statisticsLayout.Controls.Add(
                cardProductsSold, 0, 2);

            statisticsLayout.SetColumnSpan(
                cardProductsSold, 3);

            mainLayout.Controls.Add(
                statisticsLayout, 0, 1);

            // ============================================
            // Thời gian cập nhật
            // ============================================

            lblLastUpdate.Text =
                "Đang tải dữ liệu thống kê...";

            lblLastUpdate.Dock = DockStyle.Fill;

            lblLastUpdate.Font = new Font(
                "Segoe UI", 10F, FontStyle.Italic);

            lblLastUpdate.ForeColor = Color.DimGray;

            lblLastUpdate.TextAlign =
                ContentAlignment.MiddleLeft;

            lblLastUpdate.Padding =
                new Padding(25, 0, 0, 0);

            mainLayout.Controls.Add(
                lblLastUpdate, 0, 2);

            // ============================================
            // Khu vực nút chức năng
            // ============================================

            FlowLayoutPanel buttonPanel = new();

            buttonPanel.Dock = DockStyle.Fill;

            buttonPanel.FlowDirection =
                FlowDirection.RightToLeft;

            buttonPanel.Padding =
                new Padding(15, 5, 20, 5);

            // Nút đóng
            btnClose.Text = "Đóng";

            btnClose.Size = new Size(150, 45);

            btnClose.BackColor = Color.Firebrick;

            btnClose.ForeColor = Color.White;

            btnClose.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            btnClose.FlatStyle = FlatStyle.Flat;

            btnClose.FlatAppearance.BorderSize = 0;

            btnClose.Cursor = Cursors.Hand;

            btnClose.UseVisualStyleBackColor = false;

            btnClose.Click += btnClose_Click;

            buttonPanel.Controls.Add(btnClose);

            // Nút làm mới
            btnRefresh.Text = "Làm mới dữ liệu";

            btnRefresh.Size = new Size(190, 45);

            btnRefresh.BackColor =
                Color.FromArgb(27, 94, 32);

            btnRefresh.ForeColor = Color.White;

            btnRefresh.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            btnRefresh.FlatStyle = FlatStyle.Flat;

            btnRefresh.FlatAppearance.BorderSize = 0;

            btnRefresh.Cursor = Cursors.Hand;

            btnRefresh.UseVisualStyleBackColor = false;

            btnRefresh.Click += btnRefresh_Click;

            buttonPanel.Controls.Add(btnRefresh);

            mainLayout.Controls.Add(buttonPanel, 0, 3);
        }

        // ============================================
        // 3. Hàm tạo thẻ thống kê
        // ============================================

        private Panel CreateCard(
            string title,
            Label valueLabel,
            Color backgroundColor)
        {
            Panel card = new Panel();

            card.Dock = DockStyle.Fill;

            card.BackColor = backgroundColor;

            card.Margin = new Padding(10);

            card.Padding = new Padding(10);

            // Tiêu đề thẻ
            Label titleLabel = new Label();

            titleLabel.Text = title;

            titleLabel.Dock = DockStyle.Top;

            titleLabel.Height = 40;

            titleLabel.Font = new Font(
                "Segoe UI", 11F, FontStyle.Bold);

            titleLabel.ForeColor = Color.White;

            titleLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            // Giá trị thống kê
            valueLabel.Text = "---";

            valueLabel.Dock = DockStyle.Fill;

            valueLabel.Font = new Font(
                "Segoe UI", 19F, FontStyle.Bold);

            valueLabel.ForeColor = Color.White;

            valueLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            valueLabel.AutoEllipsis = true;

            card.Controls.Add(valueLabel);

            card.Controls.Add(titleLabel);

            return card;
        }

        // ============================================
        // 4. Tạo HttpClient đính kèm JWT Token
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
        // 5. Kiểm tra quyền khi mở Form
        // ============================================

        private async void FormStatistics_Load(
            object? sender, EventArgs e)
        {
            // Chỉ Admin được xem thống kê
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền xem thống kê doanh thu!",
                    "Phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();

                return;
            }

            await LoadStatisticsAsync();
        }

        // ============================================
        // 6. Lấy dữ liệu thống kê từ Web API
        // GET /api/Orders/statistics
        // ============================================

        private async Task LoadStatisticsAsync()
        {
            try
            {
                btnRefresh.Enabled = false;

                btnRefresh.Text = "Đang tải...";

                lblLastUpdate.Text =
                    "Đang cập nhật dữ liệu thống kê...";

                using var client = GetAuthenticatedClient();

                using var response = await client
                    .GetAsync("orders/statistics");

                // Token hết hạn
                if (response.StatusCode ==
                    System.Net.HttpStatusCode.Unauthorized)
                {
                    lblLastUpdate.Text =
                        "Phiên đăng nhập đã hết hạn.";

                    MessageBox.Show(
                        "Phiên đăng nhập đã hết hạn. " +
                        "Vui lòng đăng nhập lại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();

                    return;
                }

                // Không đủ quyền
                if (response.StatusCode ==
                    System.Net.HttpStatusCode.Forbidden)
                {
                    lblLastUpdate.Text =
                        "Không đủ quyền truy cập.";

                    MessageBox.Show(
                        "Chỉ Admin được xem thống kê doanh thu!",
                        "Phân quyền",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();

                    return;
                }

                // Kiểm tra lỗi API
                if (!response.IsSuccessStatusCode)
                {
                    lblLastUpdate.Text =
                        "Không thể cập nhật dữ liệu.";

                    MessageBox.Show(
                        $"Lỗi API: {(int)response.StatusCode}",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // Đọc dữ liệu JSON từ API
                var statistics = await response.Content
                    .ReadFromJsonAsync<OrderStatisticsDto>();

                if (statistics == null)
                {
                    lblLastUpdate.Text =
                        "Không có dữ liệu thống kê.";

                    MessageBox.Show(
                        "Không nhận được dữ liệu thống kê!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Hiển thị dữ liệu
                DisplayStatistics(statistics);

                // Cập nhật thời gian
                lblLastUpdate.Text =
                    $"Cập nhật lần cuối: " +
                    $"{DateTime.Now:dd/MM/yyyy HH:mm:ss}";
            }
            catch (HttpRequestException ex)
            {
                lblLastUpdate.Text =
                    "Không kết nối được Web API.";

                MessageBox.Show(
                    "Không thể kết nối đến Server!\n\n" +
                    ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblLastUpdate.Text =
                    "Cập nhật dữ liệu thất bại.";

                MessageBox.Show(
                    "Lỗi tải dữ liệu thống kê: " +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnRefresh.Enabled = true;

                    btnRefresh.Text = "Làm mới dữ liệu";
                }
            }
        }

        // ============================================
        // 7. Hiển thị dữ liệu thống kê
        // ============================================

        private void DisplayStatistics(
            OrderStatisticsDto statistics)
        {
            // Tổng số hóa đơn
            lblTotalOrders.Text =
                statistics.TotalOrders.ToString(
                    "N0", vietnamCulture);

            // Hóa đơn đã thanh toán
            lblPaidOrders.Text =
                statistics.PaidOrders.ToString(
                    "N0", vietnamCulture);

            // Hóa đơn đã hủy
            lblCancelledOrders.Text =
                statistics.CancelledOrders.ToString(
                    "N0", vietnamCulture);

            // Tổng doanh thu
            lblTotalRevenue.Text =
                statistics.TotalRevenue.ToString(
                    "N0", vietnamCulture) + " đ";

            // Doanh thu hôm nay
            lblTodayRevenue.Text =
                statistics.TodayRevenue.ToString(
                    "N0", vietnamCulture) + " đ";

            // Số hóa đơn hôm nay
            lblTodayOrders.Text =
                statistics.TodayOrders.ToString(
                    "N0", vietnamCulture);

            // Tổng số sản phẩm đã bán
            lblTotalProductsSold.Text =
                statistics.TotalProductsSold.ToString(
                    "N0", vietnamCulture)
                + " sản phẩm";
        }

        // ============================================
        // 8. Nút làm mới dữ liệu
        // ============================================

        private async void btnRefresh_Click(
            object? sender, EventArgs e)
        {
            await LoadStatisticsAsync();
        }

        // ============================================
        // 9. Nút đóng Form
        // ============================================

        private void btnClose_Click(
            object? sender, EventArgs e)
        {
            Close();
        }
    }

    // ============================================
    // DTO nhận dữ liệu thống kê từ Web API
    // ============================================

    public class OrderStatisticsDto
    {
        // Tổng số hóa đơn
        public int TotalOrders { get; set; }

        // Hóa đơn đã thanh toán
        public int PaidOrders { get; set; }

        // Hóa đơn đã hủy
        public int CancelledOrders { get; set; }

        // Tổng doanh thu
        public decimal TotalRevenue { get; set; }

        // Doanh thu hôm nay
        public decimal TodayRevenue { get; set; }

        // Số hóa đơn hôm nay
        public int TodayOrders { get; set; }

        // Tổng số sản phẩm đã bán
        public int TotalProductsSold { get; set; }
    }
}