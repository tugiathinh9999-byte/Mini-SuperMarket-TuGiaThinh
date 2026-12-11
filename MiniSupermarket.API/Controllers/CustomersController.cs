using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // Danh sách hạng thành viên hợp lệ
        private static readonly string[] _validRanks =
        {
            "Chuẩn", "Bạc", "Vàng", "Bạch Kim"
        };

        // Dữ liệu mẫu lưu tạm trên RAM
        private static readonly List<Customer> _customers = new()
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn A",
                PhoneNumber = "0901122334",
                Address = "Quận 1, TP. HCM",
                RewardPoints = 150,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị B",
                PhoneNumber = "0918877665",
                Address = "Quận 3, TP. HCM",
                RewardPoints = 50,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Văn C",
                PhoneNumber = "0983344556",
                Address = "Quận Gò Vấp, TP. HCM",
                RewardPoints = 10,
                MembershipRank = "Chuẩn"
            },
            new Customer
            {
                CustomerId = 4,
                CustomerName = "Phạm Hồng Nhung",
                PhoneNumber = "0988456789",
                Address = "Quận Bình Thạnh, TP. HCM",
                RewardPoints = 520,
                MembershipRank = "Bạch Kim"
            },
            new Customer
            {
                CustomerId = 5,
                CustomerName = "Võ Thành Nam",
                PhoneNumber = "0909567890",
                Address = "Quận Phú Nhuận, TP. HCM",
                RewardPoints = 80,
                MembershipRank = "Bạc"
            }
        };

        // 1. Lấy toàn bộ danh sách khách hàng
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. Lấy khách hàng theo ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }

        // 3. Tìm kiếm theo tên hoặc số điện thoại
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

            keyword = keyword.Trim();

            var result = _customers.Where(c =>
                c.CustomerName.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase)
                || c.PhoneNumber.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // 4. Thêm khách hàng mới
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            // Kiểm tra tên và số điện thoại
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName)
                || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên và số điện thoại không được để trống!"
                });
            }

            // Kiểm tra điểm tích lũy
            if (newCustomer.RewardPoints < 0)
            {
                return BadRequest(new
                {
                    message = "Điểm tích lũy không được âm!"
                });
            }

            // Kiểm tra hạng thành viên
            if (string.IsNullOrWhiteSpace(newCustomer.MembershipRank)
                || !_validRanks.Contains(newCustomer.MembershipRank.Trim()))
            {
                return BadRequest(new
                {
                    message = "Hạng thành viên không hợp lệ!"
                });
            }

            // Loại bỏ khoảng trắng thừa
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();
            newCustomer.Address = newCustomer.Address?.Trim();
            newCustomer.MembershipRank = newCustomer.MembershipRank.Trim();

            // Kiểm tra trùng số điện thoại
            if (_customers.Any(c =>
                c.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại!"
                });
            }

            // Tự động tạo ID
            newCustomer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            _customers.Add(newCustomer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer);
        }

        // 5. Cập nhật khách hàng
        [HttpPut("{id}")]
        public IActionResult Update(
            int id, [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id);

            // Kiểm tra khách hàng tồn tại
            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            // Kiểm tra tên và số điện thoại
            if (string.IsNullOrWhiteSpace(updateCustomer.CustomerName)
                || string.IsNullOrWhiteSpace(updateCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên và số điện thoại không được để trống!"
                });
            }

            // Kiểm tra điểm tích lũy
            if (updateCustomer.RewardPoints < 0)
            {
                return BadRequest(new
                {
                    message = "Điểm tích lũy không được âm!"
                });
            }

            // Kiểm tra hạng thành viên
            if (string.IsNullOrWhiteSpace(updateCustomer.MembershipRank)
                || !_validRanks.Contains(updateCustomer.MembershipRank.Trim()))
            {
                return BadRequest(new
                {
                    message = "Hạng thành viên không hợp lệ!"
                });
            }

            // Loại bỏ khoảng trắng thừa
            updateCustomer.CustomerName = updateCustomer.CustomerName.Trim();
            updateCustomer.PhoneNumber = updateCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại với khách hàng khác
            if (_customers.Any(c =>
                c.PhoneNumber == updateCustomer.PhoneNumber
                && c.CustomerId != id))
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại!"
                });
            }

            // Cập nhật thông tin khách hàng
            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address?.Trim();
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank.Trim();

            return NoContent();
        }

        // 6. Xóa khách hàng
        // Chỉ Admin mới có quyền xóa
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            _customers.Remove(customer);

            return NoContent();
        }
    }
}