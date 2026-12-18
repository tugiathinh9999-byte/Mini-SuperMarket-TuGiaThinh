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
            // Danh sách 15 tài khoản mẫu
            string[] sampleUsernames =
            {
                "admin",
                "cashier",
                "cashier03",
                "cashier04",
                "cashier05",
                "cashier06",
                "cashier07",
                "cashier08",
                "cashier09",
                "cashier10",
                "cashier11",
                "cashier12",
                "cashier13",
                "cashier14",
                "cashier15"
            };

            // Đọc tài khoản có theo dõi thay đổi
            var users = await context.Users
                .AsTracking()
                .Where(u =>
                    u.PasswordHash == null ||
                    u.PasswordHash == "")
                .ToListAsync();

            // Mật khẩu mặc định cho bài thực hành
            const string defaultPassword = "123456";

            int updatedCount = 0;

            foreach (var user in users)
            {
                // Chỉ cập nhật tài khoản mẫu
                if (!sampleUsernames.Contains(
                    user.Username,
                    StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Băm mật khẩu trước khi lưu
                user.PasswordHash =
                    passwordHasher.HashPassword(
                        user,
                        defaultPassword);

                updatedCount++;

                Console.WriteLine(
                    $"Dang khoi tao tai khoan: {user.Username}");
            }

            // Lưu thay đổi vào SQL Server
            if (updatedCount > 0)
            {
                int savedRows =
                    await context.SaveChangesAsync();

                Console.WriteLine(
                    $"So ban ghi da luu: {savedRows}");

                Console.WriteLine(
                    $"Da khoi tao mat khau cho " +
                    $"{updatedCount} tai khoan.");
            }
            else
            {
                Console.WriteLine(
                    "Khong co tai khoan mau can khoi tao.");
            }

            // ============================================
            // 9. Kiểm tra lại dữ liệu sau khi lưu
            // ============================================

            context.ChangeTracker.Clear();

            var savedUsers = await context.Users
                .AsNoTracking()
                .ToListAsync();

            int validPasswords = 0;

            foreach (var user in savedUsers)
            {
                if (!sampleUsernames.Contains(
                    user.Username,
                    StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(
                    user.PasswordHash))
                {
                    continue;
                }

                // Kiểm tra mật khẩu đã băm
                var result =
                    passwordHasher.VerifyHashedPassword(
                        user,
                        user.PasswordHash,
                        defaultPassword);

                if (result != PasswordVerificationResult.Failed)
                {
                    validPasswords++;
                }
            }

            int remainingUsers = await context.Users
                .AsNoTracking()
                .CountAsync(u =>
                    u.PasswordHash == null ||
                    u.PasswordHash == "");

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("       KET QUA SAU KHI CAP NHAT");
            Console.WriteLine("========================================");

            Console.WriteLine(
                $"Tong tai khoan: {savedUsers.Count}");

            Console.WriteLine(
                $"Mat khau mau hop le: {validPasswords}");

            Console.WriteLine(
                $"Chua co mat khau: {remainingUsers}");

            if (validPasswords == 15)
            {
                Console.WriteLine(
                    "KHOI TAO MAT KHAU THANH CONG!");
            }
            else
            {
                Console.WriteLine(
                    "Can kiem tra lai tai khoan mau!");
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