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
        private IQueryable<OrderResponseDto> GetOrderQuery()
        {
            return
                from order in _context.Orders.AsNoTracking()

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

        [Authorize(Roles = "Admin")]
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

        [Authorize(Roles = "Admin")]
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

        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            bool orderExists = await _context.Orders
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

        [Authorize(Roles = "Admin")]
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

        [Authorize(Roles = "Admin")]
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
        public async Task<IActionResult> Create(
            [FromBody] CreateOrderDto request)
        {
            // Lấy nhân viên đang đăng nhập
            int userId = GetCurrentUserId();

            if (userId <= 0)
            {
                return Unauthorized(new
                {
                    message = "Không xác định được nhân viên đăng nhập!"
                });
            }

            // Kiểm tra danh sách sản phẩm
            if (request.Items == null ||
                request.Items.Count == 0)
            {
                return BadRequest(new
                {
                    message = "Hóa đơn phải có ít nhất một sản phẩm!"
                });
            }

            // Kiểm tra số lượng sản phẩm
            if (request.Items.Any(item =>
                item == null ||
                item.ProductId <= 0 ||
                item.Quantity <= 0))
            {
                return BadRequest(new
                {
                    message = "Mã sản phẩm và số lượng phải lớn hơn 0!"
                });
            }

            // Gộp sản phẩm trùng nhau
            var items = request.Items
                .GroupBy(item => item.ProductId)
                .Select(group => new
                {
                    ProductId = group.Key,

                    Quantity = group.Sum(
                        item => (long)item.Quantity)
                })
                .OrderBy(item => item.ProductId)
                .ToList();

            // Kiểm tra giới hạn số lượng
            if (items.Any(item =>
                item.Quantity > int.MaxValue))
            {
                return BadRequest(new
                {
                    message = "Số lượng sản phẩm quá lớn!"
                });
            }

            // Bắt đầu giao dịch
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Kiểm tra nhân viên
                var employee = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u =>
                        u.UserId == userId);

                if (employee == null ||
                    !employee.IsActive ||
                    (employee.Role != "Admin" &&
                     employee.Role != "Cashier"))
                {
                    return StatusCode(403, new
                    {
                        message = "Tài khoản không hợp lệ hoặc đã bị khóa!"
                    });
                }

                // Khóa theo số điện thoại để hai quầy không tạo trùng khách vãng lai.
                int customerId = request.CustomerId;
                if (customerId == 0)
                {
                    var guest = await _context.Customers.FromSqlInterpolated(
                        $"SELECT * FROM [Customers] WITH (UPDLOCK, HOLDLOCK) WHERE PhoneNumber = {Customer.GuestPhone}")
                        .SingleOrDefaultAsync();
                    if (guest == null)
                    {
                        guest = new Customer
                        {
                            CustomerName = "Khách vãng lai",
                            PhoneNumber = Customer.GuestPhone
                        };
                        _context.Customers.Add(guest);
                        await _context.SaveChangesAsync();
                    }
                    customerId = guest.CustomerId;
                }
                else if (!await _context.Customers.AnyAsync(c => c.CustomerId == customerId))
                {
                    return BadRequest(new { message = "Khách hàng không tồn tại!" });
                }

                decimal totalAmount = 0;

                var details = new List<OrderDetail>();

                // Duyệt danh sách sản phẩm
                foreach (var item in items)
                {
                    int quantity = (int)item.Quantity;

                    var product = await _context.Products
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p =>
                            p.ProductId == item.ProductId);

                    // Kiểm tra sản phẩm tồn tại
                    if (product == null)
                    {
                        return BadRequest(new
                        {
                            message =
                                $"Sản phẩm mã {item.ProductId} không tồn tại!"
                        });
                    }

                    // Kiểm tra giá bán
                    if (product.Price <= 0)
                    {
                        return BadRequest(new
                        {
                            message =
                                $"Giá bán của {product.ProductName} không hợp lệ!"
                        });
                    }

                    // Kiểm tra tồn kho
                    if (product.StockQuantity < quantity)
                    {
                        return Conflict(new
                        {
                            message =
                                $"Sản phẩm {product.ProductName} không đủ hàng! " +
                                $"Tồn kho hiện tại: {product.StockQuantity}"
                        });
                    }

                    // Trừ tồn kho có điều kiện
                    // Tránh bán vượt tồn kho khi nhiều người cùng mua
                    int affectedRows = await _context.Products
                        .Where(p =>
                            p.ProductId == item.ProductId &&
                            p.StockQuantity >= quantity &&
                            p.Price == product.Price)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                p => p.StockQuantity,
                                p => p.StockQuantity - quantity));

                    if (affectedRows == 0)
                    {
                        return Conflict(new
                        {
                            message =
                                $"Giá hoặc tồn kho của {product.ProductName} " +
                                "đã thay đổi. Vui lòng tải lại dữ liệu!"
                        });
                    }

                    // Tính thành tiền
                    decimal subTotal =
                        product.Price * quantity;

                    // Tính tổng tiền hóa đơn
                    totalAmount += subTotal;

                    if (totalAmount >= 10000000000000000m)
                    {
                        return BadRequest(new
                        {
                            message = "Tổng tiền hóa đơn vượt giới hạn cho phép!"
                        });
                    }

                    // Tạo chi tiết hóa đơn
                    details.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,

                        Quantity = quantity,

                        UnitPrice = product.Price,

                        SubTotal = subTotal
                    });
                }

                // Giao dịch chưa commit sẽ tự hoàn tồn kho khi giá đã thay đổi.
                if (request.ExpectedTotal.HasValue && request.ExpectedTotal.Value != totalAmount)
                {
                    return Conflict(new { message = "Giá bán đã thay đổi. Hãy tải lại và cập nhật giỏ hàng." });
                }

                var order = new Order
                {
                    CustomerId = customerId,

                    UserId = userId,

                    OrderDate = DateTime.UtcNow.AddHours(7),

                    TotalAmount = totalAmount,

                    Status = PaidStatus
                };

                _context.Orders.Add(order);

                // Lưu hóa đơn để lấy OrderId tự động tăng
                await _context.SaveChangesAsync();

                // Gán OrderId cho các chi tiết hóa đơn
                foreach (var detail in details)
                {
                    detail.OrderId = order.OrderId;
                }

                // Lưu danh sách chi tiết hóa đơn
                _context.OrderDetails.AddRange(details);

                await _context.SaveChangesAsync();

                // Xác nhận giao dịch
                await transaction.CommitAsync();

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = order.OrderId },
                    new
                    {
                        success = true,

                        message = "Tạo hóa đơn thành công!",

                        orderId = order.OrderId,

                        customerId = order.CustomerId,

                        userId = order.UserId,

                        employeeName = employee.FullName,

                        orderDate = order.OrderDate,

                        totalAmount = order.TotalAmount,

                        status = order.Status,

                        details = details
                    });
            }
            catch (Exception ex)
            {
                // Hoàn tác giao dịch khi có lỗi
                await transaction.RollbackAsync();

                _logger.LogError(
                    ex,
                    "Lỗi khi tạo hóa đơn bán hàng.");

                return StatusCode(500, new
                {
                    message = "Có lỗi khi tạo hóa đơn. Vui lòng thử lại!"
                });
            }
        }

        // ============================================
        // 9. Hủy hóa đơn và hoàn lại tồn kho
        // PATCH /api/Orders/{id}/cancel
        // ============================================

        [HttpPatch("{id:int}/cancel")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            int currentUserId = GetCurrentUserId();

            if (currentUserId <= 0)
            {
                return Unauthorized();
            }

            // Kiểm tra quyền Admin hiện tại
            bool activeAdmin = await _context.Users
                .AnyAsync(u =>
                    u.UserId == currentUserId &&
                    u.Role == "Admin" &&
                    u.IsActive);

            if (!activeAdmin)
            {
                return Forbid();
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Kiểm tra hóa đơn tồn tại
                var order = await _context.Orders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o =>
                        o.OrderId == id);

                if (order == null)
                {
                    return NotFound(new
                    {
                        message = "Không tìm thấy hóa đơn!"
                    });
                }

                // Kiểm tra hóa đơn đã hủy
                if (order.Status == CancelledStatus)
                {
                    return Conflict(new
                    {
                        message = "Hóa đơn đã được hủy trước đó!"
                    });
                }

                // Chỉ cho phép hủy hóa đơn đã thanh toán
                if (order.Status != PaidStatus)
                {
                    return Conflict(new
                    {
                        message = "Trạng thái hóa đơn không cho phép hủy!"
                    });
                }

                // Cập nhật trạng thái có điều kiện
                // Ngăn hoàn tồn kho hai lần
                int affectedRows = await _context.Orders
                    .Where(o =>
                        o.OrderId == id &&
                        o.Status == PaidStatus)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(
                            o => o.Status,
                            CancelledStatus));

                if (affectedRows == 0)
                {
                    return Conflict(new
                    {
                        message = "Hóa đơn đã được xử lý trước đó!"
                    });
                }

                // Lấy chi tiết hóa đơn
                var details = await _context.OrderDetails
                    .AsNoTracking()
                    .Where(d => d.OrderId == id)
                    .OrderBy(d => d.ProductId)
                    .ToListAsync();

                if (details.Count == 0)
                {
                    return Conflict(new
                    {
                        message = "Hóa đơn không có chi tiết sản phẩm!"
                    });
                }

                // Hoàn lại số lượng tồn kho
                foreach (var detail in details)
                {
                    int quantity = detail.Quantity;

                    if (quantity <= 0)
                    {
                        return Conflict(new
                        {
                            message = "Số lượng trong hóa đơn không hợp lệ!"
                        });
                    }

                    int updatedProducts = await _context.Products
                        .Where(p =>
                            p.ProductId == detail.ProductId &&
                            p.StockQuantity <=
                                int.MaxValue - quantity)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                p => p.StockQuantity,
                                p => p.StockQuantity + quantity));

                    if (updatedProducts == 0)
                    {
                        return Conflict(new
                        {
                            message =
                                $"Không thể hoàn kho sản phẩm mã {detail.ProductId}!"
                        });
                    }
                }

                // Xác nhận giao dịch
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,

                    message =
                        "Hủy hóa đơn và hoàn lại tồn kho thành công!",

                    orderId = id,

                    status = CancelledStatus
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(
                    ex,
                    "Lỗi khi hủy hóa đơn {OrderId}.",
                    id);

                return StatusCode(500, new
                {
                    message = "Có lỗi khi hủy hóa đơn. Vui lòng thử lại!"
                });
            }
        }

        // ============================================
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