using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // API đăng nhập: POST /api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            // Kiểm tra tài khoản Admin
            if (request.Username == "admin"
                && request.Password == "123456")
            {
                var token = GenerateJwtToken(
                    request.Username, "Admin");

                return Ok(new
                {
                    success = true,
                    token = token,
                    role = "Admin"
                });
            }

            // Kiểm tra tài khoản Cashier
            else if (request.Username == "cashier"
                && request.Password == "123456")
            {
                var token = GenerateJwtToken(
                    request.Username, "Cashier");

                return Ok(new
                {
                    success = true,
                    token = token,
                    role = "Cashier"
                });
            }

            // Sai tài khoản hoặc mật khẩu
            return Unauthorized(new
            {
                success = false,
                message = "Sai tài khoản hoặc mật khẩu!"
            });
        }

        // Hàm tạo JWT Token
        private string GenerateJwtToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            // Lấy khóa bí mật từ cấu hình
            var key = Encoding.ASCII.GetBytes(
                _configuration["JwtSettings:Secret"] ??
                "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                // Thông tin người dùng
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),

                // Token có thời hạn 2 tiếng
                Expires = DateTime.UtcNow.AddHours(2),

                // Ký Token bằng thuật toán HS256
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }

    // DTO nhận thông tin đăng nhập từ Client
    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}