# 🥬 SIÊU THỊ MINI RAU SẠCH ĐÀ LẠT FARM

> **Đề tài:** Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API – Siêu thị Mini Rau sạch Đà Lạt Farm.
>
> **Môn học:** Lập trình Ứng dụng .NET Core (229162).
>
> **Bài thực hành:** Lab 3 – Tích hợp SQL Server và Entity Framework Core Code-First.

---

## 📖 1. Giới thiệu đề tài

Hệ thống quản lý siêu thị Mini Rau sạch Đà Lạt Farm được xây dựng nhằm hỗ trợ quản lý sản phẩm, nhóm hàng, khách hàng, nhân viên, bán hàng tại quầy, hóa đơn và thống kê doanh thu.

Lab 3 kế thừa chức năng xác thực JWT và phân quyền từ Lab 2, đồng thời chuyển đổi dữ liệu In-Memory sang SQL Server thông qua Entity Framework Core Code-First.

---

## 🏗️ 2. Kiến trúc hệ thống

Hệ thống được xây dựng theo mô hình Client - Server.

- **MiniSupermarket.API:** Cung cấp RESTful API, xử lý nghiệp vụ, xác thực và truy vấn cơ sở dữ liệu.
- **MiniSupermarket.WinForms:** Cung cấp giao diện quản lý, giao tiếp với API bằng HttpClient và hiển thị dữ liệu bằng DataGridView.
- **SQL Server:** Lưu trữ và quản lý dữ liệu của hệ thống.

### Luồng hoạt động

```mermaid
flowchart LR
    A[WinForms Client] <-->|HTTP / JSON / JWT| B[ASP.NET Core Web API]
    B <-->|Entity Framework Core| C[(SQL Server)]
```

---

## 🛠️ 3. Công nghệ sử dụng

| Công nghệ | Mục đích |
|---|---|
| C# - .NET 8.0 | Ngôn ngữ và nền tảng phát triển |
| ASP.NET Core Web API | Xây dựng Backend |
| Windows Forms | Xây dựng giao diện |
| SQL Server Express | Lưu trữ dữ liệu |
| Entity Framework Core | Truy vấn và quản lý CSDL |
| Code-First và Migrations | Khởi tạo và cập nhật CSDL |
| JWT Authentication | Xác thực người dùng |
| Authorization | Phân quyền người dùng |
| PasswordHasher | Băm mật khẩu |
| Swagger UI | Kiểm thử API |
| Visual Studio 2022 | Môi trường phát triển |
| GitHub | Quản lý mã nguồn |

---

## 🗄️ 4. Cơ sở dữ liệu

- **Database:** DaLatFarmDbV2.
- **Server:** localhost\SQLEXPRESS.
- **Phương pháp:** Entity Framework Core Code-First.
- **Số lượng:** 6 bảng nghiệp vụ.

| STT | Tên bảng | Chức năng |
|---|---|---|
| 1 | Categories | Quản lý nhóm hàng |
| 2 | Products | Quản lý sản phẩm và tồn kho |
| 3 | Customers | Quản lý khách hàng |
| 4 | Users | Quản lý tài khoản nhân viên |
| 5 | Orders | Quản lý hóa đơn |
| 6 | OrderDetails | Quản lý chi tiết hóa đơn |

### Sơ đồ quan hệ cơ sở dữ liệu

```mermaid
erDiagram
    Categories ||--o{ Products : contains
    Customers ||--o{ Orders : places
    Users ||--o{ Orders : creates
    Orders ||--o{ OrderDetails : contains
    Products ||--o{ OrderDetails : includes
```

### Danh sách Migration

- `InitialCreateDatabase` – Khởi tạo bảng Categories và Products.
- `AddCustomersTable` – Bổ sung bảng Customers.
- `ExpandSixTables` – Mở rộng hệ thống thành 6 bảng.
- `UpdateProductStock` – Cập nhật dữ liệu tồn kho mẫu.

---

## ⚙️ 5. Các chức năng đã hoàn thành

### 🔐 Xác thực và phân quyền

- Đăng nhập bằng tài khoản lưu trong SQL Server.
- Băm mật khẩu bằng PasswordHasher.
- Xác thực bằng JWT Token.
- Phân quyền Admin và Cashier.
- Quản lý phiên đăng nhập bằng SessionManager.

