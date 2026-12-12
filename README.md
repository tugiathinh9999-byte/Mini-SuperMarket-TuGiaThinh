
# 🥬 SIÊU THỊ MINI RAU SẠCH ĐÀ LẠT FARM

> **Đề tài:** Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API – Siêu thị Mini Rau sạch Đà Lạt Farm.
>
> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162).
>
> **Bài thực hành:** Lab 3 – Tích hợp SQL Server và Entity Framework Core Code-First (Backend & WinForms Client).

---

## 📖 1. Giới thiệu đề tài

Đà Lạt Farm là hệ thống quản lý cửa hàng bán lẻ chuyên kinh doanh rau sạch, rau củ, trái cây và các sản phẩm nông nghiệp.

Hệ thống hỗ trợ quản lý nhóm hàng, khách hàng thân thiết, xác thực tài khoản và phân quyền người dùng.

Trong Lab 3, hệ thống được nâng cấp từ cơ chế lưu trữ dữ liệu tạm thời trên RAM sang cơ sở dữ liệu SQL Server thông qua Entity Framework Core Code-First, đảm bảo dữ liệu được lưu trữ lâu dài sau khi tắt và khởi động lại ứng dụng.

---

## 🏗️ 2. Mô hình Kiến trúc Hệ thống

Dự án được xây dựng theo mô hình Client - Server gồm hai project độc lập trong cùng một Solution:

- **MiniSupermarket.API (Backend):** ASP.NET Core Web API (.NET 8.0), chịu trách nhiệm xử lý nghiệp vụ, xác thực JWT, phân quyền và truy vấn cơ sở dữ liệu SQL Server bằng Entity Framework Core.
- **MiniSupermarket.WinForms (Frontend):** Windows Forms (.NET 8.0), cung cấp giao diện đăng nhập, quản lý nhóm hàng và khách hàng.
- **SQL Server:** Lưu trữ dữ liệu của hệ thống Đà Lạt Farm.

### Luồng hoạt động của hệ thống

1. Người dùng đăng nhập thông qua FormLogin.
2. WinForms gửi thông tin đăng nhập đến AuthController.
3. Backend xác thực tài khoản và cấp JWT Token.
4. SessionManager lưu trữ Token và vai trò người dùng.
5. WinForms gửi yêu cầu đến Web API kèm Bearer Token.
6. Backend xác thực và kiểm tra quyền truy cập.
7. Controller sử dụng SupermarketDbContext để truy vấn SQL Server.
8. Kết quả được trả về WinForms và hiển thị trên giao diện.

---

## 🛠️ 3. Công nghệ và Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0).
- **Backend:** ASP.NET Core Web API.
- **Frontend:** Windows Forms.
- **Cơ sở dữ liệu:** Microsoft SQL Server 2022 Express.
- **ORM:** Entity Framework Core 8.0.28.
- **Phương pháp xây dựng CSDL:** EF Core Code-First.
- **Quản lý phiên bản CSDL:** EF Core Migrations.
- **Truy vấn dữ liệu:** LINQ, Async/Await.
- **Bảo mật:** JWT Authentication & Authorization.
- **Kiểm tra dữ liệu:** Data Annotations.
- **Giao tiếp API:** HttpClient, System.Net.Http.Json.
- **Kiểm thử API:** Swagger UI.
- **Quản lý CSDL:** SQL Server Management Studio 21.
- **Môi trường phát triển:** Visual Studio 2022.
- **Quản lý mã nguồn:** Git và GitHub.

### Các thư viện Entity Framework Core

| Thư viện | Phiên bản |
|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.28 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.28 |
| Microsoft.EntityFrameworkCore.Design | 8.0.28 |

---

## 🗄️ 4. Thiết kế Cơ sở dữ liệu

- **Database:** DaLatFarmDb.
- **Server:** localhost\SQLEXPRESS.
- **Authentication:** Windows Authentication.

### 4.1. Bảng Categories – Quản lý nhóm hàng

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| CategoryId | INT | Khóa chính, tự động tăng |
| CategoryName | NVARCHAR(100) | Tên nhóm hàng |
| Description | NVARCHAR(255) | Mô tả nhóm hàng |

