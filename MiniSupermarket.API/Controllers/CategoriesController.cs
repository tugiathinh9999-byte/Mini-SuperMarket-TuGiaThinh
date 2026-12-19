using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Kết nối cơ sở dữ liệu SQL Server
        public CategoriesController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Lấy toàn bộ danh sách nhóm hàng
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            return Ok(list);
        }

        // 2. Lấy nhóm hàng theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng trong CSDL!"
                });
            }

            return Ok(category);
        }

        // 3. Tìm kiếm nhóm hàng
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập từ khóa tìm kiếm!"
                });
            }

            keyword = keyword.Trim();

            var result = await _context.Categories
                .AsNoTracking()
                .Where(c => c.CategoryName.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 4. Thêm mới nhóm hàng
        [Authorize(Roles = "Admin,Warehouse")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category newCat)
        {
            if (string.IsNullOrWhiteSpace(newCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên nhóm hàng không được để trống!"
                });
            }

            // Loại bỏ khoảng trắng thừa
            newCat.CategoryName = newCat.CategoryName.Trim();
            newCat.Description = newCat.Description?.Trim();

            // Kiểm tra trùng tên nhóm hàng
            bool nameExists = await _context.Categories
                .AnyAsync(c => c.CategoryName == newCat.CategoryName);

            if (nameExists)
            {
                return Conflict(new
                {
                    message = "Tên nhóm hàng đã tồn tại!"
                });
            }

            // SQL Server tự động tăng mã nhóm hàng
            newCat.CategoryId = 0;

            _context.Categories.Add(newCat);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCat.CategoryId },
                newCat);
        }

        // 5. Cập nhật nhóm hàng
        [Authorize(Roles = "Admin,Warehouse")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] Category updateCat)
        {
            var cat = await _context.Categories.FindAsync(id);

            // Kiểm tra nhóm hàng tồn tại
            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần sửa!"
                });
            }

            // Kiểm tra tên nhóm hàng
            if (string.IsNullOrWhiteSpace(updateCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên nhóm hàng không được để trống!"
                });
            }

            updateCat.CategoryName = updateCat.CategoryName.Trim();

            // Kiểm tra trùng tên với nhóm hàng khác
            bool nameExists = await _context.Categories
                .AnyAsync(c =>
                    c.CategoryName == updateCat.CategoryName &&
                    c.CategoryId != id);

            if (nameExists)
            {
                return Conflict(new
                {
                    message = "Tên nhóm hàng đã tồn tại!"
                });
            }

            // Cập nhật thông tin
            cat.CategoryName = updateCat.CategoryName;
            cat.Description = updateCat.Description?.Trim();

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. Xóa nhóm hàng
        [Authorize(Roles = "Admin,Warehouse")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Categories.FindAsync(id);

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần xóa!"
                });
            }

            // Không xóa nhóm hàng đang chứa sản phẩm
            bool hasProducts = await _context.Products
                .AnyAsync(p => p.CategoryId == id);

            if (hasProducts)
            {
                return Conflict(new
                {
                    message = "Không thể xóa nhóm hàng đang chứa sản phẩm!"
                });
            }

            _context.Categories.Remove(cat);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 7. Kiểm tra quyền Admin - giữ lại Lab 2
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new
            {
                message = "Chào mừng Admin đến hệ thống Đà Lạt Farm!"
            });
        }

        // 8. Kiểm tra quyền nhân viên - giữ lại Lab 2
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new
            {
                message = "Màn hình POS Đà Lạt Farm sẵn sàng phục vụ bán hàng."
            });
        }
    }
}