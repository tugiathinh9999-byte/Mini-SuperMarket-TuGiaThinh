# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)\
> **Bài thực hành:** Lab 2 – Xây dựng hệ thống xác thực JWT Authentication & Authorization, kết nối WinForms Client.

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng gồm 2 project độc lập trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0), chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ, cung cấp RESTful API và triển khai cơ chế xác thực, phân quyền bằng JWT.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0), đóng vai trò giao diện quản lý tại quầy. Sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API, gửi JWT Token trong HTTP Header và hiển thị dữ liệu lên `DataGridView`.

### Luồng xác thực và phân quyền

1. Người dùng mở ứng dụng WinForms và đăng nhập thông qua `FormLogin`.
2. WinForms gửi thông tin tài khoản và mật khẩu đến `AuthController`.
3. Backend kiểm tra thông tin đăng nhập và cấp JWT Token nếu hợp lệ.
4. `SessionManager` lưu trữ JWT Token và thông tin vai trò của tài khoản đang đăng nhập.
5. Các Form quản lý sử dụng JWT Token để gửi yêu cầu đến API thông qua Bearer Authentication.
6. Backend xác thực Token và kiểm tra quyền truy cập trước khi xử lý yêu cầu.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 8.0).
- **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ.
- **Frontend:** Windows Forms App (.NET 8.0), `HttpClient`, `System.Net.Http.Json`.
- **Bảo mật:** JWT (JSON Web Token), Bearer Authentication, Authentication & Authorization.
- **Xác thực:** `AuthController`, JWT Token Generation, Token Validation.
- **Quản lý phiên đăng nhập:** `SessionManager`.
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`).
- **Môi trường phát triển:** Visual Studio 2022 / 2026.

---

## 🔐 3. Các chức năng bảo mật và xác thực JWT (Lab 2)

### 3.1. Backend – MiniSupermarket.API

**AuthController – Xác thực tài khoản**

- Tiếp nhận thông tin đăng nhập từ Client.
- Kiểm tra tài khoản và mật khẩu.
- Xác thực thông tin người dùng.
- Sinh JWT Token khi đăng nhập thành công.
- Trả về Token và thông tin vai trò của người dùng cho Client.

**JWT Authentication – Xác thực Token**

- Cấu hình JWT Authentication trong `Program.cs`.
- Kiểm tra tính hợp lệ của Token.
- Kiểm tra chữ ký, thời hạn và các thông tin xác thực.
- Sử dụng Bearer Authentication để bảo vệ API.

**Authorization – Phân quyền truy cập**

- Kiểm soát quyền truy cập API dựa trên vai trò người dùng.
- Phân biệt quyền Admin và Cashier.
- Ngăn chặn người dùng không đủ quyền thực hiện các chức năng được bảo vệ.

### 3.2. Frontend – MiniSupermarket.WinForms

**FormLogin – Giao diện đăng nhập**

- Xây dựng giao diện đăng nhập cho người dùng.
- Nhập tài khoản và mật khẩu.
- Gửi thông tin đăng nhập đến API.
- Nhận JWT Token khi xác thực thành công.
- Chuyển đến giao diện quản lý sau khi đăng nhập thành công.
- Thông báo khi thông tin đăng nhập không hợp lệ.

**SessionManager – Quản lý phiên đăng nhập**

- Lưu trữ JWT Token sau khi đăng nhập thành công.
- Lưu trữ vai trò tài khoản hiện tại (`CurrentRole`).
- Cung cấp thông tin phiên đăng nhập cho các Form khác.
- Hỗ trợ các Form gửi Token khi gọi API.
- Quản lý trạng thái người dùng đang đăng nhập.

**Bearer Token – Gửi Token đến API**



Các Form quản lý sử dụng `HttpClient` để đính kèm JWT Token vào HTTP Header:



`Authorization: Bearer <JWT_TOKEN>`



Nhờ đó, Backend có thể xác thực người dùng trước khi cho phép truy cập các API được bảo vệ.

### 3.3. Phân quyền người dùng

Hệ thống phân chia thành hai vai trò chính:

| **Chức năng**         | **Admin** | **Cashier** |
| --------------------- | --------- | ----------- |
| Đăng nhập hệ thống    | ✅         | ✅           |
| Quản lý nhóm hàng     | ✅         | ✅           |
| Quản lý khách hàng    | ✅         | ✅           |
| Xem danh sách dữ liệu | ✅         | ✅           |
| Tìm kiếm dữ liệu      | ✅         | ✅           |
| Thêm dữ liệu          | ✅         | ✅           |
| Cập nhật dữ liệu      | ✅         | ✅           |
| Xóa khách hàng        | ✅         | ❌           |

*Lưu ý: Quyền truy cập thực tế được kiểm tra tại Backend. Việc ẩn hoặc vô hiệu hóa nút chức năng trên WinForms chỉ là lớp kiểm soát giao diện bổ sung.*

---

## 📂 4. Cấu trúc Solution & Các phân hệ đã hoàn thành
```
Mini-SuperMarket-TuGiaThinh/
│
├── MiniSupermarket.API/                # Backend Web API
│   │
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng
│   │
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập và cấp JWT
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm nhóm hàng
│   │   └── CustomersController.cs      # API CRUD & Tìm kiếm khách hàng
│   │
│   └── Program.cs                      # Cấu hình JWT, Authentication,
│                                       # Authorization và Swagger
│
├── MiniSupermarket.WinForms/           # Frontend Windows Forms
│   │
│   ├── FormLogin.cs                    # Giao diện đăng nhập
│   ├── SessionManager.cs               # Quản lý JWT Token và phiên đăng nhập
│   ├── FormCategoryManagement.cs       # Quản lý nhóm hàng
│   └── FormCustomerManagement.cs      # Quản lý khách hàng
│
└── README.md                           # Tài liệu mô tả dự án

