using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// 1. Kết nối SQL Server - Đà Lạt Farm
// ============================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Không tìm thấy chuỗi kết nối SQL Server!");

builder.Services.AddDbContext<SupermarketDbContext>(
    options => options.UseSqlServer(connectionString));

// ============================================
// 2. Đăng ký dịch vụ băm mật khẩu
// ============================================

builder.Services.AddScoped<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

// ============================================
// 3. Cấu hình JWT Authentication
// ============================================

var jwtSecret = builder.Configuration["JwtSettings:Secret"]
    ?? throw new InvalidOperationException(
        "Chưa cấu hình khóa bí mật JWT!");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Từ chối cả JWT còn hạn nếu tài khoản bị khóa hoặc vừa đổi vai trò.
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var principal = context.Principal;
            var role = principal?.FindFirstValue(ClaimTypes.Role);
            if (!int.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ||
                role is not ("Admin" or "Cashier" or "Warehouse"))
            {
                context.Fail("Thông tin đăng nhập không hợp lệ.");
                return;
            }

            var db = context.HttpContext.RequestServices.GetRequiredService<SupermarketDbContext>();
            var account = await db.Users.AsNoTracking()
                .Where(u => u.UserId == id && u.IsActive)
                .Select(u => new { u.Role })
                .SingleOrDefaultAsync(context.HttpContext.RequestAborted);
            if (account?.Role != role)
                context.Fail("Tài khoản bị khóa hoặc quyền đã thay đổi.");
        }
    };

    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecret)),

            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,

            ClockSkew = TimeSpan.Zero
        };
});

// Đăng ký dịch vụ phân quyền
builder.Services.AddAuthorization();

// Đăng ký Controllers
builder.Services.AddScoped<OrderTransactions>();
builder.Services.AddControllers();

// Đăng ký Swagger
builder.Services.AddEndpointsApiExplorer();

// ============================================
// 4. Cấu hình Swagger và Bearer Token
// ============================================

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Đà Lạt Farm - MiniSupermarket API",

        Version = "v1",

        Description =
            "API quản lý siêu thị Mini Rau sạch Đà Lạt Farm"
    });

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description =
                "Nhập JWT Token nhận được sau khi đăng nhập."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});

// ============================================
// 5. Khởi tạo ứng dụng
// ============================================

var app = builder.Build();

// ============================================
// 6. Kiểm tra môi trường và database
// ============================================

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("     HE THONG SIEU THI DA LAT FARM");
Console.WriteLine("========================================");

