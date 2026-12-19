using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        private readonly IPasswordHasher<User> _passwordHasher;

        // Khởi tạo Controller
        public UsersController(
            SupermarketDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // ============================================
        // Lấy ID tài khoản đang đăng nhập
        // ============================================

        private int GetCurrentUserId()
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(userId, out int id)
                ? id : 0;
        }

        // ============================================
        // Truy vấn tài khoản không trả PasswordHash
        // ============================================

        private IQueryable<UserResponseDto> GetUserQuery()
        {
            return _context.Users
                .AsNoTracking()
                .Select(u => new UserResponseDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    FullName = u.FullName,
                    Role = u.Role,
                    IsActive = u.IsActive
                });
        }

        // ============================================
        // 1. Lấy danh sách tài khoản
        // GET /api/Users
        // ============================================

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var users = await GetUserQuery()
                .OrderBy(u => u.UserId)
                .ToListAsync();

            return Ok(users);
        }

        // ============================================
        // 2. Lấy tài khoản theo ID
        // GET /api/Users/{id}
        // ============================================

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await GetUserQuery()
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy tài khoản!"
                });
            }

            return Ok(user);
        }

        // ============================================
        // 3. Tìm kiếm tài khoản
        // GET /api/Users/search
        // ============================================

        [HttpGet("search")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Search(
            [FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập từ khóa tìm kiếm!"
                });
            }

            keyword = keyword.Trim();

            var users = await GetUserQuery()
                .Where(u =>
                    u.Username.Contains(keyword) ||
                    u.FullName.Contains(keyword))
                .OrderBy(u => u.UserId)
                .ToListAsync();

            return Ok(users);
        }

        // ============================================
        // 4. Thêm tài khoản nhân viên
        // POST /api/Users
        // ============================================

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateUserDto request)
        {
            // Loại bỏ khoảng trắng thừa
            string username = request.Username.Trim();
            string fullName = request.FullName.Trim();
            string role = request.Role.Trim();

            // Kiểm tra tên đăng nhập
            if (username.Length < 3)
            {
                return BadRequest(new
                {
                    message = "Tên đăng nhập phải có ít nhất 3 ký tự!"
                });
            }

            // Kiểm tra họ tên
            if (fullName.Length < 2)
            {
                return BadRequest(new
                {
                    message = "Họ tên phải có ít nhất 2 ký tự!"
                });
            }

            // Kiểm tra quyền
            if (role is not ("Admin" or "Cashier" or "Warehouse"))
            {
                return BadRequest(new
                {
                    message = "Quyền tài khoản không hợp lệ!"
                });
            }

            // Kiểm tra trùng tên đăng nhập
            bool usernameExists = await _context.Users
                .AnyAsync(u => u.Username == username);

            if (usernameExists)
            {
                return Conflict(new
                {
                    message = "Tên đăng nhập đã tồn tại!"
                });
            }

            // Tạo tài khoản mới
            var user = new User
            {
                Username = username,
                FullName = fullName,
                Role = role,
                IsActive = true
            };

            // Băm mật khẩu trước khi lưu
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password);

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            // Trả thông tin tài khoản vừa tạo
            var result = new UserResponseDto
            {
                UserId = user.UserId,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.UserId },
                result);
        }

        // ============================================
        // 5. Cập nhật thông tin tài khoản
        // PUT /api/Users/{id}
        // ============================================

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateUserDto request)
        {
            var user = await _context.Users.FindAsync(id);

            // Kiểm tra tài khoản tồn tại
            if (user == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy tài khoản cần sửa!"
                });
            }

            string username = request.Username.Trim();
            string fullName = request.FullName.Trim();
            string role = request.Role.Trim();

            // Kiểm tra tên đăng nhập
            if (username.Length < 3)
            {
                return BadRequest(new
                {
                    message = "Tên đăng nhập phải có ít nhất 3 ký tự!"
                });
            }

            // Kiểm tra họ tên
            if (fullName.Length < 2)
            {
                return BadRequest(new
                {
                    message = "Họ tên phải có ít nhất 2 ký tự!"
                });
            }

            // Kiểm tra quyền
            if (role is not ("Admin" or "Cashier" or "Warehouse"))
            {
                return BadRequest(new
                {
                    message = "Quyền tài khoản không hợp lệ!"
                });
            }

            int currentUserId = GetCurrentUserId();

            if (currentUserId == 0)
            {
                return Unauthorized();
            }

            // Không cho Admin tự hạ quyền
            if (currentUserId == id && role != "Admin")
            {
                return BadRequest(new
                {
                    message = "Bạn không thể tự hạ quyền của mình!"
                });
            }

            // Bảo vệ Admin đang hoạt động cuối cùng
            if (user.Role == "Admin" &&
                user.IsActive &&
                role != "Admin")
            {
                bool hasOtherAdmin = await _context.Users
                    .AnyAsync(u =>
                        u.UserId != id &&
                        u.Role == "Admin" &&
                        u.IsActive);

                if (!hasOtherAdmin)
                {
                    return Conflict(new
                    {
                        message = "Hệ thống phải có ít nhất một Admin hoạt động!"
                    });
                }
            }

            // Kiểm tra trùng tên đăng nhập
            bool usernameExists = await _context.Users
                .AnyAsync(u =>
                    u.Username == username &&
                    u.UserId != id);

            if (usernameExists)
            {
                return Conflict(new
                {
                    message = "Tên đăng nhập đã tồn tại!"
                });
            }

            // Cập nhật thông tin
            user.Username = username;
            user.FullName = fullName;
            user.Role = role;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ============================================
        // 6. Khóa tài khoản
        // PATCH /api/Users/{id}/lock
        // ============================================

        [HttpPatch("{id:int}/lock")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> LockUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy tài khoản!"
                });
            }

            int currentUserId = GetCurrentUserId();

            if (currentUserId == 0)
            {
                return Unauthorized();
            }

            // Không cho phép tự khóa tài khoản
            if (currentUserId == id)
            {
                return BadRequest(new
                {
                    message = "Bạn không thể tự khóa tài khoản của mình!"
                });
            }

            // Kiểm tra trạng thái tài khoản
            if (!user.IsActive)
            {
                return Conflict(new
                {
                    message = "Tài khoản đã bị khóa trước đó!"
                });
            }

            // Bảo vệ Admin cuối cùng
            if (user.Role == "Admin")
            {
                bool hasOtherAdmin = await _context.Users
                    .AnyAsync(u =>
                        u.UserId != id &&
                        u.Role == "Admin" &&
                        u.IsActive);

                if (!hasOtherAdmin)
                {
                    return Conflict(new
                    {
                        message = "Không thể khóa Admin cuối cùng!"
                    });
                }
            }

            // Thực hiện khóa
            user.IsActive = false;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Khóa tài khoản thành công!"
            });
        }

        // ============================================
        // 7. Mở khóa tài khoản
        // PATCH /api/Users/{id}/unlock
        // ============================================

        [HttpPatch("{id:int}/unlock")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UnlockUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy tài khoản!"
                });
            }

            if (user.IsActive)
            {
                return Conflict(new
                {
                    message = "Tài khoản đang hoạt động!"
                });
            }

            // Thực hiện mở khóa
            user.IsActive = true;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Mở khóa tài khoản thành công!"
            });
        }

        // ============================================
        // 8. Admin đặt lại mật khẩu nhân viên
        // PUT /api/Users/{id}/reset-password
        // ============================================

        [HttpPut("{id:int}/reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(
            int id,
            [FromBody] ResetPasswordDto request)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy tài khoản!"
                });
            }

            // Chỉ đặt lại mật khẩu nhân viên Cashier và Warehouse
            if (user.Role is not ("Cashier" or "Warehouse"))
            {
                return BadRequest(new
                {
                    message = "Chỉ được đặt lại mật khẩu nhân viên Cashier và Warehouse!"
                });
            }

            // Băm mật khẩu mới
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.NewPassword);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Đặt lại mật khẩu thành công!"
            });
        }

        // ============================================
        // 9. Đổi mật khẩu cá nhân
        // PUT /api/Users/change-password
        // ============================================

        [HttpPut("change-password")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordDto request)
        {
            int currentUserId = GetCurrentUserId();

            if (currentUserId == 0)
            {
                return Unauthorized(new
                {
                    message = "Token không hợp lệ!"
                });
            }

            // Lấy tài khoản đang đăng nhập
            var user = await _context.Users
                .FindAsync(currentUserId);

            if (user == null || !user.IsActive)
            {
                return Unauthorized(new
                {
                    message = "Tài khoản không tồn tại hoặc đã bị khóa!"
                });
            }

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return BadRequest(new
                {
                    message = "Tài khoản chưa được thiết lập mật khẩu!"
                });
            }

            // Kiểm tra mật khẩu cũ
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.OldPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                return BadRequest(new
                {
                    message = "Mật khẩu cũ không chính xác!"
                });
            }

            // Không cho trùng mật khẩu cũ
            if (request.OldPassword == request.NewPassword)
            {
                return BadRequest(new
                {
                    message = "Mật khẩu mới phải khác mật khẩu cũ!"
                });
            }

            // Kiểm tra xác nhận mật khẩu
            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new
                {
                    message = "Xác nhận mật khẩu không khớp!"
                });
            }

            // Băm và lưu mật khẩu mới
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.NewPassword);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Đổi mật khẩu thành công!"
            });
        }

        // ============================================
        // 10. Xóa tài khoản - Chỉ Admin
        // DELETE /api/Users/{id}
        // ============================================

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            int currentUserId = GetCurrentUserId();

            if (currentUserId <= 0)
            {
                return Unauthorized();
            }

            // Kiểm tra lại quyền Admin trong database
            bool activeAdmin = await _context.Users
                .AnyAsync(u =>
                    u.UserId == currentUserId &&
                    u.IsActive &&
                    u.Role == "Admin");

            if (!activeAdmin)
            {
                return Forbid();
            }

            // Không cho phép tự xóa tài khoản
            if (currentUserId == id)
            {
                return BadRequest(new
                {
                    message = "Bạn không thể tự xóa tài khoản của mình!"
                });
            }

            // Tìm tài khoản cần xóa
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy tài khoản cần xóa!"
                });
            }

            // Bảo vệ Admin cuối cùng
            if (user.Role == "Admin" && user.IsActive)
            {
                bool hasOtherAdmin = await _context.Users
                    .AnyAsync(u =>
                        u.UserId != id &&
                        u.IsActive &&
                        u.Role == "Admin");

                if (!hasOtherAdmin)
                {
                    return Conflict(new
                    {
                        message = "Không thể xóa Admin cuối cùng!"
                    });
                }
            }

            // Kiểm tra nhân viên đã lập hóa đơn chưa
            bool hasOrders = await _context.Orders
                .AnyAsync(o => o.UserId == id);

            if (hasOrders)
            {
                return Conflict(new
                {
                    message = "Nhân viên đã lập hóa đơn. Hãy khóa tài khoản thay vì xóa!"
                });
            }

            // Xóa tài khoản
            _context.Users.Remove(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new
                {
                    message = "Tài khoản đã thay đổi hoặc bị xóa. Vui lòng tải lại danh sách!"
                });
            }
            catch (DbUpdateException ex) when
                (ex.GetBaseException() is SqlException
                { Number: 547 })
            {
                return Conflict(new
                {
                    message = "Không thể xóa tài khoản đang liên kết với dữ liệu khác!"
                });
            }

            return NoContent();
        }
    }

    // ============================================
    // DTO trả thông tin tài khoản
    // ============================================

    public class UserResponseDto
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }

    // ============================================
    // DTO thêm tài khoản
    // ============================================

    public class CreateUserDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập!")]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ tên!")]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu!")]
        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "Mật khẩu phải từ 12 đến 128 ký tự!")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn quyền!")]
        [StringLength(20)]
        public string Role { get; set; } = "Cashier";
    }

    // ============================================
    // DTO cập nhật tài khoản
    // ============================================

    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập!")]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ tên!")]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn quyền!")]
        [StringLength(20)]
        public string Role { get; set; } = string.Empty;
    }

    // ============================================
    // DTO đặt lại mật khẩu
    // ============================================

    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới!")]
        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "Mật khẩu mới phải từ 12 đến 128 ký tự!")]
        public string NewPassword { get; set; } = string.Empty;
    }

    // ============================================
    // DTO đổi mật khẩu cá nhân
    // ============================================

    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu cũ!")]
        public string OldPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới!")]
        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "Mật khẩu mới phải từ 12 đến 128 ký tự!")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu!")]
        [Compare(nameof(NewPassword),
            ErrorMessage = "Xác nhận mật khẩu không khớp!")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}