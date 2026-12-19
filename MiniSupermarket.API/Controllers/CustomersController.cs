using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        private static readonly string[] ValidRanks =
        {
            "Chuẩn", "Bạc", "Vàng", "Bạch Kim"
        };

        // Kết nối cơ sở dữ liệu SQL Server
        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách khách hàng
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .Where(c => c.PhoneNumber != Customer.GuestPhone)
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return Ok(customers);
        }

        // 2. Lấy khách hàng theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null || customer.PhoneNumber == Customer.GuestPhone)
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

            var result = await _context.Customers
                .AsNoTracking()
                .Where(c => c.PhoneNumber != Customer.GuestPhone)
                .Where(c =>
                    c.CustomerName.Contains(keyword) ||
                    c.PhoneNumber.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 4. Thêm khách hàng mới
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] Customer newCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            newCustomer.CustomerName =
                newCustomer.CustomerName.Trim();

            newCustomer.PhoneNumber =
                newCustomer.PhoneNumber.Trim();

            if (newCustomer.PhoneNumber == Customer.GuestPhone)
                return BadRequest(new { message = "Số điện thoại dành riêng cho khách vãng lai!" });

            newCustomer.Address =
                newCustomer.Address?.Trim();

            newCustomer.MembershipRank =
                newCustomer.MembershipRank.Trim();

            if (newCustomer.CustomerName.Length < 2)
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng phải có ít nhất 2 ký tự!"
                });
            }

            // Kiểm tra hạng thành viên
            if (!ValidRanks.Contains(newCustomer.MembershipRank))
            {
                return BadRequest(new
                {
                    message = "Hạng thành viên không hợp lệ!"
                });
            }

            // Kiểm tra trùng số điện thoại
            bool phoneExists = await _context.Customers
                .AnyAsync(c =>
                    c.PhoneNumber == newCustomer.PhoneNumber);

            if (phoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại đã tồn tại!"
                });
            }

            // SQL Server tự động tăng mã khách hàng
            newCustomer.CustomerId = 0;

            _context.Customers.Add(newCustomer);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer);
        }

        // 5. Cập nhật khách hàng
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id, [FromBody] Customer updateCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer = await _context.Customers.FindAsync(id);

            if (customer == null || customer.PhoneNumber == Customer.GuestPhone)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            updateCustomer.CustomerName =
                updateCustomer.CustomerName.Trim();

            updateCustomer.PhoneNumber =
                updateCustomer.PhoneNumber.Trim();

            if (updateCustomer.PhoneNumber == Customer.GuestPhone)
                return BadRequest(new { message = "Số điện thoại dành riêng cho khách vãng lai!" });

            updateCustomer.MembershipRank =
                updateCustomer.MembershipRank.Trim();

            if (updateCustomer.CustomerName.Length < 2)
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng phải có ít nhất 2 ký tự!"
                });
            }

            // Kiểm tra hạng thành viên
            if (!ValidRanks.Contains(updateCustomer.MembershipRank))
            {
                return BadRequest(new
                {
                    message = "Hạng thành viên không hợp lệ!"
                });
            }

            // Kiểm tra trùng số điện thoại với khách hàng khác
            bool phoneExists = await _context.Customers
                .AnyAsync(c =>
                    c.PhoneNumber == updateCustomer.PhoneNumber &&
                    c.CustomerId != id);

            if (phoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại đã tồn tại!"
                });
            }

            customer.CustomerName =
                updateCustomer.CustomerName;

            customer.PhoneNumber =
                updateCustomer.PhoneNumber;

            customer.Address =
                updateCustomer.Address?.Trim();

            customer.RewardPoints =
                updateCustomer.RewardPoints;

            customer.MembershipRank =
                updateCustomer.MembershipRank;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. Xóa khách hàng - Chỉ Admin
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            // Kiểm tra khách hàng có tồn tại không
            if (customer == null || customer.PhoneNumber == Customer.GuestPhone)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            // Kiểm tra khách hàng đã có hóa đơn chưa
            bool hasOrders = await _context.Orders
                .AnyAsync(o => o.CustomerId == id);

            if (hasOrders)
            {
                return Conflict(new
                {
                    message = "Không thể xóa khách hàng đã có hóa đơn!"
                });
            }

            // Xóa khách hàng
            _context.Customers.Remove(customer);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
