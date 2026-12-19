using System.Drawing.Printing;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormPOS
{
    private bool _lookingUp;

    // ProcessCmdKey nhận phím chức năng cả khi con trỏ ở ô nhập hoặc bảng.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.F9) return base.ProcessCmdKey(ref msg, keyData);
        if (!_isCheckingOut && !_lookingUp) btnCheckout_Click(this, EventArgs.Empty);
        return true;
    }

    private async void Barcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        string barcode = txtKeyword.Text.Trim();
        if (_lookingUp || _isCheckingOut || barcode.Length == 0) return;

        _lookingUp = true;
        txtKeyword.ReadOnly = true;
        try
        {
            using var response = await SendApiAsync(HttpMethod.Get,
                $"Products/barcode/{Uri.EscapeDataString(barcode)}");
            if (IsDisposed) return;
            if (!response.IsSuccessStatusCode)
            {
                await ShowApiErrorAsync(response);
                return;
            }
            var product = await response.Content.ReadFromJsonAsync<ProductDto>();
            if (!IsDisposed && product != null && AddToCart(product, 1)) txtKeyword.Clear();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) RetailDialog.Show("Không tra được mã vạch. " + ex.Message);
        }
        finally
        {
            _lookingUp = false;
            if (!IsDisposed)
            {
                txtKeyword.ReadOnly = false;
                txtKeyword.Focus();
                txtKeyword.SelectAll();
            }
        }
    }

    private async void CustomerPhone_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        if (_lookingUp || _isCheckingOut) return;
        var phone = txtCustomerPhone.Text.Trim();
        if (phone.Length == 0)
        {
            if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
            return;
        }
        if (phone.Length != 10 || phone[0] != '0' || !phone.All(char.IsAsciiDigit))
        {
            RetailDialog.Show("Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.");
            return;
        }

        _lookingUp = true;
        txtCustomerPhone.ReadOnly = true;
        cboCustomer.Enabled = false;
        try
        {
            if (!await LoadCustomersAsync() || IsDisposed) return;
            var match = cboCustomer.Items.Cast<POSCustomerDto>()
                .FirstOrDefault(c => c.PhoneNumber == phone);
            cboCustomer.SelectedItem = match;
            if (match == null)
            {
                RetailDialog.Show("Không tìm thấy khách hàng. Xóa số và nhấn Enter để chọn khách vãng lai.");
                txtCustomerPhone.SelectAll();
            }
            else txtKeyword.Focus();
        }
        finally
        {
            _lookingUp = false;
            if (!IsDisposed)
            {
                txtCustomerPhone.ReadOnly = false;
                cboCustomer.Enabled = true;
            }
        }
    }

    private void PreviewReceipt(POSOrderResultDto invoice, string customer, decimal cash)
    {
        try
        {
            using var document = new PrintDocument { DocumentName = $"Hóa đơn {invoice.OrderId}" };
            using var font = new Font("Segoe UI", 11);
            var lines = new List<string>
            {
                $"ĐÀ LẠT FARM   •   HÓA ĐƠN #{invoice.OrderId}",
                $"{invoice.OrderDate:dd/MM/yyyy HH:mm}   •   Thu ngân: {invoice.EmployeeName}",
                $"Khách hàng: {customer}", ""
            };
            foreach (var item in invoice.Details)
            {
                lines.Add(item.ProductName);
                lines.Add($"    {item.Quantity} × {item.UnitPrice:N2} = {item.SubTotal:N2} ₫");
            }
            lines.AddRange(["", $"Tổng tiền: {invoice.TotalAmount:N2} ₫",
                $"Khách đưa: {cash:N2} ₫", $"Tiền thừa: {cash - invoice.TotalAmount:N2} ₫"]);
            int next = 0;
            // Khi in từ cửa sổ xem trước, bắt đầu lại từ dòng đầu tiên.
            document.BeginPrint += (_, _) => next = 0;
            document.PrintPage += (_, page) =>
            {
                var bounds = page.MarginBounds;
                var graphics = page.Graphics!;
                float y = bounds.Top;
                while (next < lines.Count)
                {
                    string line = lines[next];
                    float height = graphics.MeasureString(line + " ", font, bounds.Width).Height + 5;
                    if (y > bounds.Top && y + height > bounds.Bottom) break;
                    graphics.DrawString(line, font, Brushes.Black,
                        new RectangleF(bounds.Left, y, bounds.Width, height));
                    y += height;
                    next++;
                }
                page.HasMorePages = next < lines.Count;
            };
            using var preview = new PrintPreviewDialog { Document = document, Width = 850, Height = 700 };
            preview.ShowDialog(this);
        }
        catch (Exception ex)
        {
            RetailDialog.Show($"Hóa đơn #{invoice.OrderId} đã lưu. Không thể xem hoặc in. {ex.Message}");
        }
    }
}
