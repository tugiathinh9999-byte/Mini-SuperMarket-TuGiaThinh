namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private readonly Panel panelMainContent = new()
    {
        Dock = DockStyle.Fill, AutoScroll = true, Padding = UITheme.Gap(16),
        BackColor = UITheme.Background
    };
    private readonly PictureBox sectionIcon = new()
    {
        Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.CenterImage
    };
    private readonly Label lblTitle = UITheme.Caption("", 16, true);
    private readonly Label description = UITheme.Caption("", 10, false, UITheme.Muted);
    private readonly FlowLayoutPanel sidebar = new()
    {
        Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = UITheme.Gap(10),
        WrapContents = false, AutoScroll = true, BackColor = UITheme.Sidebar
    };
    private Form? activeForm;
    private Button? activeButton;
    private bool logout;

    internal static bool Allowed(string role, string page) => page switch
    {
        "POS" or "Customer" => role is "Admin" or "Cashier",
        "Category" or "Product" => role is "Admin" or "Warehouse",
        "Orders" or "ScanReceipt" => role == "Cashier",
        "Reports" or "UserManage" => role == "Admin",
        _ => false
    };

    public FormMainShell(string username)
    {
        Text = "Đà Lạt Farm • Quản lý siêu thị";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(850, 540);
        string role = SessionManager.CurrentRole;
        var left = new Panel { Dock = DockStyle.Left, Width = UITheme.Px(226), BackColor = UITheme.Sidebar };
        var logo = new PictureBox
        {
            Image = UITheme.Icon("Leaf", UITheme.Hex("A8E7B2"), 34),
            SizeMode = PictureBoxSizeMode.CenterImage, Dock = DockStyle.Fill
        };
        var brand = UITheme.Table([48, -100], [-100], logo,
            UITheme.Table([-100], [32, 25],
                UITheme.Caption("ĐÀ LẠT FARM", 13, true, Color.White),
                UITheme.Caption("Hệ thống quản lý siêu thị", 9, false, UITheme.Hex("B8D8C8"))));
        brand.Dock = DockStyle.Top;
        brand.Height = UITheme.Px(88);
        brand.Padding = UITheme.Gap(8);
        left.Controls.AddRange([sidebar, brand]);

        var avatar = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        var parts = username.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string initial = string.Concat(parts.TakeLast(2).Select(p => p[..1])).ToUpperInvariant();
        avatar.Paint += (_, e) =>
        {
            int size = UITheme.Px(42);
            var rect = new Rectangle((avatar.Width - size) / 2, (avatar.Height - size) / 2, size, size);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var fill = new SolidBrush(UITheme.Primary);
            e.Graphics.FillEllipse(fill, rect);
            TextRenderer.DrawText(e.Graphics, initial, UITheme.Face(14, true),
                rect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        lblTitle.Margin = description.Margin = Padding.Empty;
        var header = UITheme.Table([52, -100, 58, 198], [-100], sectionIcon,
            UITheme.Table([-100], [34, 24], lblTitle, description), avatar,
            UITheme.Table([-100], [32, 24], UITheme.Caption(username, 11, true),
                UITheme.Caption(role, 9.5f, false, UITheme.Muted)));
        header.Dock = DockStyle.Top;
        header.Height = UITheme.Px(78);
        header.BackColor = Color.White;
        header.Padding = new Padding(UITheme.Px(22), UITheme.Px(10), UITheme.Px(14), UITheme.Px(10));
        Controls.AddRange([panelMainContent, header, left]);

        var pos = AddPage("POS", "Bán hàng (POS)", () => new FormPOS());
        var categories = AddPage("Category", "Nhóm hàng", () => new FormCategoryManagement());
        var products = AddPage("Product", "Sản phẩm", () => new FormProductManagement());
        AddPage("Customer", "Khách hàng", () => new FormCustomerManagement());
        AddPage("Orders", "Quản lý hóa đơn", () => new FormOrderManagement());
        AddPage("ScanReceipt", "Quét mã vạch", () => new FormReceiptScanner());
        var reports = AddButton("Reports", "Báo cáo nhanh");
        reports.Click += btnReports_Click;
        AddPage("UserManage", "Tài khoản", () => new FormUserManagement());
        var exit = AddButton("Logout", "Đăng xuất");
        // Đăng xuất luôn nằm ngoài vùng cuộn của các mục điều hướng.
        exit.Dock = DockStyle.Bottom;
        exit.Height = UITheme.Px(60);
        exit.Padding = new Padding(UITheme.Px(24), 0, 0, 0);
        left.Controls.Add(exit);
        exit.Click += (_, _) =>
        {
            if (RetailDialog.Show(this, "Đăng xuất khỏi hệ thống?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            logout = true;
            Close();
        };
        Shown += (_, _) =>
        {
            Button? start = role switch
            {
                "Admin" => categories, "Cashier" => pos, "Warehouse" => products, _ => null
            };
            if (start != null) start.PerformClick();
            else
            {
                RetailDialog.Show("Vai trò chưa được hỗ trợ.");
                logout = true;
                Close();
            }
        };
    }

    private Button AddButton(string page, string title)
    {
        var button = new Button
        {
            Name = "btn" + page, Text = "   " + title, Tag = page, Width = UITheme.Px(206), Height = UITheme.Px(46),
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(UITheme.Px(14), 0, 0, 0),
            Image = UITheme.Icon(page, Color.White), ImageAlign = ContentAlignment.MiddleLeft,
            TextImageRelation = TextImageRelation.ImageBeforeText,
            Margin = new Padding(0, UITheme.Px(3), 0, UITheme.Px(3)),
            ForeColor = Color.White, BackColor = sidebar.BackColor, FlatStyle = FlatStyle.Flat,
            Font = UITheme.Face(10.5f, true), Cursor = Cursors.Hand,
            Visible = page == "Logout" || Allowed(SessionManager.CurrentRole, page)
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = UITheme.Hover;
        sidebar.Controls.Add(button);
        return button;
    }

    private Button AddPage(string page, string title, Func<Form> create)
    {
        var button = AddButton(page, title);
        button.Click += (_, _) => OpenChildForm(button, create);
        return button;
    }

    private void btnReports_Click(object? sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin")
        {
            RetailDialog.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!",
                "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm((Button)sender!, () => new FormQuickReport());
    }

    private bool CloseChild()
    {
        if (activeForm == null) return true;
        activeForm.Close();
        if (!activeForm.IsDisposed) return false;
        activeForm = null;
        return true;
    }

    private void OpenChildForm(Button button, Func<Form> create)
    {
        if (!Allowed(SessionManager.CurrentRole, (string)button.Tag!)) return;
        if (activeButton == button && activeForm is { IsDisposed: false }) return;
        if (!CloseChild()) return;

        var child = create();
        activeForm = child;
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;

        child.Dock = DockStyle.Fill;
        panelMainContent.AutoScrollPosition = Point.Empty;
        panelMainContent.AutoScrollMinSize = child.MinimumSize + panelMainContent.Padding.Size;
        panelMainContent.Controls.Add(child);
        Highlight(button);
        child.Show();
    }

    private void Highlight(Button button)
    {
        if (activeButton != null) activeButton.BackColor = sidebar.BackColor;
        activeButton = button;
        sectionIcon.Image = UITheme.Icon((string)button.Tag!, UITheme.Primary, 31);
        button.BackColor = UITheme.Active;
        (lblTitle.Text, description.Text) = button.Tag switch
        {
            "Category" => ("Quản lý nhóm hàng", "Thêm, sửa, xóa và quản lý nhóm hàng."),
            "Product" => ("Quản lý sản phẩm", "Quản lý thông tin, giá bán và tồn kho sản phẩm."),
            "Customer" => ("Quản lý khách hàng", "Quản lý thông tin khách hàng và điểm tích lũy."),
            "Orders" => ("Quản lý hóa đơn", "Xem hóa đơn bạn đã lập, tìm theo số phiếu, khách hàng hoặc ngày bán."),
            "ScanReceipt" => ("Quét mã vạch hóa đơn", "Quét mã trên phiếu để xem chi tiết và in lại hóa đơn."),
            "Reports" => ("Báo cáo nhanh", "Thống kê doanh thu, hóa đơn và sản phẩm bán chạy theo ngày."),
            "UserManage" => ("Quản lý tài khoản", "Quản lý tài khoản nhân viên và phân quyền hệ thống."),
            _ => ("Bán hàng tại quầy (POS)", "Quét mã vạch bằng Enter hoặc tìm sản phẩm theo tên.")
        };
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (!e.Cancel && !CloseChild()) e.Cancel = true;
        if (e.Cancel) logout = false;
        else if (logout) DialogResult = DialogResult.OK;
    }
}
