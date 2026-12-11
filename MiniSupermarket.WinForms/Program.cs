namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Khởi chạy màn hình đăng nhập
            Application.Run(new FormLogin());
        }
    }
}