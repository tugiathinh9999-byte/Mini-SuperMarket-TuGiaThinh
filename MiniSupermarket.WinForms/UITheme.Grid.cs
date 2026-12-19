using System.Globalization;

namespace MiniSupermarket.WinForms;

internal static partial class UITheme
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    internal static void Grid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.Margin = Gap(4);
        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = Color.White;
        grid.GridColor = Border;
        grid.AllowUserToAddRows = grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = Px(40);
        grid.RowTemplate.Height = Px(38);
        grid.Font = Face();
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            Font = Face(10, true), ForeColor = Ink, BackColor = Mint,
            SelectionForeColor = Ink, SelectionBackColor = Mint,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            WrapMode = DataGridViewTriState.True
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White, ForeColor = Ink, Font = Face(),
            SelectionBackColor = Hex("D5EFDF"), SelectionForeColor = Ink,
            Padding = new Padding(Px(5), 0, Px(5), 0), FormatProvider = Vietnamese
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Hex("F7F9F8") };
        grid.RowsDefaultCellStyle = new DataGridViewCellStyle();
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        grid.RowTemplate.MinimumHeight = Px(38);
        grid.DataBindingComplete += (_, _) => Columns(grid);
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string key = grid.Columns[e.ColumnIndex].Name;
            if (key == "StockStatus" && grid.Rows[e.RowIndex].DataBoundItem is ProductDto product)
                e.Value = product.StockQuantity switch { <= 0 => "Hết hàng", <= 10 => "Sắp hết hàng", _ => "Còn hàng" };
            if (key == "StockQuantity" && e.Value is int quantity && quantity <= 10)
                e.CellStyle!.ForeColor = quantity <= 0 ? Danger : Warning;
            if (key is not ("StockStatus" or "MembershipRank" or "StatusText" or "Role")) return;
            var (ink, fill) = e.Value?.ToString() switch
            {
                "Admin" or "Bạc" => (Info, Hex("E6F0FF")),
                "Sắp hết hàng" or "Warehouse" or "Vàng" => (Hex("995400"), Hex("FFF1D8")),
                "Hết hàng" or "Đã khóa" => (Danger, Hex("FDEAEA")),
                "Đồng" => (Hex("904D28"), Hex("F8E9DF")),
                _ => (Primary, Mint)
            };
            e.CellStyle!.ForeColor = e.CellStyle.SelectionForeColor = ink;
            e.CellStyle.BackColor = e.CellStyle.SelectionBackColor = fill;
            e.CellStyle.Font = Face(9.5f, true);
        };
    }

    internal static void Columns(DataGridView grid)
    {
        foreach (DataGridViewColumn col in grid.Columns)
        {
            var (title, weight, min) = col.Name switch
            {
                "ProductId" => ("Mã SP", 58, 60),
                "CategoryId" => ("Mã nhóm", 80, 84),
                "CustomerId" => ("Mã KH", 62, 65),
                "UserId" => ("Mã TK", 60, 66),
                "Barcode" => ("Mã vạch", 110, 98),
                "ProductName" => ("Tên sản phẩm", 183, 108),
                "CategoryName" => ("Nhóm hàng", 130, 100),
                "Description" => ("Mô tả", 230, 120),
                "Price" => ("Giá bán", 100, 90),
                "StockQuantity" => ("Tồn kho", 70, 72),
                "StockStatus" => ("Trạng thái", 110, 112),
                "Quantity" => ("Số lượng", 88, 87),
                "RemoveLine" => ("Xóa", 46, 45),
                "UnitPrice" => ("Đơn giá", 90, 85),
                "SubTotal" => ("Thành tiền", 100, 95),
                "CustomerName" or "FullName" => ("Họ tên", 170, 116),
                "PhoneNumber" => ("Số điện thoại", 120, 112),
                "Address" => ("Địa chỉ", 120, 95),
                "RewardPoints" => ("Điểm tích lũy", 104, 94),
                "MembershipRank" => ("Hạng thành viên", 130, 112),
                "Username" => ("Tên đăng nhập", 125, 108),
                "Role" => ("Vai trò", 105, 100),
                "StatusText" => ("Trạng thái", 115, 138),
                "Actions" => ("Thao tác", 96, 96),
                _ => (col.HeaderText, 90, 50)
            };
            col.HeaderText = title;
            col.MinimumWidth = Px(min);
            col.FillWeight = weight;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (col.Name is "ProductName" or "CategoryName" or "CustomerName" or "FullName" or "Description" or "Address")
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            else if (col.Name is "Price" or "UnitPrice" or "SubTotal")
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Format = "#,##0.##' ₫'";
                col.DefaultCellStyle.FormatProvider = Vietnamese;
            }
            else col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            if (col.Name == "RewardPoints") col.DefaultCellStyle.Format = "N0";
        }
        if (grid.Columns.Contains("RemoveLine"))
            grid.Columns["RemoveLine"]!.DisplayIndex = grid.Columns.Count - 1;
        if (grid.Columns.Contains("StockStatus"))
            grid.Columns["StockStatus"]!.DisplayIndex = grid.Columns.Count - 1;
        if (grid.Columns.Contains("Actions"))
            grid.Columns["Actions"]!.DisplayIndex = grid.Columns.Count - 1;
    }

    // Các nút trên dòng gọi lại chính sự kiện của thanh công cụ giỏ hàng.
    internal static void CartActions(DataGridView grid, Button decrease, Button increase, Button remove)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "RemoveLine", ReadOnly = true });
        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string name = grid.Columns[e.ColumnIndex].Name;
            if (name is not ("Quantity" or "RemoveLine")) return;
            var box = e.CellBounds;
            e.PaintBackground(box, true);
            if (name == "RemoveLine")
                e.Graphics!.DrawImageUnscaled(Icon("Delete", Danger, 16),
                    box.Left + box.Width / 2 - Px(8), box.Top + box.Height / 2 - Px(8));
            else
            {
                e.PaintContent(box);
                var r = new Rectangle(box.Left, box.Top, Px(24), box.Height);
                var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
                TextRenderer.DrawText(e.Graphics!, "−", Face(12, true), r, Primary, flags);
                r.X = box.Right - r.Width;
                TextRenderer.DrawText(e.Graphics!, "+", Face(12, true), r, Primary, flags);
            }
            e.Handled = true;
        };
        grid.CellMouseClick += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Button != MouseButtons.Left) return;
            var column = grid.Columns[e.ColumnIndex];
            Button? action = column.Name switch
            {
                "RemoveLine" => remove,
                "Quantity" when e.X < Px(24) => decrease,
                "Quantity" when e.X > column.Width - Px(24) => increase,
                _ => null
            };
            if (action == null) return;
            grid.Rows[e.RowIndex].Selected = true;
            action.PerformClick();
        };
    }

    // Vẽ trên ô thay vì tạo hai Button riêng cho mỗi bản ghi.
    internal static void Actions(DataGridView grid, Button delete, Action edit)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Actions", ReadOnly = true });
        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Actions") return;
            e.PaintBackground(e.CellBounds, true);
            var box = e.CellBounds;
            int x = box.Left + box.Width / 2;
            int y = box.Top + box.Height / 2;
            void Draw(string name, Color color, int center)
            {
                using var pen = new Pen(Border);
                var r = new Rectangle(center - Px(16), y - Px(13), Px(32), Px(26));
                e.Graphics!.FillRectangle(Brushes.White, r);
                e.Graphics.DrawRectangle(pen, r);
                e.Graphics.DrawImageUnscaled(Icon(name, color, 16), center - Px(8), y - Px(8));
            }
            Draw("Edit", Primary, x - Px(20));
            Draw("Delete", delete.Enabled || grid.Name == "dgvUsers" ? Danger : Muted, x + Px(20));
            e.Handled = true;
        };
        grid.CellMouseClick += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Button != MouseButtons.Left ||
                grid.Columns[e.ColumnIndex].Name != "Actions") return;
            int offset = e.X - grid.Columns[e.ColumnIndex].Width / 2;
            if (Math.Abs(Math.Abs(offset) - Px(20)) > Px(16) ||
                Math.Abs(e.Y - grid.Rows[e.RowIndex].Height / 2) > Px(13)) return;
            if (offset < 0) edit();
            else if (delete.Enabled)
            {
                edit();
                delete.PerformClick();
            }
        };
        grid.CellToolTipTextNeeded += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Actions")
                e.ToolTipText = "Chỉnh sửa  /  Xóa";
        };
    }
}
