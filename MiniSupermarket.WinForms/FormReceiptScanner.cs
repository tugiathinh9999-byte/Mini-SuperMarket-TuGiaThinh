using System.Globalization;
using System.Net.Http.Json;
using static MiniSupermarket.WinForms.UITheme;

namespace MiniSupermarket.WinForms;

public sealed class FormReceiptScanner : Form
{
    private readonly TextBox input = new()
    {
        Name = "txtReceiptBarcode", PlaceholderText = "Ví dụ HD00000000?? hoặc HD??????0014", CharacterCasing = CharacterCasing.Upper
    };
    private readonly Button scan = Style(new Button { Name = "btnScanReceipt" }, "Quét mã", "ScanReceipt", true);
    private readonly Button clear = Style(new Button(), "Quét tiếp", "Load");
    private readonly Button print = Style(new Button { Name = "btnReprint" }, "In lại hóa đơn", "Bill", true);
    private readonly Label feedback = Caption("", 10, true);
    private readonly Label number = Caption("", 12, true);
    private readonly Label customer = Caption("");
    private readonly Label date = Caption("");
    private readonly Label total = Caption("", 16, true, Primary);
    private readonly DataGridView lines = new() { Name = "dgvScannedItems" };
    private readonly DataGridView matches = new() { Name = "dgvReceiptMatches" };
    private readonly TableLayoutPanel layout;
    private int? selectedId;
    private static readonly HttpClient Client = new() { BaseAddress = new Uri("https://localhost:7267/api/") };