### 📦 Quản lý nhóm hàng và sản phẩm

- Thêm, sửa, xóa và tìm kiếm nhóm hàng.
- Thêm, sửa, xóa và tìm kiếm sản phẩm.
- Quản lý mã vạch, giá bán và số lượng tồn kho.
- Lọc sản phẩm theo nhóm hàng.
- Kiểm tra sản phẩm sắp hết hàng và hết hàng.

### 👥 Quản lý khách hàng

- Thêm, sửa, xóa và tìm kiếm khách hàng.
- Tìm kiếm theo tên hoặc số điện thoại.
- Quản lý điểm tích lũy và hạng thành viên.
- Kiểm tra số điện thoại trùng lặp.

### 👤 Quản lý tài khoản

- Thêm, sửa, xóa và tìm kiếm tài khoản.
- Khóa và mở khóa tài khoản.
- Thay đổi và đặt lại mật khẩu.
- Quản lý quyền truy cập.

### 🛒 Bán hàng tại quầy (POS)

- Lựa chọn khách hàng và sản phẩm.
- Quản lý giỏ hàng.
- Tính tổng tiền và tiền thừa.
- Thanh toán và tạo hóa đơn.
- Tự động trừ số lượng tồn kho.

### 🧾 Quản lý hóa đơn

- Xem danh sách và chi tiết hóa đơn.
- Tìm kiếm và lọc hóa đơn theo thời gian.
- Hủy hóa đơn và hoàn lại tồn kho.
- Sử dụng Transaction để đảm bảo tính toàn vẹn dữ liệu.

### 📊 Thống kê doanh thu

- Tổng số hóa đơn.
- Hóa đơn đã thanh toán và đã hủy.
- Tổng doanh thu và doanh thu hôm nay.
- Số hóa đơn hôm nay.
- Tổng số sản phẩm đã bán.

---

## 🔑 6. Phân quyền người dùng

| Chức năng | Admin | Cashier |
|---|:---:|:---:|
| Đăng nhập hệ thống | ✅ | ✅ |
| Quản lý nhóm hàng | ✅ | ✅ |
| Xem và tìm kiếm sản phẩm | ✅ | ✅ |
| Thêm, sửa, xóa sản phẩm | ✅ | ❌ |
| Kiểm tra tồn kho | ✅ | ✅ |
| Xem, thêm, sửa khách hàng | ✅ | ✅ |
| Xóa khách hàng | ✅ | ❌ |
| Quản lý tài khoản | ✅ | ❌ |
| Bán hàng POS | ✅ | ✅ |
| Xem hóa đơn | ✅ | ✅ |
| Hủy hóa đơn | ✅ | ❌ |
| Thống kê doanh thu | ✅ | ❌ |

### Tài khoản kiểm thử

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| admin | 123456 | Admin |
| cashier | 123456 | Cashier |

Mật khẩu mẫu chỉ sử dụng trong môi trường thực hành.

---

## 🌐 7. Danh sách API

| Controller | Endpoint | Chức năng |
|---|---|---|
| AuthController | `/api/Auth` | Đăng nhập và xác thực JWT |
| CategoriesController | `/api/Categories` | Quản lý nhóm hàng |
| CustomersController | `/api/Customers` | Quản lý khách hàng |
| ProductsController | `/api/Products` | Quản lý sản phẩm và tồn kho |
| UsersController | `/api/Users` | Quản lý tài khoản |
| OrdersController | `/api/Orders` | Bán hàng, hóa đơn và thống kê |

Các API sử dụng phương thức GET, POST, PUT, DELETE và PATCH.

---

## 📂 8. Cấu trúc Solution

```text
Mini-SuperMarket-TuGiaThinh/
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   ├── ProductsController.cs
│   │   ├── UsersController.cs
│   │   └── OrdersController.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── Customer.cs
│   │   ├── Product.cs
│   │   ├── User.cs
│   │   ├── Order.cs
│   │   └── OrderDetail.cs
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   ├── Migrations/
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   ├── FormLogin.cs
│   ├── FormCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   ├── FormProductManagement.cs
│   ├── FormUserManagement.cs
│   ├── FormPOS.cs
│   ├── FormOrderManagement.cs
│   ├── FormStatistics.cs
│   ├── ApiClientService.cs
│   └── SessionManager.cs
│
└── README.md
```