### Dữ liệu mẫu nhóm hàng

| Mã | Tên nhóm hàng | Mô tả |
|---|---|---|
| 1 | Rau ăn lá | Xà lách, cải thìa, cải ngọt, rau bina |
| 2 | Rau củ | Cà rốt, khoai tây, củ dền, củ cải trắng |
| 3 | Trái cây Đà Lạt | Dâu tây, bơ, hồng, chanh dây |
| 4 | Nấm tươi | Nấm kim châm, nấm đùi gà, nấm bào ngư |
| 5 | Rau gia vị | Hành lá, ngò rí, húng quế, bạc hà |

### 4.2. Bảng Products – Quản lý sản phẩm

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| ProductId | INT | Khóa chính, tự động tăng |
| Barcode | NVARCHAR(50) | Mã vạch sản phẩm |
| ProductName | NVARCHAR(150) | Tên sản phẩm |
| Price | DECIMAL(18,2) | Giá bán |
| StockQuantity | INT | Số lượng tồn kho |
| CategoryId | INT | Khóa ngoại liên kết Categories |

Bảng Categories và Products có quan hệ Một - Nhiều (1-N). Một nhóm hàng có thể chứa nhiều sản phẩm.

Trong Lab 3, bảng Products được khởi tạo để phục vụ phát triển chức năng quản lý sản phẩm ở các buổi tiếp theo.

### 4.3. Bảng Customers – Quản lý khách hàng

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| CustomerId | INT | Khóa chính, tự động tăng |
| CustomerName | NVARCHAR(100) | Họ tên khách hàng |
| PhoneNumber | VARCHAR(15) | Số điện thoại |
| Address | NVARCHAR(200) | Địa chỉ |
| RewardPoints | INT | Điểm tích lũy |
| MembershipRank | NVARCHAR(50) | Hạng thành viên |

### Dữ liệu mẫu khách hàng

| Mã | Họ tên | Số điện thoại | Điểm | Hạng |
|---|---|---|---|---|
| 1 | Nguyễn Văn A | 0901122334 | 150 | Vàng |
| 2 | Trần Thị B | 0918877665 | 50 | Bạc |
| 3 | Lê Văn C | 0983344556 | 10 | Chuẩn |

---

## ⚙️ 5. Các chức năng đã hoàn thành

### 5.1. Đăng nhập và bảo mật JWT

- Xác thực tài khoản thông qua AuthController.
- Cấp JWT Token khi đăng nhập thành công.
- Quản lý phiên đăng nhập bằng SessionManager.
- Đính kèm Bearer Token khi gọi API.
- Kiểm tra chữ ký và thời hạn Token.
- Phân quyền truy cập theo vai trò Admin và Cashier.

### 5.2. Quản lý nhóm hàng (Categories)

- Xem danh sách nhóm hàng.
- Xem chi tiết nhóm hàng theo ID.
- Thêm mới nhóm hàng.
- Cập nhật thông tin nhóm hàng.
- Xóa nhóm hàng.
- Tìm kiếm nhóm hàng theo tên.
- Kiểm tra dữ liệu đầu vào bằng Data Annotations.
- Không cho phép xóa nhóm hàng đang chứa sản phẩm.
- Lưu trữ dữ liệu trực tiếp vào SQL Server.

### 5.3. Quản lý khách hàng (Customers)

- Xem danh sách khách hàng.
- Xem chi tiết khách hàng theo ID.
- Thêm mới khách hàng.
- Cập nhật thông tin khách hàng.
- Xóa khách hàng.
- Tìm kiếm theo tên hoặc số điện thoại.
- Quản lý điểm tích lũy.
- Quản lý hạng thành viên.
- Kiểm tra định dạng số điện thoại.
- Kiểm tra trùng số điện thoại.
- Kiểm tra dữ liệu không hợp lệ.
- Lưu trữ dữ liệu khách hàng trên SQL Server.

### 5.4. Tích hợp Entity Framework Core

