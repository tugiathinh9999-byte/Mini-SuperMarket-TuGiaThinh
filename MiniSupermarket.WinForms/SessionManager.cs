namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static void Clear()
        {
            JwtToken = CurrentRole = FullName = string.Empty;
        }

        public static string FullName { get; set; } = string.Empty;

        // Lưu JWT Token sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu quyền hiện tại của người dùng
        public static string CurrentRole { get; set; } = string.Empty;
    }
}