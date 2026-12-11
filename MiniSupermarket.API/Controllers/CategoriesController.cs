using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên RAM
        private static readonly List<Category> _categories = new()
        {
            new Category
            {
                CategoryId = 1,
                CategoryName = "Bánh kẹo & Đồ ăn vặt",
                Description = "Snack, bánh quy, kẹo dẻo"
            },
            new Category
            {
                CategoryId = 2,
                CategoryName = "Nước giải khát & Trà",
                Description = "Nước ngọt, nước khoáng, trà"
            },
            new Category
            {
                CategoryId = 3,
                CategoryName = "Sữa & Sản phẩm từ sữa",
                Description = "Sữa tươi, sữa chua, phô mai"
            },
            new Category
            {
                CategoryId = 4,
                CategoryName = "Mì gói & Thực phẩm ăn liền",
                Description = "Mì ăn liền, phở khô, cháo gói"
            },
            new Category
            {
                CategoryId = 5,
                CategoryName = "Gia vị & Dầu ăn",
                Description = "Nước mắm, hạt nêm, dầu thực vật"
            }
        };

        // 1. Lấy toàn bộ danh sách nhóm hàng
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_categories);
        }

        // 2. Lấy nhóm hàng theo ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cat = _categories.FirstOrDefault(
                c => c.CategoryId == id);

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng!"
                });
            }

            return Ok(cat);
        }

        // 3. Tìm kiếm nhóm hàng
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập từ khóa!"
                });
            }

            // Loại bỏ khoảng trắng thừa
            keyword = keyword.Trim();

            var result = _categories
                .Where(c => c.CategoryName.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // 4. Thêm mới nhóm hàng
        [HttpPost]
        public IActionResult Create([FromBody] Category newCat)
        {
            // Kiểm tra tên nhóm hàng
            if (string.IsNullOrWhiteSpace(newCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên nhóm hàng không được trống!"
                });
            }

            // Loại bỏ khoảng trắng thừa
            newCat.CategoryName = newCat.CategoryName.Trim();
            newCat.Description = newCat.Description?.Trim();

            // Tự động tạo mã nhóm hàng
            newCat.CategoryId = _categories.Count > 0
                ? _categories.Max(c => c.CategoryId) + 1
                : 1;

            _categories.Add(newCat);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCat.CategoryId },
                newCat);
        }

        // 5. Cập nhật nhóm hàng
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Category updateCat)
        {
            var cat = _categories.FirstOrDefault(
                c => c.CategoryId == id);

            // Kiểm tra nhóm hàng có tồn tại không
            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần sửa!"
                });
            }

            // Kiểm tra tên nhóm hàng không được để trống
            if (string.IsNullOrWhiteSpace(updateCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên nhóm hàng không được trống!"
                });
            }

            // Cập nhật thông tin nhóm hàng
            cat.CategoryName = updateCat.CategoryName.Trim();
            cat.Description = updateCat.Description?.Trim();

            return NoContent();
        }

        // 6. Xóa nhóm hàng
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var cat = _categories.FirstOrDefault(
                c => c.CategoryId == id);

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần xóa!"
                });
            }

            _categories.Remove(cat);

            return NoContent();
        }

        // 7. Kiểm tra quyền Admin
        // Chỉ Admin mới được truy cập
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new
            {
                message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini."
            });
        }

        // 8. Kiểm tra quyền nhân viên
        // Cả Admin và Cashier đều được truy cập
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new
            {
                message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng."
            });
        }
    }
}