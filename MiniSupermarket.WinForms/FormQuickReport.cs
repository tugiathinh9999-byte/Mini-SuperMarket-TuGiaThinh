using static MiniSupermarket.WinForms.UITheme;
using System.Text.Json;
using System.Globalization;

namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker dtpReportDate = new()
    {
        Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 160
    };
    private readonly Button btnRunReport = new() { Text = "Xem báo cáo", AutoSize = true };
    private readonly Label lblTotalOrders = new(), lblTotalRevenue = new(), lblBestSeller = new();

    public FormQuickReport()
    {
        Prepare(this, 900, 315);
        var reload = Style(new Button(), "Tải lại", "Load");
        reload.Click += (_, _) => btnRunReport.PerformClick();
        var filters = Table([126, 180, 165, 112, -1], [-100], Caption("Ngày báo cáo", 10, true),
            Field(dtpReportDate), Style(btnRunReport, "Xem báo cáo", "Search", true), reload);
        filters.Padding = Gap(7);
        filters.BackColor = Color.White;
        filters.Margin = Gap(5);
        var cards = Table([-32, -29, -39], [-100],
            Metric("Tổng doanh thu", lblTotalRevenue, "Money", Primary, Mint, true),
            Metric("Tổng số hóa đơn", lblTotalOrders, "Bill", Info, Hex("E6F1FE"), true),
            Metric("Sản phẩm bán chạy nhất", lblBestSeller, "Product", Hex("A35200"), Hex("FFF1DC"), true));
        lblBestSeller.Font = Face(14, true);
        ClearValues();
        Finish(this, Table([-100], [74, 174, -100], filters, cards));

        btnRunReport.Click += RunReport;
        Shown += RunReport;
        dtpReportDate.ValueChanged += (_, _) => ClearValues();
    }

    private void ClearValues() => lblTotalOrders.Text = lblTotalRevenue.Text = lblBestSeller.Text = "—";

    private async void RunReport(object? sender, EventArgs e)
    {
        ClearValues();
        if (SessionManager.CurrentRole != "Admin") return;
        dtpReportDate.Enabled = btnRunReport.Enabled = false;
        try
        {
            string date = dtpReportDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string json = await ApiClientService.GetDataWithTokenAsync($"Orders/quick-report?date={date}");
            if (IsDisposed || SessionManager.CurrentRole != "Admin") return;
            using var data = JsonDocument.Parse(json);
            var report = data.RootElement;
            lblTotalOrders.Text = report.GetProperty("totalOrders").GetInt32().ToString();
            lblTotalRevenue.Text = report.GetProperty("totalRevenue").GetDecimal()
                .ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
            lblBestSeller.Text = report.GetProperty("bestSeller").GetString() ?? "Chưa có giao dịch";
        }
        catch (Exception ex)
        {
            if (!IsDisposed) RetailDialog.Show(this, ex.Message, "Không thể tải báo cáo");
        }
        finally
        {
            if (!IsDisposed) dtpReportDate.Enabled = btnRunReport.Enabled = true;
        }
    }
}