---

## 🚀 9. Hướng dẫn cài đặt và khởi chạy

### 9.1. Yêu cầu môi trường

- Visual Studio 2022.
- .NET 8.0 SDK.
- SQL Server Express.
- SQL Server Management Studio (SSMS).

### 9.2. Tải mã nguồn

```bash
git clone -b Buoi-3 https://github.com/tugiathinh9999-byte/Mini-SuperMarket-TuGiaThinh.git
```

### 9.3. Cấu hình kết nối SQL Server

Kiểm tra phần ConnectionStrings trong `MiniSupermarket.API/appsettings.json`.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DaLatFarmDbV2;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Giữ nguyên các cấu hình khác khi chỉnh sửa chuỗi kết nối.

### 9.4. Khởi tạo cơ sở dữ liệu

Mở **Tools → NuGet Package Manager → Package Manager Console** và thực hiện:

```powershell
Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
```

Kiểm tra Migration:

```powershell
Get-Migration -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
```

### 9.5. Khởi chạy hệ thống

1. Mở file Solution bằng Visual Studio.
2. Chọn Solution → Properties → Startup Project.
3. Chọn Multiple startup projects.
4. Thiết lập cả hai project thành Start.
5. Nhấn Apply → OK.
6. Nhấn F5 để khởi chạy hệ thống.

### 9.6. Thông tin kết nối

- HTTPS: https://localhost:7267
- HTTP: http://localhost:5216
- Swagger: https://localhost:7267/swagger/index.html
- Database: DaLatFarmDbV2.

---

## 🧪 10. Kiểm thử hệ thống

### Kiểm thử Swagger

- Đăng nhập thông qua `/api/Auth/login`.
- Nhận JWT Token và thực hiện Authorize.
- Kiểm tra các chức năng CRUD và tìm kiếm.
- Kiểm tra phân quyền Admin và Cashier.
- Kiểm tra nghiệp vụ bán hàng và hóa đơn.

### Kiểm thử SQL Server

```sql
USE DaLatFarmDbV2;

SELECT * FROM Categories;
SELECT * FROM Products;
SELECT * FROM Customers;
SELECT UserId, Username, FullName, Role, IsActive FROM Users;
SELECT * FROM Orders;
SELECT * FROM OrderDetails;
SELECT * FROM __EFMigrationsHistory;
```

### Kiểm thử WinForms

- Kiểm tra đăng nhập và phân quyền.
- Kiểm tra thêm, sửa, xóa và tìm kiếm dữ liệu.
- Kiểm tra dữ liệu sau khi khởi động lại ứng dụng.
- Kiểm tra thanh toán và cập nhật tồn kho.
- Kiểm tra hủy hóa đơn và hoàn tồn kho.
- Kiểm tra thống kê doanh thu.

---

## ✅ 11. Kết quả đạt được

- Tích hợp SQL Server và Entity Framework Core Code-First.
- Xây dựng cơ sở dữ liệu gồm 6 bảng nghiệp vụ.
- Hoàn thành CRUD nhóm hàng và khách hàng theo yêu cầu Lab 3.
- Kế thừa xác thực JWT và phân quyền từ Lab 2.
- Xây dựng chức năng quản lý sản phẩm và tài khoản.
- Xây dựng chức năng bán hàng POS và quản lý hóa đơn.
- Xây dựng chức năng thống kê doanh thu.
- Kết nối WinForms với Web API và SQL Server.

---

## 📌 12. Định hướng phát triển

- Quản lý nhà cung cấp và nhập hàng.
- Quản lý lô hàng và hạn sử dụng.
- Cảnh báo sản phẩm sắp hết hạn.
- Quản lý chương trình khuyến mãi.
- Tự động tích điểm thành viên.
- In hóa đơn bán hàng.
- Xuất báo cáo Excel và PDF.
- Thống kê doanh thu bằng biểu đồ.

---

## 👨‍💻 13. Tác giả

- **Họ tên sinh viên:** Từ Gia Thịnh.
- **Mã sinh viên:** 2124110231.
- **Lớp học phần:** CCQ2411G.
- **Trường:** Cao đẳng Công Thương TP.HCM.