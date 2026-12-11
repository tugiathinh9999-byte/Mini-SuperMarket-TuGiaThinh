namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        // Lưu JWT Token sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu quyền hiện tại của người dùng
        public static string CurrentRole { get; set; } = string.Empty;
    }
}