- Xây dựng các Model ánh xạ bảng SQL Server.
- Xây dựng SupermarketDbContext.
- Cấu hình Connection String trong appsettings.json.
- Đăng ký DbContext bằng Dependency Injection.
- Sử dụng EF Core Code-First và Migrations.
- Khởi tạo dữ liệu mẫu bằng HasData().
- Sử dụng ToListAsync(), FindAsync() và SaveChangesAsync().
- Sử dụng AsNoTracking() cho các truy vấn chỉ đọc.
- Đảm bảo dữ liệu được lưu trữ lâu dài.

---

## 🔐 6. Phân quyền Người dùng

| Chức năng | Admin | Cashier |
|---|:---:|:---:|
| Đăng nhập hệ thống | ✅ | ✅ |
| Xem nhóm hàng | ✅ | ✅ |
| Thêm nhóm hàng | ✅ | ✅ |
| Sửa nhóm hàng | ✅ | ✅ |
| Xóa nhóm hàng | ✅ | ✅ |
| Tìm kiếm nhóm hàng | ✅ | ✅ |
| Xem khách hàng | ✅ | ✅ |
| Thêm khách hàng | ✅ | ✅ |
| Sửa khách hàng | ✅ | ✅ |
| Tìm kiếm khách hàng | ✅ | ✅ |
| Xóa khách hàng | ✅ | ❌ |
| Admin Dashboard | ✅ | ❌ |
| Staff POS | ✅ | ✅ |

Quyền truy cập được kiểm tra tại Backend thông qua Authorize. Giao diện WinForms khóa nút xóa khách hàng khi đăng nhập bằng tài khoản Cashier.

### Tài khoản kiểm thử

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| admin | 123456 | Admin |
| cashier | 123456 | Cashier |

Các tài khoản trên chỉ phục vụ mục đích thực hành.

---

## 🌐 7. Danh sách RESTful API

### 7.1. Authentication API

| Method | Endpoint | Chức năng |
|---|---|---|
| POST | /api/Auth/login | Đăng nhập và cấp JWT Token |

### 7.2. Categories API

| Method | Endpoint | Chức năng |
|---|---|---|
| GET | /api/Categories | Lấy danh sách nhóm hàng |
| GET | /api/Categories/{id} | Lấy nhóm hàng theo ID |
| GET | /api/Categories/search?keyword=... | Tìm kiếm nhóm hàng |
| POST | /api/Categories | Thêm nhóm hàng |
| PUT | /api/Categories/{id} | Cập nhật nhóm hàng |
| DELETE | /api/Categories/{id} | Xóa nhóm hàng |
| GET | /api/Categories/admin-dashboard | Kiểm tra quyền Admin |
| GET | /api/Categories/staff-pos | Kiểm tra quyền nhân viên |

### 7.3. Customers API

| Method | Endpoint | Chức năng |
|---|---|---|
| GET | /api/Customers | Lấy danh sách khách hàng |
| GET | /api/Customers/{id} | Lấy khách hàng theo ID |
| GET | /api/Customers/search?keyword=... | Tìm kiếm khách hàng |
| POST | /api/Customers | Thêm khách hàng |
| PUT | /api/Customers/{id} | Cập nhật khách hàng |
| DELETE | /api/Customers/{id} | Xóa khách hàng (Chỉ Admin) |

---

## 📂 8. Cấu trúc Solution

```
Mini-SuperMarket-TuGiaThinh/
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   │
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   │
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── Product.cs
│   │   └── Customer.cs
│   │
│   ├── Migrations/
│   │   ├── InitialCreateDatabase
│   │   ├── AddCustomersTable
│   │   └── SupermarketDbContextModelSnapshot.cs
│   │
│   ├── Properties/
│   │   └── launchSettings.json
│   │
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   ├── FormLogin.cs
│   ├── FormCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   ├── SessionManager.cs
│   ├── ApiClientService.cs
│   └── Program.cs
│
├── Mini-SuperMarket-TuGiaThinh.sln
└── README.md
```

---

## 🚀 9. Hướng dẫn Cài đặt và Khởi chạy

### 9.1. Yêu cầu môi trường

- Visual Studio 2022.
- .NET 8.0 SDK.
- SQL Server 2022 Express.
- SQL Server Management Studio.

### 9.2. Cấu hình kết nối SQL Server

