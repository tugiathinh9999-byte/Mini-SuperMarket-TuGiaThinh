namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();

            // Đăng ký sự kiện nút đăng nhập
            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;

            // Ẩn mật khẩu
            txtPass.UseSystemPasswordChar = true;

            // Cho phép nhấn Enter để đăng nhập
            this.AcceptButton = btnLogin;
        }

        // Xử lý khi bấm nút đăng nhập
        private async void btnLogin_Click(
            object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // Tạm khóa nút trong khi đăng nhập
                btnLogin.Enabled = false;

                // Gọi API đăng nhập
                bool success = await ApiClientService.LoginAsync(
                    username, password);

                if (success)
                {
                    Hide();
                    txtPass.Clear();
                    try
                    {
                        using var shell = new FormMainShell(SessionManager.FullName);
                        if (shell.ShowDialog() != DialogResult.OK)
                            Close();
                    }
                    finally
                    {
                        SessionManager.Clear();
                        if (!IsDisposed)
                        {
                            Show();
                            txtPass.Focus();
                        }
                    }
                }
                else
                {
                    MessageBox.Show(
                        "Sai tài khoản hoặc mật khẩu!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtPass.Clear();
                    txtPass.Focus();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                txtPass.Clear();
                MessageBox.Show(ex.Message, "Từ chối đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối đến Server: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}