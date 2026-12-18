🥬 SIÊU THỊ MINI RAU SẠCH ĐÀ LẠT FARM

Đề tài: Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API – Siêu thị Mini Rau sạch Đà Lạt Farm.

Môn học: Lập trình Ứng dụng .NET Core (Mã môn: 229162).

Bài thực hành: Lab 3 – Tích hợp SQL Server và Entity Framework Core Code-First (Backend & WinForms Client).

📖 1. Giới thiệu đề tài

Ứng dụng hỗ trợ nhân viên Đà Lạt Farm tra cứu rau củ, quản lý khách hàng và lập hóa đơn tại quầy. Quản trị viên có thể quản lý tài khoản, hủy hóa đơn và theo dõi doanh thu.

Trọng tâm Lab 3 là chuyển dữ liệu nhóm hàng và khách hàng từ bộ nhớ tạm sang SQL Server bằng EF Core Code-First. Phần mở rộng gồm quản lý sản phẩm, tài khoản, bán hàng POS, hóa đơn và thống kê.

🏗️ 2. Mô hình Kiến trúc Hệ thống

Thành phần

Nhiệm vụ

MiniSupermarket.WinForms

Nhận thao tác người dùng, gửi yêu cầu HTTP và hiển thị kết quả

MiniSupermarket.API

Xác thực JWT, kiểm tra quyền, xử lý nghiệp vụ và truy vấn dữ liệu qua SupermarketDbContext

SQL Server Express

Lưu dữ liệu trong DaLatFarmDbV2

Khi đăng nhập thành công, WinForms lưu JWT và vai trò trong SessionManager. Các yêu cầu tiếp theo gửi kèm Authorization: Bearer <token>. API kiểm tra quyền trước khi thao tác với dữ liệu.

🛠️ 3. Công nghệ và Công cụ Sử dụng

C# và .NET 8, ASP.NET Core Web API, Windows Forms.

SQL Server Express, EF Core Code-First, LINQ và Migrations.

JWT Bearer, ASP.NET Core Identity PasswordHasher.

HttpClient, System.Net.Http.Json, Swagger UI và SQL Server Management Studio (SSMS).

Các thư viện Entity Framework Core

Thư viện

Phiên bản

Microsoft.EntityFrameworkCore.SqlServer

8.0.28

Microsoft.EntityFrameworkCore.Tools

8.0.28

Microsoft.EntityFrameworkCore.Design

8.0.28

🗄️ 4. Thiết kế Cơ sở dữ liệu

Cơ sở dữ liệu DaLatFarmDbV2 gồm 6 bảng nghiệp vụ. EF Core quản lý riêng lịch sử migration trong __EFMigrationsHistory.

Bảng

Khóa chính

Nội dung và liên kết

Categories

CategoryId

Tên nhóm hàng và mô tả

Products

ProductId

Mã vạch, tên, đơn giá, tồn kho và CategoryId

Customers

CustomerId

Họ tên, số điện thoại, địa chỉ, điểm và hạng thành viên

Users

UserId

Tên đăng nhập, họ tên, mật khẩu đã băm, vai trò và trạng thái

Orders

OrderId

CustomerId, UserId, ngày lập, tổng tiền và trạng thái

OrderDetails

OrderDetailId

OrderId, ProductId, số lượng, đơn giá lúc bán và thành tiền

Một nhóm hàng có thể có nhiều sản phẩm. Một hóa đơn thuộc về một khách hàng, do một nhân viên lập và có thể gồm nhiều dòng sản phẩm. SQL Server kiểm soát tính duy nhất của mã vạch, số điện thoại khách hàng và tên đăng nhập.

Khách hàng mẫu theo đề Lab 3

Mã

Họ tên

Số điện thoại

Điểm

Hạng

1

Nguyễn Văn A

0901122334

150

Vàng

2

Trần Thị B

0918877665

50

Bạc

3

Lê Văn C

0983344556

10

Chuẩn

Khách hàng mới có điểm mặc định là 0 và hạng mặc định là Chuẩn.

