using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Kết nối cơ sở dữ liệu SQL Server
        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // Truy vấn thông tin sản phẩm và tên nhóm hàng
        private IQueryable<ProductResponseDto> GetProductQuery()
        {
            return _context.Products
                .AsNoTracking()
                .Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    Barcode = p.Barcode,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null
                        ? p.Category.CategoryName
                        : string.Empty
                });
        }

        // 1. Lấy toàn bộ danh sách sản phẩm
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await GetProductQuery()
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // 2. Lấy sản phẩm theo ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await GetProductQuery()
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy sản phẩm!"
                });
            }

            return Ok(product);
        }

        // 2.1. Lấy sản phẩm theo mã vạch
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập mã vạch!"
                });
            }

            barcode = barcode.Trim();

            var product = await GetProductQuery()
                .FirstOrDefaultAsync(p => p.Barcode == barcode);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy sản phẩm có mã vạch này!"
                });
            }

            return Ok(product);
        }

        // 3. Tìm kiếm theo tên hoặc mã vạch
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

            var products = await GetProductQuery()
                .Where(p =>
                    p.ProductName.Contains(keyword) ||
                    p.Barcode.Contains(keyword))
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // 4. Lọc sản phẩm theo nhóm hàng
        [HttpGet("category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == categoryId);

            if (!categoryExists)
            {
                return NotFound(new
                {
                    message = "Nhóm hàng không tồn tại!"
                });
            }

            var products = await GetProductQuery()
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // 5. Thêm sản phẩm - Admin và Warehouse
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create(
            [FromBody] Product newProduct)
        {
            // Kiểm tra mã vạch
            if (string.IsNullOrWhiteSpace(newProduct.Barcode))
            {
                return BadRequest(new
                {
                    message = "Mã vạch không được để trống!"
                });
            }

            // Kiểm tra tên sản phẩm
            if (string.IsNullOrWhiteSpace(newProduct.ProductName))
            {
                return BadRequest(new
                {
                    message = "Tên sản phẩm không được để trống!"
                });
            }

            // Kiểm tra giá bán
            if (newProduct.Price <= 0)
            {
                return BadRequest(new
                {
                    message = "Giá bán phải lớn hơn 0!"
                });
            }

            // Kiểm tra số lượng tồn kho
            if (newProduct.StockQuantity < 0)
            {
                return BadRequest(new
                {
                    message = "Số lượng tồn kho không được âm!"
                });
            }

            // Loại bỏ khoảng trắng thừa
            newProduct.Barcode = newProduct.Barcode.Trim();
            newProduct.ProductName = newProduct.ProductName.Trim();

            // Kiểm tra trùng mã vạch
            bool barcodeExists = await _context.Products
                .AnyAsync(p => p.Barcode == newProduct.Barcode);

            if (barcodeExists)
            {
                return Conflict(new
                {
                    message = "Mã vạch sản phẩm đã tồn tại!"
                });
            }

            // Kiểm tra nhóm hàng tồn tại
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == newProduct.CategoryId);

            if (!categoryExists)
            {
                return BadRequest(new
                {
                    message = "Nhóm hàng không tồn tại!"
                });
            }

            // Chỉ sử dụng CategoryId để liên kết nhóm hàng
            newProduct.ProductId = 0;
            newProduct.Category = null;

            _context.Products.Add(newProduct);

            await _context.SaveChangesAsync();

            var result = await GetProductQuery()
                .FirstAsync(p => p.ProductId == newProduct.ProductId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newProduct.ProductId },
                result);
        }

        // 6. Cập nhật sản phẩm - Admin và Warehouse
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(
            int id, [FromBody] Product updateProduct)
        {
            var product = await _context.Products.FindAsync(id);

            // Kiểm tra sản phẩm tồn tại
            if (product == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy sản phẩm cần sửa!"
                });
            }

            if (string.IsNullOrWhiteSpace(updateProduct.Barcode))
            {
                return BadRequest(new
                {
                    message = "Mã vạch không được để trống!"
                });
            }

            if (string.IsNullOrWhiteSpace(updateProduct.ProductName))
            {
                return BadRequest(new
                {
                    message = "Tên sản phẩm không được để trống!"
                });
            }

            // Kiểm tra giá bán
            if (updateProduct.Price <= 0)
            {
                return BadRequest(new
                {
                    message = "Giá bán phải lớn hơn 0!"
                });
            }

            // Kiểm tra tồn kho
            if (updateProduct.StockQuantity < 0)
            {
                return BadRequest(new
                {
                    message = "Số lượng tồn kho không được âm!"
                });
            }

            updateProduct.Barcode = updateProduct.Barcode.Trim();
            updateProduct.ProductName =
                updateProduct.ProductName.Trim();

            // Kiểm tra trùng mã vạch với sản phẩm khác
            bool barcodeExists = await _context.Products
                .AnyAsync(p =>
                    p.Barcode == updateProduct.Barcode &&
                    p.ProductId != id);

            if (barcodeExists)
            {
                return Conflict(new
                {
                    message = "Mã vạch sản phẩm đã tồn tại!"
                });
            }

            // Kiểm tra nhóm hàng tồn tại
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == updateProduct.CategoryId);

            if (!categoryExists)
            {
                return BadRequest(new
                {
                    message = "Nhóm hàng không tồn tại!"
                });
            }

            // Cập nhật thông tin sản phẩm
            product.Barcode = updateProduct.Barcode;
            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 7. Xóa sản phẩm - Admin và Warehouse
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy sản phẩm cần xóa!"
                });
            }

            // Kiểm tra sản phẩm đã xuất hiện trong hóa đơn
            bool hasOrderDetails = await _context.OrderDetails
                .AnyAsync(od => od.ProductId == id);

            if (hasOrderDetails)
            {
                return Conflict(new
                {
                    message = "Không thể xóa sản phẩm đã có trong hóa đơn!"
                });
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 8. Danh sách sản phẩm hết hàng
        [Authorize(Roles = "Admin,Warehouse")]
        [HttpGet("out-of-stock")]
        public async Task<IActionResult> GetOutOfStock()
        {
            var products = await GetProductQuery()
                .Where(p => p.StockQuantity == 0)
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // 9. Danh sách sản phẩm sắp hết hàng
        [Authorize(Roles = "Admin,Warehouse")]
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock(
            [FromQuery] int threshold = 10)
        {
            if (threshold <= 0)
            {
                return BadRequest(new
                {
                    message = "Ngưỡng tồn kho phải lớn hơn 0!"
                });
            }

            var products = await GetProductQuery()
                .Where(p => p.StockQuantity > 0 &&
                            p.StockQuantity <= threshold)
                .OrderBy(p => p.StockQuantity)
                .ThenBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }
    }

    // DTO trả thông tin sản phẩm cho WinForms
    public class ProductResponseDto
    {
        public int ProductId { get; set; }

        public string Barcode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;
    }
}