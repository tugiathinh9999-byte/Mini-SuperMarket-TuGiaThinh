using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7267/api/")
        };

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(
            string username, string password)
        {
            var loginObj = new
            {
                Username = username,
                Password = password
            };

            using var response = await _client.PostAsJsonAsync(
                "auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content
                    .ReadAsStringAsync();

                using var doc = JsonDocument.Parse(jsonString);

                SessionManager.FullName = doc.RootElement.GetProperty("fullName").GetString() ?? username;
                SessionManager.JwtToken = doc.RootElement
                    .GetProperty("token").GetString()
                    ?? string.Empty;

                SessionManager.CurrentRole = doc.RootElement
                    .GetProperty("role").GetString()
                    ?? string.Empty;

                return true;
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                using var error = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                throw new UnauthorizedAccessException(error.RootElement.GetProperty("message").GetString());
            }
            if (response.StatusCode != System.Net.HttpStatusCode.Unauthorized)
                response.EnsureSuccessStatusCode();
            return false;
        }

        // Hàm gọi API có gắn Bearer Token
        public static async Task<string> GetDataWithTokenAsync(
            string endpoint)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", SessionManager.JwtToken);

            using var response = await _client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode ==
                     System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception(
                    "Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}