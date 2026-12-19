using static MiniSupermarket.WinForms.UITheme;

namespace MiniSupermarket.WinForms;

internal static class RetailDialog
{
    internal static DialogResult Show(string text, string title = "Đà Lạt Farm",
        MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information,
        MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        => Show(Form.ActiveForm, text, title, buttons, icon, defaultButton);

    internal static DialogResult Show(IWin32Window? owner, string text, string title,
        MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information,
        MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
    {
        bool question = buttons == MessageBoxButtons.YesNo;
        bool error = icon == MessageBoxIcon.Error;
        int width = Px(464);
        int height = TextRenderer.MeasureText(text, Face(10.5f), new Size(width - Px(60), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
        using var dialog = new Form
        {
            Text = "ĐÀ LẠT FARM", StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            ShowInTaskbar = false, ShowIcon = false, MaximizeBox = false, MinimizeBox = false,
            BackColor = Color.White, Padding = Gap(16), AutoScaleMode = AutoScaleMode.None,
            ClientSize = new Size(width, Math.Clamp(height + Px(158), Px(196), Px(480)))
        };
        var heading = Caption(title, 13, true, error ? Danger : icon == MessageBoxIcon.Warning ? Warning : Primary);
        var message = new TextBox
        {
            Text = text.ReplaceLineEndings(), BorderStyle = BorderStyle.None,
            Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, BackColor = Color.White,
            ForeColor = Ink, Font = Face(10.5f), TabStop = false, ScrollBars = ScrollBars.Vertical
        };
        var accept = Style(new Button(), question ? "Có" : "Đóng", main: true);
        accept.DialogResult = question ? DialogResult.Yes : DialogResult.OK;
        var decline = Style(new Button(), "Không");
        decline.DialogResult = DialogResult.No;
        decline.Visible = question;
        dialog.AcceptButton = defaultButton == MessageBoxDefaultButton.Button2 ? decline : accept;
        dialog.CancelButton = question ? decline : accept;
        dialog.Controls.Add(Table([-100], [44, -100, 48], heading, message,
            Table([-100, 106, 106], [-100], new Panel(), decline, accept)));
        dialog.ActiveControl = (Button)dialog.AcceptButton;
        return dialog.ShowDialog(owner);
    }
}
