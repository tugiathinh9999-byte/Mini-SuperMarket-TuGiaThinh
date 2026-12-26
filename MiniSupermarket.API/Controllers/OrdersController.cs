using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        private readonly ILogger<OrdersController> _logger;

        private const string PaidStatus = "Đã thanh toán";

        private const string CancelledStatus = "Đã hủy";

        // Khởi tạo Controller
        public OrdersController(
            SupermarketDbContext context,
            ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ============================================
        // Lấy ID nhân viên đang đăng nhập từ JWT
        // ============================================

        private int GetCurrentUserId()
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(userId, out int id)
                ? id : 0;
        }

        // ============================================
        // Truy vấn thông tin hóa đơn
        // ============================================

        [Authorize(Roles = "Admin")]
        [HttpGet("quick-report")]
        public async Task<IActionResult> QuickReport([FromQuery] DateTime date)
        {
            if (date == default || date.Date == DateTime.MaxValue.Date) return BadRequest();
            var start = date.Date;
            var end = start.AddDays(1);
            var orders = _context.Orders.Where(o =>
                o.Status == PaidStatus && o.OrderDate >= start && o.OrderDate < end);
            var totals = await orders.GroupBy(o => 1)
                .Select(g => new { Count = g.Count(), Revenue = g.Sum(o => o.TotalAmount) })
                .FirstOrDefaultAsync();
            var bestSeller = await (
                from order in orders
                join detail in _context.OrderDetails on order.OrderId equals detail.OrderId
                join product in _context.Products on detail.ProductId equals product.ProductId
                group detail by new { product.ProductId, product.ProductName } into sales
                orderby sales.Sum(d => d.Quantity) descending, sales.Key.ProductId
                select sales.Key.ProductName).FirstOrDefaultAsync();
            return Ok(new { totalOrders = totals?.Count ?? 0, totalRevenue = totals?.Revenue ?? 0, bestSeller });
        }
        // Giới hạn ngay trong truy vấn SQL, không nhận mã thu ngân từ máy khách.
        private IQueryable<Order> VisibleOrders()
        {
            var orders = _context.Orders.AsNoTracking();
            if (User.IsInRole("Admin")) return orders;
            int userId = GetCurrentUserId();
            return User.IsInRole("Cashier") && userId > 0
                ? orders.Where(o => o.UserId == userId)
                : orders.Where(_ => false);
        }

        private IQueryable<OrderResponseDto> GetOrderQuery()
        {
            return
                from order in VisibleOrders()

                join customer in _context.Customers
                    on order.CustomerId equals customer.CustomerId

                join user in _context.Users
                    on order.UserId equals user.UserId

                select new OrderResponseDto
                {
                    OrderId = order.OrderId,

                    CustomerId = order.CustomerId,

                    CustomerName = customer.CustomerName,

                    PhoneNumber = customer.PhoneNumber,

                    UserId = order.UserId,

                    EmployeeName = user.FullName,

                    OrderDate = order.OrderDate,

                    TotalAmount = order.TotalAmount,

                    Status = order.Status
                };
        }

        // ============================================
        // Truy vấn chi tiết hóa đơn
        // ============================================

        private IQueryable<OrderDetailResponseDto>
            GetOrderDetailQuery(int orderId)
        {
            return
                from detail in _context.OrderDetails.AsNoTracking()

                join product in _context.Products
                    on detail.ProductId equals product.ProductId

                where detail.OrderId == orderId

                select new OrderDetailResponseDto
                {
                    OrderDetailId = detail.OrderDetailId,

                    OrderId = detail.OrderId,

                    ProductId = detail.ProductId,

                    ProductName = product.ProductName,

                    Barcode = product.Barcode,

                    Quantity = detail.Quantity,

                    UnitPrice = detail.UnitPrice,

                    SubTotal = detail.SubTotal
                };
        }

        // ============================================
        // 1. Lấy danh sách hóa đơn
        // GET /api/Orders
        // ============================================

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await GetOrderQuery()
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();

            return Ok(orders);
        }

        // ============================================
        // 2. Lấy hóa đơn theo ID
        // GET /api/Orders/{id}
        // ============================================

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await GetOrderQuery()
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy hóa đơn!"
                });
            }

            var details = await GetOrderDetailQuery(id)
                .OrderBy(d => d.OrderDetailId)
                .ToListAsync();

            return Ok(new
            {
                order = order,
                details = details
            });
        }

        // ============================================
        // 3. Lấy danh sách chi tiết hóa đơn
        // GET /api/Orders/{id}/details
        // ============================================

        [HttpGet("{id:int}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            bool orderExists = await VisibleOrders()
                .AnyAsync(o => o.OrderId == id);

            if (!orderExists)
            {
                return NotFound(new
                {
                    message = "Hóa đơn không tồn tại!"
                });
            }

            var details = await GetOrderDetailQuery(id)
                .OrderBy(d => d.OrderDetailId)
                .ToListAsync();

            return Ok(details);
        }

        // ============================================
        // 4. Tìm kiếm hóa đơn
        // GET /api/Orders/search
        // ============================================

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

            bool isNumber = int.TryParse(
                keyword, out int orderId);

            var orders = await GetOrderQuery()
                .Where(o =>
                    (isNumber && o.OrderId == orderId) ||
                    o.CustomerName.Contains(keyword) ||
                    o.EmployeeName.Contains(keyword) ||
                    o.PhoneNumber.Contains(keyword))
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();

            return Ok(orders);
        }

        // ============================================
        // 5. Lọc hóa đơn theo khách hàng
        // GET /api/Orders/customer/{customerId}
        // ============================================

        [Authorize(Roles = "Admin")]
        [HttpGet("customer/{customerId:int}")]
        public async Task<IActionResult> GetByCustomer(
            int customerId)
        {
            bool customerExists = await _context.Customers
                .AnyAsync(c => c.CustomerId == customerId);

            if (!customerExists)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            var orders = await GetOrderQuery()
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();

            return Ok(orders);
        }

        // ============================================
        // 6. Lọc hóa đơn theo nhân viên
        // GET /api/Orders/user/{userId}
        // ============================================

        [HttpGet("user/{userId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            bool userExists = await _context.Users
                .AnyAsync(u => u.UserId == userId);

            if (!userExists)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhân viên!"
                });
            }

            var orders = await GetOrderQuery()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderId)
                .ToListAsync();

            return Ok(orders);
        }

        // ============================================
        // 7. Lọc hóa đơn theo khoảng thời gian
        // GET /api/Orders/filter-date
        // ============================================

        [HttpGet("filter-date")]
        public async Task<IActionResult> FilterByDate(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            if (fromDate.Date > toDate.Date)
            {
                return BadRequest(new
                {
                    message = "Ngày bắt đầu không được lớn hơn ngày kết thúc!"
                });
            }

            if (toDate.Date == DateTime.MaxValue.Date)
            {
                return BadRequest(new
                {
                    message = "Ngày kết thúc không hợp lệ!"
                });
            }

            DateTime startDate = fromDate.Date;

            DateTime endDate = toDate.Date.AddDays(1);

            var orders = await GetOrderQuery()
                .Where(o =>
                    o.OrderDate >= startDate &&
                    o.OrderDate < endDate)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return Ok(orders);
        }

        // ============================================
        // 8. Tạo hóa đơn bán hàng
        // POST /api/Orders
        // ============================================

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto request,
            [FromServices] OrderTransactions transactions)
        {
            if (request.Items is null || request.Items.Any(i => i == null))
                return BadRequest("Giỏ hàng không hợp lệ.");
            var result = await transactions.Sell(User, new CheckoutRequestDto
            {
                CustomerId = request.CustomerId,
                ExpectedTotal = request.ExpectedTotal,
                Items = request.Items.Select(i => new CartItemCheckoutDto
                    { ProductId = i.ProductId, Quantity = i.Quantity }).ToList()
            }, legacy: true);
            if (result is OkObjectResult { Value: CheckoutResult sale })
                return CreatedAtAction(nameof(GetById), new { id = sale.OrderId }, sale);
            return result;
        }

        // 9. Hủy nhưng giữ lịch sử hóa đơn
        [HttpPatch("{id:int}/cancel")]
        [Authorize(Roles = "Admin")]
        public Task<IActionResult> CancelOrder(int id, [FromServices] OrderTransactions transactions) =>
            transactions.Cancel(User, id, remove: false);

        // 10. Thống kê doanh thu
        // GET /api/Orders/statistics
        // ============================================

        [HttpGet("statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStatistics()
        {
            // Tổng số hóa đơn
            int totalOrders = await _context.Orders
                .CountAsync();

            // Số hóa đơn đã thanh toán
            int paidOrders = await _context.Orders
                .CountAsync(o => o.Status == PaidStatus);

            // Số hóa đơn đã hủy
            int cancelledOrders = await _context.Orders
                .CountAsync(o => o.Status == CancelledStatus);

            // Tổng doanh thu
            decimal totalRevenue = await _context.Orders
                .Where(o => o.Status == PaidStatus)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            // Ngày hiện tại theo giờ Việt Nam
            DateTime today = DateTime.UtcNow.AddHours(7).Date;

            DateTime tomorrow = today.AddDays(1);

            // Doanh thu hôm nay
            decimal todayRevenue = await _context.Orders
                .Where(o =>
                    o.Status == PaidStatus &&
                    o.OrderDate >= today &&
                    o.OrderDate < tomorrow)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            // Số hóa đơn đã thanh toán hôm nay
            int todayOrders = await _context.Orders
                .CountAsync(o =>
                    o.Status == PaidStatus &&
                    o.OrderDate >= today &&
                    o.OrderDate < tomorrow);

            // Tổng số lượng sản phẩm đã bán
            long totalProductsSold = await
                (from detail in _context.OrderDetails
                 join order in _context.Orders
                     on detail.OrderId equals order.OrderId
                 where order.Status == PaidStatus
                 select (long?)detail.Quantity)
                .SumAsync() ?? 0L;

            return Ok(new
            {
                totalOrders = totalOrders,

                paidOrders = paidOrders,

                cancelledOrders = cancelledOrders,

                totalRevenue = totalRevenue,

                todayRevenue = todayRevenue,

                todayOrders = todayOrders,

                totalProductsSold = totalProductsSold
            });
        }
    }

    // ============================================
    // DTO trả thông tin hóa đơn
    // ============================================

    public class OrderResponseDto
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        public int UserId { get; set; }

        public string EmployeeName { get; set; }
            = string.Empty;

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }
            = string.Empty;
    }

    // ============================================
    // DTO trả thông tin chi tiết hóa đơn
    // ============================================

    public class OrderDetailResponseDto
    {
        public int OrderDetailId { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; }
            = string.Empty;

        public string Barcode { get; set; }
            = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal SubTotal { get; set; }
    }

    // ============================================
    // DTO tạo hóa đơn
    // ============================================

    public class CreateOrderDto
    {
        public decimal? ExpectedTotal { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Mã khách hàng không hợp lệ!")]
        public int CustomerId { get; set; }

        [Required]
        [MinLength(1,
            ErrorMessage = "Hóa đơn phải có ít nhất một sản phẩm!")]
        public List<CreateOrderItemDto> Items { get; set; }
            = new List<CreateOrderItemDto>();
    }

    // ============================================
    // DTO sản phẩm trong hóa đơn
    // ============================================

    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Mã sản phẩm không hợp lệ!")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Số lượng phải lớn hơn 0!")]
        public int Quantity { get; set; }
    }
}