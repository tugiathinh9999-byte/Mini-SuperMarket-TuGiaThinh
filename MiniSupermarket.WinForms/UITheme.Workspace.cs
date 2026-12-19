namespace MiniSupermarket.WinForms;

internal static partial class UITheme
{
    internal static Control Metric(string title, Label value, string icon, Color color, Color tint, bool large = false)
    {
        var symbol = new PictureBox
        {
            Image = Icon(icon, color, large ? 36 : 28),
            SizeMode = PictureBoxSizeMode.CenterImage, Dock = DockStyle.Fill
        };
        value.Dock = DockStyle.Fill;
        value.AutoSize = false;
        value.Font = Face(large ? 17 : 15, true);
        value.ForeColor = color;
        value.TextAlign = ContentAlignment.MiddleLeft;
        value.AutoEllipsis = true;
        value.Margin = Padding.Empty;
        var caption = Caption(title, large ? 11 : 10, true);
        caption.Margin = Padding.Empty;
        var card = Table([large ? 58 : 48, -100], [-100], symbol,
            Table([-100], [large ? 36 : 25, -100], caption, value));
        card.Margin = Gap(5);
        card.Padding = Gap(large ? 12 : 7);
        card.BackColor = tint;
        return card;
    }

    internal static Control Inputs(params (string Label, Control Input)[] fields)
    {
        int count = fields.Length > 3 ? 3 : fields.Length;
        var area = Table(Enumerable.Repeat(-1, count).ToArray(),
            fields.Length > 3 ? [66, 66] : [66]);
        foreach (var (label, input) in fields)
        {
            var caption = Caption(label, 9.5f, true);
            caption.Margin = new Padding(Px(5), 0, 0, 0);
            area.Controls.Add(Table([-100], [24, 42], caption, Field(input)));
        }
        return area;
    }

    internal static Control Tools(string item, string hint, TextBox keyword, Button find, Button create,
        Button reload, Control? filter = null, int filterWidth = 0)
    {
        keyword.PlaceholderText = hint;
        Style(find, "Tìm", "Search");
        Style(create, "Thêm " + item, "Add", true);
        Style(reload, "Tải lại", "Load");
        var search = Table([-100, 90], [-100], Field(keyword), find);
        keyword.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            find.PerformClick();
        };
        var row = filter == null
            ? Table([-55, -45, 185, 108], [-100], search, new Panel(), create, reload)
            : Table([-100, filterWidth, 185, 108], [-100], search, filter, create, reload);
        row.Padding = new Padding(Px(2), Px(6), Px(2), Px(6));
        return row;
    }

    internal static void Management(Form form, Control? metrics, Control tools, DataGridView grid,
        Button create, Button add, Button update, Button delete, Action clear, Control fields,
        int fieldHeight, Control? extra = null)
    {
        Grid(grid);
        var cancel = Style(new Button(), "Hủy");
        Style(add, "Lưu", "Check", true);
        Style(update, "Lưu", "Check", true);
        Style(delete, "Xóa", "Delete", danger: true);
        var save = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        save.Controls.AddRange([add, update]);
        var commands = Table([-100, 96, 96, 110], [-100], extra ?? new Panel(), delete, cancel, save);
        var editor = Table([-100], [fieldHeight, 46], fields, commands);
        editor.Visible = false;
        var body = Table([-100], [60, 0, -100], tools, editor, grid);
        body.BackColor = Color.White;
        body.Padding = Gap(10);
        var layout = metrics == null ? body : Table([-100], [88, -100], metrics, body);

        // Hai nút lưu tiếp tục dùng sự kiện CRUD đã đăng ký trên form gốc.
        void Open(bool editing)
        {
            add.Visible = !editing;
            update.Visible = editing;
            delete.Visible = editing && delete.Enabled;
            if (extra != null) extra.Visible = editing || form is FormUserManagement;
            body.RowStyles[1].Height = Px(fieldHeight + 50);
            editor.Visible = true;
        }

        void Hide()
        {
            editor.Visible = false;
            body.RowStyles[1].Height = 0;
        }
        create.Click += (_, _) =>
        {
            clear();
            grid.ClearSelection();
            Open(false);
        };
        cancel.Click += (_, _) =>
        {
            clear();
            grid.ClearSelection();
            Hide();
        };
        grid.DataSourceChanged += (_, _) => Hide();
        grid.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name != "Actions")
                Open(true);
        };
        Actions(grid, delete, () => Open(true));
        Finish(form, layout);
    }
}