Mở file appsettings.json trong project MiniSupermarket.API và cấu hình:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DaLatFarmDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Điều chỉnh Server Name nếu sử dụng SQL Server Instance khác.

### 9.3. Khởi tạo cơ sở dữ liệu

Mở Package Manager Console trong Visual Studio:

Tools → NuGet Package Manager → Package Manager Console.

Chạy lệnh:

```powershell
Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
```

Entity Framework Core sẽ áp dụng các Migration có sẵn, tự động tạo Database DaLatFarmDb, các bảng và dữ liệu mẫu nếu cơ sở dữ liệu chưa tồn tại.

### 9.4. Khởi chạy Backend và Frontend

1. Mở file Solution (.sln) bằng Visual Studio.
2. Nhấp chuột phải vào Solution và chọn Properties.
3. Chọn Startup Project.
4. Chọn Multiple startup projects.
5. Thiết lập MiniSupermarket.API thành Start.
6. Thiết lập MiniSupermarket.WinForms thành Start.
7. Nhấn Apply → OK.
8. Nhấn F5 để chạy chương trình.

### 9.5. Thông tin kết nối API

- HTTPS: https://localhost:7267
- HTTP: http://localhost:5216
- Swagger: https://localhost:7267/swagger/index.html

WinForms sử dụng HTTPS cổng 7267 để giao tiếp với Backend.

---

## 🧪 10. Kiểm thử Hệ thống

### 10.1. Kiểm thử trên Swagger UI

- Kiểm thử đăng nhập và nhận JWT Token.
- Kiểm thử xác thực và phân quyền.
- Kiểm thử CRUD nhóm hàng.
- Kiểm thử CRUD khách hàng.
- Kiểm thử chức năng tìm kiếm.
- Kiểm thử dữ liệu đầu vào không hợp lệ.
- Kiểm thử quyền xóa khách hàng của Admin và Cashier.

### 10.2. Kiểm thử trên SQL Server

Sử dụng SQL Server Management Studio để kiểm tra dữ liệu:

```sql
USE DaLatFarmDb;

SELECT * FROM dbo.Categories;

SELECT * FROM dbo.Products;

SELECT * FROM dbo.Customers;
```

### 10.3. Kiểm thử trên WinForms

- Đăng nhập bằng tài khoản Admin và Cashier.
- Kiểm tra chức năng thêm, sửa, xóa và tìm kiếm nhóm hàng.
- Kiểm tra chức năng quản lý khách hàng.
- Kiểm tra nút xóa khách hàng bị khóa đối với Cashier.
- Đối chiếu dữ liệu giữa WinForms và SQL Server.
- Tắt và khởi động lại ứng dụng để kiểm tra tính bền vững của dữ liệu.

---

## ✅ 11. Kết quả đạt được

- Tích hợp thành công SQL Server và Entity Framework Core.
- Xây dựng cơ sở dữ liệu theo phương pháp Code-First.
- Tạo thành công các bảng Categories, Products và Customers.
- Chuyển đổi dữ liệu In-Memory sang SQL Server.
- Hoàn thành CRUD nhóm hàng và khách hàng bằng EF Core.
- Giữ nguyên chức năng bảo mật JWT và phân quyền.
- Dữ liệu được lưu trữ lâu dài sau khi khởi động lại ứng dụng.
- Xây dựng giao diện phù hợp với đề tài Siêu thị Mini Rau sạch Đà Lạt Farm.

---

## 📌 12. Định hướng Phát triển

- Xây dựng chức năng quản lý sản phẩm.
- Quản lý số lượng tồn kho.
- Quản lý hóa đơn bán hàng.
- Quản lý chi tiết hóa đơn.
- Quản lý tài khoản nhân viên.
- Thống kê doanh thu và báo cáo bán hàng.
- Hoàn thiện hệ thống quản lý cửa hàng Đà Lạt Farm.

---

## 👨‍💻 13. Tác giả

- **Họ tên sinh viên:** Từ Gia Thịnh.
- **Mã sinh viên:** 2124110231.
- **Lớp học phần:** CCQ2411G.
- **Trường:** Cao đẳng Công Thương TP.HCM.
- **Đề tài:** Siêu thị Mini Rau sạch Đà Lạt Farm.
