using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

internal static partial class UITheme
{
    internal static Color Hex(string value) => ColorTranslator.FromHtml("#" + value);
    internal static readonly Color Sidebar = Hex("153D32"), Primary = Hex("26734D"),
        Hover = Hex("1E6040"), Active = Hex("347B59"), Background = Hex("F3F6F4"),
        Border = Hex("E0E7E2"), Ink = Hex("253B30"), Muted = Hex("748078"),
        Success = Hex("16A34A"), Danger = Hex("DC2626"), Warning = Hex("D97706"),
        Info = Hex("2563EB"), Mint = Hex("E4F1E9");

    private static readonly Dictionary<(float, bool), Font> Fonts = new();
    internal static Font Face(float size = 10, bool bold = false)
    {
        if (!Fonts.TryGetValue((size, bold), out var font))
            Fonts[(size, bold)] = font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
        return font;
    }

    private static readonly float Scale = SystemDpi();
    private static float SystemDpi()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        return g.DpiX / 96f;
    }
    internal static int Px(int value) => (int)Math.Round(value * Scale);
    internal static Padding Gap(int n) => new(Px(n));

    // Kích thước dương là pixel ở 96 DPI, kích thước âm là tỷ lệ phần trăm.
    internal static TableLayoutPanel Table(int[] widths, int[] heights, params Control[] children)
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = widths.Length, RowCount = heights.Length,
            Margin = Padding.Empty, BackColor = Color.Transparent
        };
        foreach (int w in widths)
            table.ColumnStyles.Add(w < 0 ? new ColumnStyle(SizeType.Percent, -w) : new ColumnStyle(SizeType.Absolute, Px(w)));
        foreach (int h in heights)
            table.RowStyles.Add(h < 0 ? new RowStyle(SizeType.Percent, -h) : new RowStyle(SizeType.Absolute, Px(h)));
        for (int i = 0; i < children.Length; i++)
            table.Controls.Add(children[i], i % widths.Length, i / widths.Length);
        return table;
    }

    internal static Label Caption(string text, float size = 10, bool bold = false, Color? color = null) => new()
    {
        Text = text, Font = Face(size, bold), ForeColor = color ?? Ink,
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = true, Margin = Gap(3), UseMnemonic = false
    };

    internal static Control Field(Control input)
    {
        input.Font = Face(10.5f);
        input.ForeColor = Ink;
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        input.Dock = DockStyle.None;
        input.Margin = Gap(5);
        input.MinimumSize = Size.Empty;
        if (input is TextBox box)
        {
            box.BorderStyle = BorderStyle.None;
            box.BackColor = box.ReadOnly ? Background : Color.White;
            box.Margin = new Padding(Px(9), 0, Px(9), 0);
            if (box.Multiline) box.Height = Px(25);
            var frame = Table([-100], [-100], box);
            frame.BackColor = box.BackColor;
            frame.Margin = Gap(4);
            frame.Paint += (_, e) =>
            {
                using var pen = new Pen(box.Focused ? Primary : Hex("CAD8CF"));
                e.Graphics.DrawRectangle(pen, 0, 0, frame.Width - 1, frame.Height - 1);
            };
            box.GotFocus += (_, _) => frame.Invalidate();
            box.LostFocus += (_, _) => frame.Invalidate();
            frame.Click += (_, _) => box.Focus();
            return frame;
        }
        if (input is ComboBox combo)
        {
            combo.FlatStyle = FlatStyle.Standard;
            combo.DropDownWidth = Px(310);
        }
        return input;
    }

    internal static Button Style(Button button, string text, string icon = "", bool main = false, bool danger = false)
    {
        button.Text = text;
        button.Font = Face(10, true);
        button.AutoSize = false;
        button.Dock = DockStyle.Fill;
        button.MinimumSize = Size.Empty;
        button.Margin = Gap(4);
        button.Padding = Padding.Empty;
        button.UseVisualStyleBackColor = false;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = main ? 0 : 1;
        button.FlatAppearance.BorderColor = danger ? Hex("F3D4D4") : Border;
        button.FlatAppearance.MouseOverBackColor = main ? Hover : danger ? Hex("FEECEC") : Mint;
        button.ForeColor = main ? Color.White : danger ? Danger : Ink;
        button.BackColor = main ? Primary : Color.White;
        button.TextAlign = ContentAlignment.MiddleCenter;
        button.ImageAlign = ContentAlignment.MiddleCenter;
        button.TextImageRelation = TextImageRelation.ImageBeforeText;
        button.Cursor = Cursors.Hand;
        if (icon.Length > 0)
        {
            button.Image = Icon(icon, button.ForeColor, 18);
            if (text.Length > 0) button.Text = " " + text;
        }
        return button;
    }

    // Dùng chung bộ nét vẽ 24 đơn vị, không phụ thuộc font biểu tượng trên máy.
    private static readonly Dictionary<(string, Color, int), Bitmap> Icons = new();
    internal static Bitmap Icon(string key, Color color, int size = 21)
    {
        if (Icons.TryGetValue((key, color, size), out var old)) return old;
        var image = new Bitmap(Px(size), Px(size));
        using var g = Graphics.FromImage(image);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(image.Width / 24f, image.Height / 24f);
        using var pen = new Pen(color, 1.8f)
        {
            StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
        };
        void Line(params int[] p) => g.DrawLines(pen, Enumerable.Range(0, p.Length / 2)
            .Select(i => new Point(p[2 * i], p[2 * i + 1])).ToArray());
        void Circle(int x, int y, int d) => g.DrawEllipse(pen, x, y, d, d);
        switch (key)
        {
            case "Leaf":
                g.DrawBezier(pen, 4, 19, -1, 4, 14, 7, 21, 2);
                g.DrawBezier(pen, 21, 2, 22, 16, 15, 22, 4, 19);
                Line(2, 22, 15, 10);
                break;
            case "POS":
                Line(2, 4, 5, 4, 8, 16, 19, 16, 22, 8, 6, 8);
                Circle(8, 19, 2); Circle(17, 19, 2);
                break;
            case "Category":
                Line(2, 8, 12, 3, 22, 8, 12, 13, 2, 8);
                Line(2, 12, 12, 17, 22, 12); Line(2, 16, 12, 21, 22, 16);
                break;
            case "Product":
                Line(3, 7, 12, 2, 21, 7, 21, 17, 12, 22, 3, 17, 3, 7, 12, 12, 21, 7);
                Line(12, 12, 12, 21); Line(7, 5, 16, 10);
                break;
            case "Customer":
            case "UserManage":
                Circle(5, 4, 7); g.DrawArc(pen, 2, 14, 13, 12, 180, 180);
                if (key == "Customer")
                {
                    g.DrawArc(pen, 13, 4, 6, 7, -80, 160);
                    g.DrawArc(pen, 11, 14, 11, 12, -75, 75);
                }
                else
                {
                    Circle(15, 10, 6); Line(18, 8, 18, 10); Line(18, 16, 18, 18);
                    Line(13, 13, 15, 13); Line(21, 13, 23, 13);
                }
                break;
            case "Reports":
                Line(3, 3, 3, 21, 22, 21); Line(8, 16, 8, 11);
                Line(13, 16, 13, 5); Line(18, 16, 18, 8);
                break;
            case "Logout":
                Line(10, 4, 3, 4, 3, 20, 10, 20); Line(9, 12, 22, 12); Line(17, 7, 22, 12, 17, 17);
                break;
            case "Edit":
                Line(3, 21, 5, 15, 17, 3, 21, 7, 9, 19, 3, 21); Line(14, 6, 18, 10);
                break;
            case "Delete":
                Line(3, 6, 21, 6); Line(6, 6, 7, 21, 17, 21, 18, 6);
                Line(9, 6, 9, 3, 15, 3, 15, 6); Line(10, 10, 10, 17); Line(14, 10, 14, 17);
                break;
            case "Search": Circle(3, 3, 13); Line(15, 15, 21, 21); break;
            case "Load": g.DrawArc(pen, 4, 4, 16, 16, -40, 295); Line(10, 1, 14, 4, 10, 8); break;
            case "Add": Line(12, 4, 12, 20); Line(4, 12, 20, 12); break;
            case "Check": Line(3, 12, 9, 18, 21, 5); break;
            case "Money": g.DrawRectangle(pen, 2, 5, 20, 14); Circle(9, 9, 6); break;
            case "ScanReceipt":
                Line(2, 8, 2, 4, 6, 4); Line(18, 4, 22, 4, 22, 8);
                Line(2, 16, 2, 20, 6, 20); Line(18, 20, 22, 20, 22, 16);
                foreach (int x in new[] { 6, 9, 10, 13, 17, 18 }) Line(x, 8, x, 16);
                break;
            case "Orders":
            case "Bill": Line(5, 2, 19, 2, 19, 21, 15, 19, 12, 21, 9, 19, 5, 21, 5, 2);
                Line(9, 8, 15, 8); Line(9, 12, 15, 12); break;
            case "Lock": g.DrawRectangle(pen, 5, 10, 14, 11); g.DrawArc(pen, 8, 3, 8, 14, 180, 180); break;
            case "Warning": Line(2, 20, 12, 3, 22, 20, 2, 20); Line(12, 10, 12, 14); Line(12, 17, 12, 17); break;
        }
        return Icons[(key, color, size)] = image;
    }

    internal static void Prepare(Form form, int width, int height)
    {
        form.SuspendLayout();
        form.AutoScaleMode = AutoScaleMode.None;
        form.BackColor = Background;
        form.Font = Face();
        form.ClientSize = new Size(Px(width), Px(height));
        form.MinimumSize = form.ClientSize;
        // Giữ control Designer không dùng trên bố cục mới để Form vẫn giải phóng chúng.
        var hidden = new Panel { Visible = false };
        hidden.Controls.AddRange(form.Controls.Cast<Control>().ToArray());
        form.Controls.Add(hidden);
    }

    internal static void Finish(Form form, Control layout)
    {
        form.Controls.Add(layout);
        layout.BringToFront();
        form.ResumeLayout(true);
    }
}