```

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án

### 5.1. Khởi chạy hệ thống

1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution và chọn **Properties**.
3. Chọn mục **Startup Project**.
4. Tích chọn **Multiple startup projects**.
5. Thiết lập cột Action cho hai project thành `Start`:
   - `MiniSupermarket.API` → Start.
   - `MiniSupermarket.WinForms` → Start.
6. Nhấn **Apply → OK**.
7. Nhấn `F5` để khởi chạy đồng thời Backend và Frontend.

### 5.2. Kiểm thử chức năng đăng nhập

1. Khởi chạy ứng dụng WinForms.
2. Hệ thống hiển thị `FormLogin`.
3. Nhập tài khoản và mật khẩu.
4. WinForms gửi thông tin đến API đăng nhập trong `AuthController`.
5. Backend xác thực tài khoản và trả về JWT Token nếu hợp lệ.
6. `SessionManager` lưu Token và vai trò người dùng.
7. Người dùng được chuyển đến giao diện quản lý tương ứng.

### 5.3. Kiểm thử JWT Authentication

- Sử dụng Swagger UI để kiểm thử các API.
- Kiểm tra API được bảo vệ khi chưa có Token.
- Kiểm tra API khi gửi JWT Token hợp lệ.
- Kiểm tra trường hợp Token không hợp lệ hoặc hết hạn.
- Kiểm tra quyền truy cập theo vai trò Admin và Cashier.

### 5.4. Thông tin kết nối API

- HTTPS: `https://localhost:7123`
- HTTP: `http://localhost:5279`
- WinForms sử dụng HTTPS cổng `7123` để giao tiếp với Backend.

**Lưu ý:** Cần khởi chạy API trước hoặc sử dụng cấu hình Multiple startup projects để đảm bảo Backend sẵn sàng nhận yêu cầu từ WinForms.

---

## 👨‍💻 6. Tác giả

- **Họ tên sinh viên:** [Từ Gia Thịnh]
- **Mã sinh viên:** [2124110231]
- **Lớp học phần:** [CCQ2411G]
