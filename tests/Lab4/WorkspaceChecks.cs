using System.Reflection;
using MiniSupermarket.WinForms;

internal static class WorkspaceChecks
{
    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            yield return c;
            foreach (var child in Descendants(c)) yield return child;
        }
    }

    // Đặt bố cục vào Panel ngoài màn hình để đo mà không kích hoạt Load hoặc gửi lệnh API.
    internal static void Run(Form shell, params Form[] forms)
    {
        using var host = new Panel { BindingContext = new BindingContext(), Size = new Size(1366, 696) };
        host.Controls.AddRange(shell.Controls.Cast<Control>().ToArray());
        host.CreateControl();
        var content = host.Controls.OfType<Panel>().Single(c => c.Dock == DockStyle.Fill);
        var menu = Descendants(host).OfType<Button>().Where(b => b.Visible).ToArray();
        if (menu.Length != 7) throw new Exception($"Menu count: {menu.Length}");
        foreach (var form in forms)
        {
            var key = form switch
            {
                FormCategoryManagement => "Category",
                FormUserManagement => "UserManage",
                FormProductManagement => "Product",
                FormCustomerManagement => "Customer",
                FormPOS => "POS",
                FormQuickReport => "Reports",
                _ => throw new ArgumentException(nameof(form))
            };
            var selected = menu.Single(b => b.Name == "btn" + key);
            shell.GetType().GetMethod("Highlight", BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(shell, [selected]);
            var layout = form.Controls.OfType<TableLayoutPanel>().Single();
            layout.MinimumSize = form.MinimumSize;
            content.Controls.Add(layout);
            var grids = Descendants(layout).OfType<DataGridView>().ToArray();
            foreach (var grid in grids)
            {
                grid.DataSource = grid.Name switch
                {
                    "dgvCategories" => new List<CategoryDto>(),
                    "dgvProducts" => new List<ProductDto>
                    {
                        new() { ProductId = 1, ProductName = "Kiểm thử tên sản phẩm dài trên nhiều dòng",
                            CategoryName = "Kiểm thử", StockQuantity = 8, Price = 15000 }
                    },
                    "dgvUsers" => new List<UserDto>(),
                    "dgvCustomers" => new List<CustomerDto>(),
                    _ => grid.DataSource
                };
                if (grid.Name == "dgvCart") continue;
                form.GetType().GetMethod(form is FormPOS ? "FormatProductsGrid" : "FormatDataGridView",
                    BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(form, null);
            }
            int previous = 0;
            foreach (var size in new Size[] { new(1366, 768), new(1600, 900), new(1920, 1080), new(2560, 1440) })
            {
                host.Size = new Size(size.Width, size.Height - 72);
                host.PerformLayout();
                layout.PerformLayout();
                if (layout.Width <= previous || layout.Width < content.ClientSize.Width - content.Padding.Horizontal)
                    throw new Exception($"Width: {form.Name} / {size} / {layout.Size}");
                previous = layout.Width;
                if (grids.Any(g => g.Height < 90)) throw new Exception($"Grid height: {form.Name}");
                if (size.Width == 1366)
                {
                    Console.WriteLine($"{form.GetType().Name}: {layout.Size} {string.Join(" ", grids.Select(g => g.Size))}");
                    foreach (var grid in grids)
                    {
                        var visible = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToArray();
                        if (visible.Length == 0 || visible.Sum(c => c.MinimumWidth) > grid.ClientSize.Width)
                            throw new Exception($"Columns: {form.Name} / {grid.Name}");
                    }
                    if (Environment.GetEnvironmentVariable("LAB4_PREVIEW") == "1")
                    {
                        using var preview = new Bitmap(host.Width, host.Height);
                        host.DrawToBitmap(preview, host.ClientRectangle);
                        preview.Save(Path.Combine(Path.GetTempPath(), form.GetType().Name + "_layout.png"));
                    }
                    var create = Descendants(layout).OfType<Button>().FirstOrDefault(b => b.Text.TrimStart().StartsWith("Thêm ") && form is not FormPOS);
                    if (create != null)
                    {
                        create.PerformClick();
                        var cancel = Descendants(layout).OfType<Button>().Single(b => b.Text == "Hủy");
                        if (!cancel.Visible || grids.Single().Height < 90) throw new Exception("Editor " + form.Name);
                        cancel.PerformClick();
                    }
                }
            }
            // Mô phỏng diện tích làm việc theo DPI. Không sửa cài đặt hiển thị Windows.
            content.AutoScrollMinSize = layout.MinimumSize + content.Padding.Size;
            foreach (double scale in new[] { 1.25, 1.5 })
            {
                foreach (var size in new Size[] { new(1366, 768), new(1600, 900), new(1920, 1080), new(2560, 1440) })
                {
                    host.Size = new Size((int)(size.Width / scale), (int)(size.Height / scale) - 72);
                    host.PerformLayout();
                    if (layout.Width < layout.MinimumSize.Width || layout.Height < layout.MinimumSize.Height ||
                        menu.Any(button => !button.Visible || button.Width <= 0 || button.Height <= 0))
                        throw new Exception($"Layout: {form.Name} / {size} / {scale}");
                }
            }
            content.AutoScrollMinSize = Size.Empty;
            content.Controls.Remove(layout);
            form.Controls.Add(layout);
        }
    }
}
