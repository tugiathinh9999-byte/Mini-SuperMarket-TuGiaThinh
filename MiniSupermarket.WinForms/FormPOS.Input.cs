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
                $"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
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
}