Console.WriteLine(
    "Moi truong: " + app.Environment.EnvironmentName);

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<SupermarketDbContext>();

    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<User>>();

    try
    {
        // Lấy thông tin kết nối SQL Server
        var connection = context.Database.GetDbConnection();

        Console.WriteLine(
            "Server: " + connection.DataSource);

        Console.WriteLine(
            "Database: " + connection.Database);

        // Kiểm tra kết nối
        bool canConnect =
            await context.Database.CanConnectAsync();

        if (!canConnect)
        {
            throw new InvalidOperationException(
                "Không thể kết nối SQL Server!");
        }

        Console.WriteLine(
            "Ket noi SQL Server thanh cong!");

        // ============================================
        // 7. Kiểm tra dữ liệu tài khoản
        // ============================================

        int totalUsers = await context.Users.CountAsync();

        int usersWithoutPassword = await context.Users
            .CountAsync(u =>
                u.PasswordHash == null ||
                u.PasswordHash == "");

        Console.WriteLine(
            $"Tong tai khoan: {totalUsers}");

        Console.WriteLine(
            $"Chua co mat khau: {usersWithoutPassword}");

        // ============================================
        // 8. Khởi tạo mật khẩu cho tài khoản mẫu
        // Chỉ sử dụng cho bài thực hành cục bộ
        // ============================================

        bool isLabDatabase =
            string.Equals(
                connection.Database,
                "DaLatFarmDbV2",
                StringComparison.OrdinalIgnoreCase)
            &&
            string.Equals(
                connection.DataSource,
                @"localhost\SQLEXPRESS",
                StringComparison.OrdinalIgnoreCase);

        if (isLabDatabase)
        {
            // Lab 4 chỉ tạo tài khoản khi được cấu hình rõ ràng trên máy thực hành.
            var labPassword = Environment.GetEnvironmentVariable("LAB4_SEED_PASSWORD");
            if (!string.IsNullOrWhiteSpace(labPassword))
            {
                var accounts = new (string Username, string FullName, string Role)[]
                {
                    ("admin01", "Nguyễn Quản Trị", "Admin"),
                    ("admin02", "Trần Giám Đốc", "Admin"),
                    ("cashier01", "Lê Thu Ngân", "Cashier"),
                    ("cashier02", "Phạm Bán Hàng", "Cashier"),
                    ("cashier03", "Hoàng Thu Ngân", "Cashier"),
                    ("cashier04", "Vũ Thị Quầy", "Cashier"),
                    ("cashier05", "Đỗ Bán Lẻ", "Cashier"),
                    ("ware01", "Ngô Quản Kho", "Warehouse"),
                    ("ware02", "Bùi Kiểm Kê", "Warehouse"),
                    ("ware03", "Dương Thủ Kho", "Warehouse"),
                    ("ware04", "Lý Nhập Hàng", "Warehouse"),
                    ("admin_backup", "Đặng Hỗ Trợ", "Admin"),
                    ("cashier06", "Hồ Ca Chiều", "Cashier"),
                    ("ware05", "Trương Vận Chuyển", "Warehouse"),
                    ("supervisor", "Mai Giám Sát", "Admin"),
                };
                // Migration Lab 3 có một số tài khoản mẫu chưa từng được cấp mật khẩu.
                var existing = (await context.Users.AsTracking().ToListAsync())
                    .ToDictionary(u => u.Username, StringComparer.OrdinalIgnoreCase);
                foreach (var account in accounts)
                {
                    if (!existing.TryGetValue(account.Username, out var user))
                    {
                        user = new User
                        {
                            Username = account.Username,
                            FullName = account.FullName,
                            Role = account.Role
                        };
                        context.Users.Add(user);
                    }
                    else if (user.Role != account.Role)
                    {
                        Console.WriteLine($"Bỏ qua {account.Username} vì vai trò hiện có khác đề bài.");
                        continue;
                    }

                    if (string.IsNullOrEmpty(user.PasswordHash))
                        user.PasswordHash = passwordHasher.HashPassword(user, labPassword);
                }

                int initialized = await context.SaveChangesAsync();
                Console.WriteLine($"Lab 4: đã khởi tạo {initialized} tài khoản mẫu.");
            }
        }
        else
        {
            Console.WriteLine(
                "Khong dung database hoac server thuc hanh.");

            Console.WriteLine(
                "Bo qua khoi tao mat khau.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("LOI KHI KHOI TAO DATABASE");
        Console.WriteLine("========================================");

        Console.WriteLine(ex.Message);

        if (ex.InnerException != null)
        {
            Console.WriteLine(ex.InnerException.Message);
        }

        throw;
    }
}
else
{
    Console.WriteLine(
        "Khong phai moi truong Development.");

    Console.WriteLine(
        "Bo qua khoi tao mat khau mau.");
}

Console.WriteLine("========================================");
Console.WriteLine();

// ============================================
// 10. Cấu hình Swagger
// ============================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

// ============================================
// 11. Cấu hình Middleware
// ============================================

// Chuyển hướng HTTPS
app.UseHttpsRedirection();

// Xác thực JWT
app.UseAuthentication();

// Phân quyền người dùng
app.UseAuthorization();

// Ánh xạ Controllers
app.MapControllers();

// ============================================
// 12. Khởi chạy ứng dụng
// ============================================

app.Run();