⚙️ 5. Các chức năng đã hoàn thành

Phân hệ

Chức năng

Đăng nhập

Kiểm tra tài khoản, mật khẩu và trạng thái hoạt động, cấp JWT

Nhóm hàng

Thêm, xem, sửa, xóa, tìm theo tên và kiểm tra trùng tên

Khách hàng

Quản lý thông tin, điểm và hạng thành viên, tìm theo tên hoặc số điện thoại

Sản phẩm

Quản lý giá, mã vạch và số lượng, lọc theo nhóm, xem hàng sắp hết hoặc đã hết

Tài khoản

Quản lý nhân viên, khóa, mở khóa và đặt lại mật khẩu

Bán hàng POS

Chọn khách hàng, thêm sản phẩm vào giỏ và thanh toán

Hóa đơn

Xem chi tiết, tìm kiếm, lọc theo ngày và hủy hóa đơn

Thống kê

Tổng số hóa đơn, số đã thanh toán, số đã hủy, tổng doanh thu, doanh thu hôm nay, hóa đơn hôm nay và tổng số sản phẩm đã bán

Khi bán hàng, API lấy giá từ cơ sở dữ liệu, kiểm tra số lượng và lưu hóa đơn, chi tiết cùng thay đổi tồn kho trong một giao dịch. Khi hủy, hệ thống giữ hóa đơn để tra cứu và hoàn lại tồn kho. Hệ thống chặn xóa nhóm hàng đang có sản phẩm và khách hàng đã có hóa đơn.

🔐 6. Phân quyền Người dùng

Thao tác

Admin

Cashier

Đăng nhập và quản lý nhóm hàng

✅

✅

Xem, tìm, thêm và sửa khách hàng

✅

✅

Xóa khách hàng chưa có hóa đơn

✅

❌

Tra cứu sản phẩm và tồn kho

✅

✅

Thêm, sửa và xóa sản phẩm

✅

❌

Quản lý tài khoản nhân viên

✅

❌

Bán hàng, xem hóa đơn và chi tiết

✅

✅

Hủy hóa đơn, lọc theo nhân viên và xem thống kê

✅

❌

API kiểm tra quyền độc lập với việc ẩn nút trên WinForms.

Tài khoản thực hành cục bộ gồm admin và cashier với mật khẩu mẫu 123456. Ở môi trường Development, chương trình chỉ khởi tạo mật khẩu cho tài khoản mẫu chưa có mật khẩu khi kết nối đúng máy chủ và tên database ở mục 9. Không dùng tài khoản mẫu cho hệ thống thật.

🌐 7. Danh sách RESTful API

Các đường dẫn dưới đây được nhóm theo controller. Xem Swagger để biết cấu trúc JSON và tham số của từng yêu cầu.

/api/Auth

POST /api/Auth/login

GET /api/Auth/profile

/api/Categories

GET /api/Categories

GET /api/Categories/{id}

GET /api/Categories/search

POST /api/Categories

PUT /api/Categories/{id}

DELETE /api/Categories/{id}

GET /api/Categories/admin-dashboard

GET /api/Categories/staff-pos

/api/Customers

GET /api/Customers

GET /api/Customers/{id}

GET /api/Customers/search

POST /api/Customers

PUT /api/Customers/{id}

DELETE /api/Customers/{id}

/api/Products

GET /api/Products

GET /api/Products/{id}

GET /api/Products/search

GET /api/Products/category/{categoryId}

POST /api/Products

PUT /api/Products/{id}

DELETE /api/Products/{id}

GET /api/Products/out-of-stock

GET /api/Products/low-stock

/api/Users

GET /api/Users

GET /api/Users/{id}

GET /api/Users/search

POST /api/Users

PUT /api/Users/{id}

PATCH /api/Users/{id}/lock

PATCH /api/Users/{id}/unlock

PUT /api/Users/{id}/reset-password

PUT /api/Users/change-password

DELETE /api/Users/{id}

/api/Orders

GET /api/Orders

