using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        private readonly IConfiguration _configuration;

        private readonly IPasswordHasher<User> _passwordHasher;

        // Khởi tạo Controller
        public AuthController(
            SupermarketDbContext context,
            IConfiguration configuration,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
        }

        // ============================================
        // 1. API đăng nhập bằng SQL Server
        // POST /api/Auth/login
        // ============================================

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto request)
        {
            // Kiểm tra thông tin nhập
            if (string.IsNullOrWhiteSpace(request.Username)
                || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Vui lòng nhập tài khoản và mật khẩu!"
                });
            }

            // Loại bỏ khoảng trắng thừa của tên đăng nhập
            string username = request.Username.Trim();

            // Tìm tài khoản trong SQL Server
            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Username == username);

            // Kiểm tra tài khoản tồn tại
            if (user == null ||
                string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Sai tài khoản hoặc mật khẩu!"
                });
            }

            // Xác thực mật khẩu đã băm
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            // Kiểm tra mật khẩu không hợp lệ
            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Sai tài khoản hoặc mật khẩu!"
                });
            }

            // Kiểm tra tài khoản bị khóa
            if (!user.IsActive)
            {
                return StatusCode(403, new
                {
                    success = false,
                    message = "Tài khoản đã bị khóa! Vui lòng liên hệ quản trị viên."
                });
            }

            // Kiểm tra quyền tài khoản
            if (user.Role != "Admin" &&
                user.Role != "Cashier")
            {
                return StatusCode(403, new
                {
                    success = false,
                    message = "Quyền tài khoản không hợp lệ!"
                });
            }

            // Cập nhật chuỗi băm nếu cần
            if (result ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash =
                    _passwordHasher.HashPassword(
                        user,
                        request.Password);

                await _context.SaveChangesAsync();
            }

            // Thiết lập thời hạn JWT là 2 tiếng
            DateTime expiresAt = DateTime.UtcNow.AddHours(2);

            // Tạo JWT Token
            string token = GenerateJwtToken(user, expiresAt);

            // Trả kết quả đăng nhập thành công
            return Ok(new
            {
                success = true,
                message = "Đăng nhập thành công!",
                token = token,
                userId = user.UserId,
                username = user.Username,
                fullName = user.FullName,
                role = user.Role,
                isActive = user.IsActive,
                expiresAt = expiresAt
            });
        }

        // ============================================
        // 2. Hàm tạo JWT Token
        // ============================================

        private string GenerateJwtToken(
            User user,
            DateTime expiresAt)
        {
            var tokenHandler =
                new JwtSecurityTokenHandler();

            // Lấy khóa bí mật từ cấu hình
            var secret = _configuration["JwtSettings:Secret"]
                ?? throw new InvalidOperationException(
                    "Chưa cấu hình khóa bí mật JWT!");

            var key = Encoding.UTF8.GetBytes(secret);

            // Khai báo thông tin tài khoản trong Token
            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.Username),

                new Claim(
                    ClaimTypes.Role,
                    user.Role),

                new Claim(
                    "FullName",
                    user.FullName),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            // Cấu hình JWT
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),

                Expires = expiresAt,

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            // Sinh Token
            var token = tokenHandler.CreateToken(
                tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        // ============================================
        // 3. Lấy thông tin tài khoản đang đăng nhập
        // GET /api/Auth/profile
        // ============================================

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            // Lấy UserId từ JWT Token
            string? userIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Token không hợp lệ!"
                });
            }

            // Lấy thông tin tài khoản từ database
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.UserId == userId);

            if (user == null)
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Tài khoản không tồn tại!"
                });
            }

            // Kiểm tra trạng thái tài khoản
            if (!user.IsActive)
            {
                return StatusCode(403, new
                {
                    success = false,
                    message = "Tài khoản đã bị khóa!"
                });
            }

            // Trả thông tin người dùng
            // Không trả PasswordHash về Client
            return Ok(new
            {
                success = true,
                userId = user.UserId,
                username = user.Username,
                fullName = user.FullName,
                role = user.Role,
                isActive = user.IsActive
            });
        }
    }

    // ============================================
    // DTO nhận thông tin đăng nhập từ WinForms
    // ============================================

    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}