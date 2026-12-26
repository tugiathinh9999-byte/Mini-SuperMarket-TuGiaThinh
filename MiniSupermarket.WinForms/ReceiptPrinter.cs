using System.Drawing.Printing;
using System.Globalization;
using ZXing;
using ZXing.Common;

namespace MiniSupermarket.WinForms;

internal sealed record ReceiptData(OrderDto Order, List<OrderDetailDto> Details);

internal static class ReceiptPrinter
{
    internal static string Encode(int id) => "HD" + id.ToString("D10", CultureInfo.InvariantCulture);

    internal static BitMatrix Barcode(string code) =>
        new MultiFormatWriter().encode(code, BarcodeFormat.CODE_128, 0, 1,
            new Dictionary<EncodeHintType, object> { [EncodeHintType.MARGIN] = 24 });

    internal static bool TryParse(string text, out int id)
    {
        id = 0;
        return text.Length == 12 && text.StartsWith("HD", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(text.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out id)
            && id > 0;
    }


    // Mỗi dấu ? chỉ thay thế một chữ số, không suy đoán vị trí ký tự bị mất.
    internal static bool IsPartial(string code) =>
        code.Length == 12 && code.StartsWith("HD", StringComparison.OrdinalIgnoreCase) &&
        code.Contains('?') && code.Any(char.IsAsciiDigit) &&
        code.Skip(2).All(c => c == '?' || char.IsAsciiDigit(c));

    internal static bool Matches(string pattern, int id)
    {
        if (!IsPartial(pattern) || id <= 0) return false;
        string code = Encode(id);
        for (int i = 2; i < code.Length; i++)
            if (pattern[i] != '?' && pattern[i] != code[i]) return false;
        return true;
    }

    private static void PrintCode(Graphics graphics, Rectangle bounds, float y, string code, Font font)
    {
        var bars = Barcode(code);
        float unit = Math.Min(1.6f, (float)bounds.Width / bars.Width);
        // Vẽ cả dải đen liền nhau để tránh khe trắng khi làm tròn tại máy in.
        for (int x = 0; x < bars.Width;)
        {
            if (!bars[x, 0])
            {
                x++;
                continue;
            }
            int left = x;
            while (x < bars.Width && bars[x, 0]) x++;
            graphics.FillRectangle(Brushes.Black, bounds.Left + left * unit, y, (x - left) * unit, 46);
        }
        graphics.DrawString(code, font, Brushes.Black, bounds.Left, y + 48);
    }

    internal static void Reprint(Form owner, ReceiptData receipt)
    {
        ReceiptPrinter.Preview(owner, new POSOrderResultDto
        {
            OrderId = receipt.Order.OrderId,
            OrderDate = receipt.Order.OrderDate,
            EmployeeName = receipt.Order.EmployeeName,
            TotalAmount = receipt.Order.TotalAmount,
            Details = receipt.Details.Select(line => new CartItemDto
            {
                ProductId = line.ProductId, ProductName = line.ProductName,
                Quantity = line.Quantity, UnitPrice = line.UnitPrice
            }).ToList()
        }, receipt.Order.CustomerName, null);
    }

    internal static void Preview(Form owner, POSOrderResultDto invoice, string customer, decimal? cash)
    {
        try
        {
            using var document = new PrintDocument { DocumentName = $"Hóa đơn {invoice.OrderId}" };
            using var font = new Font("Segoe UI", 11);
            var lines = new List<string>
            {
                $"ĐÀ LẠT FARM   •   HÓA ĐƠN #{invoice.OrderId}",
                cash.HasValue ? "ĐÃ THANH TOÁN" : "BẢN IN LẠI • ĐÃ THANH TOÁN",
                $"{invoice.OrderDate:dd/MM/yyyy HH:mm}   •   Thu ngân: {invoice.EmployeeName}",
                $"Khách hàng: {customer}", ""
            };
            foreach (var item in invoice.Details)
            {
                lines.Add(item.ProductName);
                lines.Add($"    {item.Quantity} × {item.UnitPrice:N2} = {item.SubTotal:N2} ₫");
            }
            lines.AddRange(["", $"Tổng tiền: {invoice.TotalAmount:N2} ₫"]);
            // CSDL không lưu khoản khách đưa và tiền thừa.
            if (cash is decimal paid)
            {
                lines.Add($"Khách đưa: {paid:N2} ₫");
                lines.Add($"Tiền thừa: {paid - invoice.TotalAmount:N2} ₫");
            }
            string code = Encode(invoice.OrderId);
            lines.Add($"Mã tra cứu: {code}");
            int next = 0;
            document.BeginPrint += (_, _) => next = 0;
            document.PrintPage += (_, page) =>
            {
                var bounds = page.MarginBounds;
                var graphics = page.Graphics!;
                float y = bounds.Top;
                if (next == 0)
                {
                    PrintCode(graphics, bounds, y, code, font);
                    y += 78;
                }
                int start = next;
                while (next < lines.Count)
                {
                    string line = lines[next];
                    float height = graphics.MeasureString(line + " ", font, bounds.Width).Height + 5;
                    if (next > start && y + height > bounds.Bottom) break;
                    graphics.DrawString(line, font, Brushes.Black,
                        new RectangleF(bounds.Left, y, bounds.Width, height));
                    y += height;
                    next++;
                }
                // In mã lần thứ hai nếu còn chỗ, phòng trường hợp đầu phiếu bị rách.
                page.HasMorePages = next < lines.Count;
                if (!page.HasMorePages && y + 80 <= bounds.Bottom)
                    PrintCode(graphics, bounds, y + 6, code, font);
            };
            using var preview = new PrintPreviewDialog { Document = document, Width = 850, Height = 700 };
            preview.ShowDialog(owner);
        }
        catch (Exception ex)
        {
            RetailDialog.Show($"Hóa đơn #{invoice.OrderId} đã lưu. Không thể xem hoặc in. {ex.Message}");
        }
    }
}