GET /api/Orders/{id}

GET /api/Orders/{id}/details

GET /api/Orders/search

GET /api/Orders/customer/{customerId}

GET /api/Orders/user/{userId}

GET /api/Orders/filter-date

POST /api/Orders

PATCH /api/Orders/{id}/cancel

GET /api/Orders/statistics

Ví dụ tìm khách hàng theo số điện thoại bằng GET /api/Customers/search?keyword=0901 hoặc xem hàng sắp hết bằng GET /api/Products/low-stock?threshold=10.

📂 8. Cấu trúc Solution

Vị trí

Nội dung

Mini-SuperMarket-TuGiaThinh.sln

Solution chứa hai project

MiniSupermarket.API/Controllers/

Auth, Categories, Customers, Products, Users và Orders

MiniSupermarket.API/Models/

Category, Customer, Product, User, Order và OrderDetail

MiniSupermarket.API/Data/SupermarketDbContext.cs

Ánh xạ bảng, quan hệ, chỉ mục và dữ liệu mẫu

MiniSupermarket.API/Migrations/

Lịch sử thay đổi cấu trúc và dữ liệu mẫu

MiniSupermarket.API/Program.cs

Kết nối SQL Server, xác thực, phân quyền và Swagger

MiniSupermarket.WinForms/

FormLogin, FormCategoryManagement, FormCustomerManagement, FormProductManagement, FormUserManagement, FormPOS, FormOrderManagement và FormStatistics

MiniSupermarket.WinForms/SessionManager.cs

Lưu thông tin phiên đăng nhập

🚀 9. Hướng dẫn Cài đặt và Khởi chạy

9.1. Chuẩn bị

Trên Windows, cài Visual Studio 2022 hỗ trợ .NET 8 với công cụ ASP.NET và Windows Forms, .NET 8 SDK, SQL Server Express và SSMS. Mở Mini-SuperMarket-TuGiaThinh.sln trên nhánh Buoi-3 và khôi phục các gói NuGet.

9.2. Kết nối SQL Server

Kiểm tra dịch vụ SQL Server (SQLEXPRESS) đang chạy. Đối chiếu phần sau trong MiniSupermarket.API/appsettings.json và giữ nguyên các mục cấu hình khác.

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DaLatFarmDbV2;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

Nếu dùng instance khác, hãy điều chỉnh cả điều kiện isLabDatabase trong Program.cs trước khi khởi tạo tài khoản mẫu. Chỉ áp dụng cho cơ sở dữ liệu thực hành.

API cần khóa ký JwtSettings:Secret. Nên đặt khóa riêng bằng User Secrets hoặc biến môi trường JwtSettings__Secret và loại bỏ khóa thật khỏi mã nguồn trước khi chia sẻ. Thay khóa nếu đã công khai.

9.3. Áp dụng migration

Trong Visual Studio, mở Tools → NuGet Package Manager → Package Manager Console. Chạy lần lượt tại dấu nhắc PM>.

Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
Get-Migration -Project MiniSupermarket.API -StartupProject MiniSupermarket.API

Kiểm tra cột Applied của cả bốn migration. Khi dùng source có sẵn, không cần tạo lại các migration này.

Migration

Mục đích

InitialCreateDatabase

Tạo nhóm hàng và sản phẩm

AddCustomersTable

Bổ sung bảng khách hàng

ExpandSixTables

Mở rộng mô hình lên sáu bảng nghiệp vụ

UpdateProductStock

Cập nhật tồn kho mẫu

9.4. Khởi chạy

Trong CMD tại thư mục chứa solution, chạy API trước.

dotnet run --project MiniSupermarket.API --launch-profile https

Giữ cửa sổ này mở. Khi API lắng nghe tại https://localhost:7267, truy cập Swagger UI. Mở CMD thứ hai tại cùng thư mục và chạy WinForms.

dotnet run --project MiniSupermarket.WinForms