    public FormReceiptScanner()
    {
        Prepare(this, 850, 535);
        Grid(matches);
        matches.CellClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await ChooseAsync(e.RowIndex);
        };
        matches.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter || matches.CurrentRow == null) return;
            e.SuppressKeyPress = true;
            await ChooseAsync(matches.CurrentRow.Index);
        };
        matches.SelectionChanged += (_, _) =>
        {
            if (selectedId != null && (matches.SelectedRows.Count != 1 ||
                matches.SelectedRows[0].DataBoundItem is not OrderDto row || row.OrderId != selectedId))
                ClearDetails();
        };
        Grid(lines);
        var entry = Table([155, -100, 145, 135], [-100], Caption("Mã vạch hóa đơn", 11, true),
            Field(input), scan, clear);
        var summary = Table([-30, -42, -28], [-100], number, customer, date);
        layout = Table([-100], [40, 54, 42, 0, 48, -100, 58],
            Caption("Quét mã hoặc thay mỗi chữ số bị rách bằng dấu ? rồi nhấn Enter.", 11),
            entry, feedback, matches, summary, lines, Table([-100, 195], [-100], total, print));
        layout.BackColor = Color.White;
        layout.Padding = Gap(16);
        Finish(this, layout);
        ResetResult();
        Shown += (_, _) => input.Focus();
        input.TextChanged += (_, _) => ResetResult();
        input.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await LookupAsync(false);
        };
        scan.Click += async (_, _) => await LookupAsync(false);
        print.Click += async (_, _) => await LookupAsync(true);
        clear.Click += (_, _) =>
        {
            input.Clear();
            ResetResult();
            input.Focus();
        };
    }

    private void ClearDetails()
    {
        selectedId = null;
        lines.DataSource = null;
        number.Text = customer.Text = date.Text = total.Text = "";
        print.Enabled = false;
    }

    private void ResetResult()
    {
        ClearDetails();
        matches.DataSource = null;
        matches.Visible = false;
        layout.RowStyles[3].Height = 0;
        feedback.ForeColor = Muted;
        feedback.Text = "Ví dụ: HD00000000?? nếu mất 2 số cuối. Nếu mất toàn bộ mã, hãy tìm trong Quản lý hóa đơn.";
    }

    private async Task ChooseAsync(int index)
    {
        if (input.ReadOnly || matches.Rows[index].DataBoundItem is not OrderDto row) return;
        matches.Rows[index].Selected = true;
        await LookupAsync(false, row.OrderId);
    }

    private async Task FindMatchesAsync(string pattern)
    {
        // GET Orders chỉ trả các phiếu thuộc tài khoản Cashier đang đăng nhập.
        using var request = new HttpRequestMessage(HttpMethod.Get, "Orders");
        request.Headers.Authorization = new("Bearer", SessionManager.JwtToken);
        using var response = await Client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>();
        if (IsDisposed) return;
        ShowMatches(pattern, orders ?? []);
    }

    private void ShowMatches(string pattern, List<OrderDto> orders)
    {
        var found = orders.Where(o => ReceiptPrinter.Matches(pattern, o.OrderId)).ToList();
        if (found.Count == 0)
        {
            feedback.ForeColor = Danger;
            feedback.Text = "Không có phiếu nào khớp. Hãy kiểm tra vị trí dấu ? hoặc tìm theo ngày bán.";
            return;
        }

        layout.RowStyles[3].Height = Px(145);
        matches.Visible = true;
        matches.DataSource = found;
        foreach (DataGridViewColumn col in matches.Columns)
        {
            col.Visible = col.Name is "OrderId" or "CustomerName" or "OrderDate" or "TotalAmount" or "Status";
        }
        var code = matches.Columns["OrderId"]!;
        code.HeaderText = "Mã hóa đơn";
        code.DefaultCellStyle.Format = "'HD'0000000000";
        code.MinimumWidth = Px(140);
        var sold = matches.Columns["OrderDate"]!;
        sold.HeaderText = "Ngày bán";
        sold.MinimumWidth = Px(150);
        sold.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        var amount = matches.Columns["TotalAmount"]!;
        amount.HeaderText = "Tổng tiền";
        amount.DefaultCellStyle.Format = "#,##0.##' ₫'";
        amount.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
        matches.Columns["Status"]!.HeaderText = "Trạng thái";
        matches.Columns["Status"]!.MinimumWidth = Px(138);
        matches.ClearSelection();
        feedback.ForeColor = Primary;
        feedback.Text = $"Tìm thấy {found.Count} hóa đơn khớp {pattern}. Chọn một dòng để xem chi tiết trước khi in.";
    }

    private async Task LookupAsync(bool reprint, int? chosenId = null)
    {
        if (input.ReadOnly || SessionManager.CurrentRole != "Cashier") return;
        string code = input.Text.Trim();
        int? target = reprint ? selectedId : chosenId;
        if (reprint && target == null) return;
        if (target == null) ResetResult();
        else ClearDetails();

        bool partial = ReceiptPrinter.IsPartial(code);
        if (!partial && !ReceiptPrinter.TryParse(code, out _))
        {
            feedback.ForeColor = Danger;
            feedback.Text = "Nhập HD và 10 vị trí, dùng ? cho từng số bị mất. Cần ít nhất một chữ số còn đọc được.";
            input.Focus();
            input.SelectAll();
            return;
        }
        input.ReadOnly = true;
        clear.Enabled = scan.Enabled = matches.Enabled = false;
        feedback.Text = "Đang tra cứu hóa đơn…";
        try
        {
            if (partial && target == null)
            {
                await FindMatchesAsync(code);
                return;
            }
            ReceiptPrinter.TryParse(code, out int fullId);
            int id = target ?? fullId;
            if (partial && !ReceiptPrinter.Matches(code, id)) return;
            // Đọc lại khi in để kiểm tra quyền sở hữu và trạng thái thanh toán mới nhất.
            using var request = new HttpRequestMessage(HttpMethod.Get, $"Orders/{id}");
            request.Headers.Authorization = new("Bearer", SessionManager.JwtToken);
            using var response = await Client.SendAsync(request);
            if (IsDisposed) return;
            if (!response.IsSuccessStatusCode)
            {
                feedback.ForeColor = Danger;
                feedback.Text = (int)response.StatusCode switch
                {
                    404 => "Không tìm thấy hóa đơn này trong các phiếu bạn đã lập.",
                    401 or 403 => "Không có quyền truy cập hoặc phiên đã hết hạn. Hãy đăng nhập lại.",
                    _ => "Không thể tra cứu hóa đơn. Vui lòng thử lại."
                };
                return;
            }

            var receipt = await response.Content.ReadFromJsonAsync<ReceiptData>();
            if (IsDisposed) return;
            if (receipt?.Order?.OrderId != id || receipt.Details == null)
                throw new InvalidDataException("Dữ liệu hóa đơn không khớp.");
            var order = receipt.Order;
            number.Text = $"Hóa đơn #{id}";
            customer.Text = order.CustomerName;
            date.Text = order.OrderDate.ToString("dd/MM/yyyy HH:mm");
            total.Text = "Tổng tiền   " + order.TotalAmount.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
            lines.DataSource = receipt.Details;
            foreach (string column in new[] { "OrderDetailId", "OrderId", "ProductId" })
                lines.Columns[column]!.Visible = false;
            lines.ClearSelection();
            bool printable = order.Status == "Đã thanh toán" && receipt.Details.Count > 0;
            feedback.Text = $"{order.Status}   •   Thu ngân: {order.EmployeeName}";
            feedback.ForeColor = printable ? Primary : Danger;
            if (printable && reprint) ReceiptPrinter.Reprint(this, receipt);
            selectedId = id;
            print.Enabled = printable;
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            ResetResult();
            feedback.ForeColor = Danger;
            feedback.Text = "Không thể đọc hóa đơn. " + ex.Message;
        }
        finally
        {
            if (!IsDisposed)
            {
                input.ReadOnly = false;
                clear.Enabled = scan.Enabled = matches.Enabled = true;
                input.Focus();
                input.SelectAll();
            }
        }
    }
}