Trong Visual Studio, bạn cũng có thể đặt cả hai project thành Start trong Multiple startup projects. Chờ API sẵn sàng trước khi đăng nhập. Nếu gặp lỗi từ chối kết nối, kiểm tra cửa sổ API và cổng HTTPS 7267.

🧪 10. Kiểm thử Hệ thống

10.1. Swagger và phân quyền

Dùng POST /api/Auth/login với tài khoản mẫu ở mục 6.

Chọn Authorize, dán giá trị token và xác nhận. Swagger tự thêm tiền tố Bearer.

Thử lấy danh sách, xem theo mã, thêm, tìm, sửa và xóa nhóm hàng và khách hàng thử nghiệm. Dùng tên và số điện thoại chưa có trong hệ thống.

Gọi GET /api/Orders/statistics với Admin, Cashier và khi chưa đăng nhập. Kết quả mong đợi lần lượt là HTTP 200, 403 và 401.

10.2. WinForms và SQL Server

Thêm một nhóm hàng và một khách hàng thử nghiệm trên WinForms. Sửa thông tin, tìm lại rồi đóng và mở lại cả API lẫn WinForms. Đối chiếu dữ liệu bằng SSMS.

USE [DaLatFarmDbV2];
SELECT CategoryId, CategoryName, Description FROM dbo.Categories ORDER BY CategoryId DESC;
SELECT CustomerId, CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank
FROM dbo.Customers ORDER BY CustomerId DESC;
SELECT ProductId, ProductName, StockQuantity FROM dbo.Products ORDER BY ProductId;
SELECT OrderId, CustomerId, UserId, OrderDate, TotalAmount, Status
FROM dbo.Orders ORDER BY OrderId DESC;
SELECT OrderId, ProductId, Quantity, UnitPrice, SubTotal
FROM dbo.OrderDetails ORDER BY OrderId DESC;

Dùng Admin xóa hai bản ghi thử chưa liên kết với sản phẩm hoặc hóa đơn. Chạy lại truy vấn để kiểm tra kết quả.

10.3. Bán hàng và hoàn kho

Ghi lại tồn kho của một sản phẩm còn ít nhất 2 đơn vị. Bán 2 đơn vị qua POS và kiểm tra tồn kho giảm 2. Dùng Admin hủy chính hóa đơn vừa tạo. Kiểm tra tồn kho trở về mức ban đầu, doanh thu loại trừ hóa đơn đã hủy và thao tác hủy lần hai không làm tăng tồn kho.

✅ 11. Kết quả đạt được

Ứng dụng đã tích hợp SQL Server với EF Core Code-First cho nhóm hàng và khách hàng. WinForms gọi API có xác thực JWT để quản lý dữ liệu, bán hàng và xem thống kê.

Trong lần thử POS ngày 18/12/2026, hai ảnh thống kê trước và sau thanh toán ghi nhận các thay đổi sau.

Chỉ tiêu

Trước

Sau

Tổng hóa đơn

16

17

Đã thanh toán

15

16

Đã hủy

1

1

Tổng doanh thu

2.201.000 đ

2.251.000 đ

Doanh thu trong ngày

0 đ

50.000 đ

Hóa đơn trong ngày

0

1

Số sản phẩm đã bán

45

47

Đây là số liệu của lần thử trên máy thực hành. Để xác nhận biến động tồn kho, thực hiện kiểm tra riêng ở mục 10.3.

📌 12. Định hướng Phát triển

Quản lý nhà cung cấp, phiếu nhập và tồn kho theo lô.

Theo dõi hạn sử dụng và cảnh báo rau củ sắp hết hạn.

In hóa đơn, xuất báo cáo Excel và PDF.

Bổ sung chương trình khuyến mãi và biểu đồ doanh thu theo ngày, tháng, năm.

👨‍💻 13. Tác giả

Họ tên sinh viên: Từ Gia Thịnh.

Mã sinh viên: 2124110231.

Lớp học phần: CCQ2411G.

Trường: Cao đẳng Công Thương TP.HCM.

Đề tài: Siêu thị Mini Rau sạch Đà Lạt Farm.