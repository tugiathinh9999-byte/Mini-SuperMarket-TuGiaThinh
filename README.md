# 🥬 SIÊU THỊ MINI RAU SẠCH ĐÀ LẠT FARM

> **Đề tài:** Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API – Siêu thị Mini Rau sạch Đà Lạt Farm.
>
> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162).
>
> **Bài thực hành:** Lab 3 – Tích hợp SQL Server và Entity Framework Core Code-First (Backend & WinForms Client).

---

## 📖 1. Giới thiệu đề tài

Siêu thị Mini Rau sạch Đà Lạt Farm là hệ thống quản lý cửa hàng bán lẻ chuyên cung cấp các sản phẩm rau sạch, rau củ, trái cây, nấm tươi và các loại nông sản đặc trưng của Đà Lạt.

Hệ thống được xây dựng nhằm hỗ trợ nhân viên và quản trị viên thực hiện các nghiệp vụ quản lý cửa hàng một cách thuận tiện, chính xác và hiệu quả.

Các chức năng chính của hệ thống bao gồm:

- Đăng nhập và phân quyền người dùng.
- Quản lý nhóm hàng.
- Quản lý sản phẩm.
- Quản lý số lượng tồn kho.
- Quản lý khách hàng thành viên.
- Quản lý tài khoản nhân viên.
- Bán hàng tại quầy (POS).
- Quản lý hóa đơn bán hàng.
- Quản lý chi tiết hóa đơn.
- Thống kê doanh thu.

Trong Lab 3, hệ thống được nâng cấp từ mô hình lưu trữ dữ liệu tạm thời trên bộ nhớ RAM (In-Memory Data) sang lưu trữ dữ liệu trên SQL Server thông qua Entity Framework Core theo phương pháp Code-First.

Hệ thống kế thừa chức năng xác thực JWT Authentication và Authorization đã xây dựng ở Lab 2, đồng thời mở rộng các nghiệp vụ quản lý bán hàng thực tế.

---

## 🏗️ 2. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution và sử dụng SQL Server để lưu trữ dữ liệu.

### 2.1. MiniSupermarket.API (Backend)

Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm:

- Cung cấp RESTful API.
- Xử lý các nghiệp vụ của hệ thống.
- Kết nối và truy vấn SQL Server.
- Quản lý dữ liệu bằng Entity Framework Core.
- Xác thực người dùng bằng JWT.
- Phân quyền Admin và Cashier.
- Kiểm tra tính hợp lệ của dữ liệu.
- Xử lý giao dịch bán hàng.
- Quản lý số lượng tồn kho.
- Thống kê doanh thu.

### 2.2. MiniSupermarket.WinForms (Frontend Client)

Ứng dụng Windows Forms (.NET 8.0) chịu trách nhiệm:

- Cung cấp giao diện tương tác với người dùng.
- Đăng nhập hệ thống.
- Gửi yêu cầu đến Web API thông qua HttpClient.
- Đính kèm JWT Token vào HTTP Header.
- Hiển thị dữ liệu lên DataGridView.
- Thực hiện các thao tác thêm, sửa, xóa và tìm kiếm.
- Hỗ trợ bán hàng tại quầy.
- Hiển thị thông tin hóa đơn.
- Hiển thị thống kê doanh thu.

### 2.3. SQL Server (Database)

Cơ sở dữ liệu SQL Server chịu trách nhiệm:

- Lưu trữ dữ liệu của hệ thống.
- Quản lý quan hệ giữa các bảng.
- Đảm bảo tính toàn vẹn dữ liệu.
- Quản lý khóa chính và khóa ngoại.
- Đảm bảo dữ liệu được lưu trữ sau khi đóng ứng dụng.

### 2.4. Luồng hoạt động của hệ thống

1. Người dùng mở ứng dụng WinForms.
2. Người dùng nhập tài khoản và mật khẩu tại FormLogin.
3. WinForms gửi yêu cầu đăng nhập đến AuthController.
4. Backend truy vấn thông tin tài khoản trong SQL Server.
5. Backend kiểm tra mật khẩu đã băm và trạng thái tài khoản.
6. Backend cấp JWT Token nếu đăng nhập thành công.
7. SessionManager lưu JWT Token và vai trò người dùng.
8. Người dùng thực hiện các chức năng quản lý trên WinForms.
9. WinForms gửi HTTP Request kèm Bearer Token đến Web API.
10. Backend xác thực Token và kiểm tra quyền truy cập.
11. Entity Framework Core thực hiện truy vấn SQL Server.
12. Backend trả kết quả dưới dạng JSON.
13. WinForms tiếp nhận và hiển thị dữ liệu cho người dùng.

---

## 🛠️ 3. Công nghệ và Công cụ Sử dụng

| Công nghệ | Mô tả |
|---|---|
| C# | Ngôn ngữ lập trình chính |
| .NET 8.0 | Nền tảng phát triển ứng dụng |
| ASP.NET Core Web API | Xây dựng Backend RESTful API |
| Windows Forms | Xây dựng giao diện người dùng |
| SQL Server Express | Hệ quản trị cơ sở dữ liệu |
| Entity Framework Core | Ánh xạ đối tượng và cơ sở dữ liệu |
| Code-First | Xây dựng cơ sở dữ liệu từ Model |
| EF Core Migrations | Quản lý phiên bản cơ sở dữ liệu |
| LINQ | Truy vấn và xử lý dữ liệu |
| JWT Authentication | Xác thực người dùng |
| Authorization | Phân quyền người dùng |
| PasswordHasher | Băm và xác minh mật khẩu |
| HttpClient | Giao tiếp giữa WinForms và Web API |
| System.Net.Http.Json | Gửi và nhận dữ liệu JSON |
| DataGridView | Hiển thị danh sách dữ liệu |
| Swagger UI | Kiểm thử RESTful API |
| SQL Server Management Studio | Quản trị cơ sở dữ liệu |
| Visual Studio 2022 | Môi trường phát triển |
| Git và GitHub | Quản lý phiên bản mã nguồn |

### Các thư viện NuGet sử dụng

| Thư viện | Phiên bản |
|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.28 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.28 |
| Microsoft.EntityFrameworkCore.Design | 8.0.28 |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.28 |
| System.IdentityModel.Tokens.Jwt | 8.25.0 |
| Swashbuckle.AspNetCore | 6.6.2 |

---

## 🗄️ 4. Thiết kế Cơ sở dữ liệu

- **Database:** DaLatFarmDbV2.
- **Database Server:** localhost\SQLEXPRESS.
- **Hệ quản trị:** Microsoft SQL Server Express.
- **Phương pháp:** Entity Framework Core Code-First.
- **Số lượng bảng nghiệp vụ:** 6 bảng.

### 4.1. Bảng Categories – Quản lý nhóm hàng

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| CategoryId | INT | Khóa chính, tự động tăng |
| CategoryName | NVARCHAR | Tên nhóm hàng |
| Description | NVARCHAR | Mô tả nhóm hàng |

Dữ liệu mẫu gồm các nhóm hàng đặc trưng của siêu thị Đà Lạt Farm như:

- Rau ăn lá.
- Rau củ.
- Trái cây Đà Lạt.
- Nấm tươi.
- Rau gia vị.
- Các nhóm nông sản khác.

### 4.2. Bảng Products – Quản lý sản phẩm

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| ProductId | INT | Khóa chính, tự động tăng |
| Barcode | NVARCHAR(50) | Mã vạch sản phẩm |
| ProductName | NVARCHAR(150) | Tên sản phẩm |
| Price | DECIMAL(18,2) | Đơn giá bán |
| StockQuantity | INT | Số lượng tồn kho |
| CategoryId | INT | Khóa ngoại liên kết Categories |

Bảng Products lưu trữ thông tin sản phẩm, giá bán, mã vạch, số lượng tồn kho và nhóm hàng tương ứng.

### 4.3. Bảng Customers – Quản lý khách hàng

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| CustomerId | INT | Khóa chính, tự động tăng |
| CustomerName | NVARCHAR(100) | Họ tên khách hàng |
| PhoneNumber | VARCHAR(15) | Số điện thoại |
| Address | NVARCHAR(200) | Địa chỉ khách hàng |
| RewardPoints | INT | Điểm tích lũy, mặc định 0 |
| MembershipRank | NVARCHAR(50) | Hạng thành viên, mặc định Chuẩn |

Các hạng thành viên:

- Chuẩn.
- Bạc.
- Vàng.
- Bạch Kim.

### Dữ liệu khách hàng mẫu theo yêu cầu Lab 3

| Mã KH | Họ tên | Số điện thoại | Điểm tích lũy | Hạng thành viên |
|---|---|---|---:|---|
| 1 | Nguyễn Văn A | 0901122334 | 150 | Vàng |
| 2 | Trần Thị B | 0918877665 | 50 | Bạc |
| 3 | Lê Văn C | 0983344556 | 10 | Chuẩn |

Ngoài 3 khách hàng mẫu theo yêu cầu bài thực hành, hệ thống được bổ sung dữ liệu khách hàng với địa chỉ gồm số nhà, tên đường, phường và thành phố.

### 4.4. Bảng Users – Quản lý tài khoản

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| UserId | INT | Khóa chính, tự động tăng |
| Username | NVARCHAR(50) | Tên đăng nhập |
| FullName | NVARCHAR(100) | Họ tên nhân viên |
| PasswordHash | NVARCHAR(255) | Mật khẩu đã băm |
| Role | NVARCHAR(20) | Vai trò tài khoản |
| IsActive | BIT | Trạng thái hoạt động |

Hệ thống hỗ trợ hai vai trò chính:

- Admin – Quản trị viên.
- Cashier – Nhân viên thu ngân.

Mật khẩu được băm bằng PasswordHasher trước khi lưu vào SQL Server.

### 4.5. Bảng Orders – Quản lý hóa đơn

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| OrderId | INT | Khóa chính, tự động tăng |
| CustomerId | INT | Khóa ngoại liên kết Customers |
| UserId | INT | Khóa ngoại liên kết Users |
| OrderDate | DATETIME2 | Ngày lập hóa đơn |
| TotalAmount | DECIMAL(18,2) | Tổng tiền hóa đơn |
| Status | NVARCHAR(50) | Trạng thái hóa đơn |

Các trạng thái hóa đơn:

- Đã thanh toán.
- Đã hủy.

### 4.6. Bảng OrderDetails – Quản lý chi tiết hóa đơn

| Tên trường | Kiểu dữ liệu | Mô tả |
|---|---|---|
| OrderDetailId | INT | Khóa chính, tự động tăng |
| OrderId | INT | Khóa ngoại liên kết Orders |
| ProductId | INT | Khóa ngoại liên kết Products |
| Quantity | INT | Số lượng sản phẩm |
| UnitPrice | DECIMAL(18,2) | Đơn giá tại thời điểm bán |
| SubTotal | DECIMAL(18,2) | Thành tiền |

Công thức tính thành tiền:

```text
SubTotal = Quantity × UnitPrice
```

Công thức tính tổng tiền hóa đơn:

```text
TotalAmount = Tổng SubTotal của các sản phẩm
```

### 4.7. Quan hệ giữa các bảng

| Bảng chính | Quan hệ | Bảng liên kết |
|---|---|---|
| Categories | 1 - N | Products |
| Customers | 1 - N | Orders |
| Users | 1 - N | Orders |
| Orders | 1 - N | OrderDetails |
| Products | 1 - N | OrderDetails |

### Sơ đồ quan hệ cơ sở dữ liệu

```mermaid
erDiagram
    Categories ||--o{ Products : contains
    Customers ||--o{ Orders : places
    Users ||--o{ Orders : creates
    Orders ||--o{ OrderDetails : contains
    Products ||--o{ OrderDetails : includes
```

### 4.8. Ràng buộc dữ liệu

- Mã vạch sản phẩm không được trùng.
- Số điện thoại khách hàng không được trùng.
- Tên đăng nhập không được trùng.
- Điểm tích lũy không được âm.
- Số lượng sản phẩm mua phải lớn hơn 0.
- Không cho phép bán vượt quá số lượng tồn kho.
- Không cho phép xóa nhóm hàng đang chứa sản phẩm.
- Không cho phép xóa khách hàng đã có hóa đơn.

### 4.9. Entity Framework Core Migrations

Hệ thống sử dụng các Migration sau để quản lý cấu trúc cơ sở dữ liệu.

| STT | Migration | Chức năng |
|---|---|---|
| 1 | InitialCreateDatabase | Khởi tạo bảng Categories và Products |
| 2 | AddCustomersTable | Bổ sung bảng Customers |
| 3 | ExpandSixTables | Mở rộng hệ thống thành 6 bảng nghiệp vụ |
| 4 | UpdateProductStock | Cập nhật dữ liệu tồn kho sản phẩm mẫu |

Bảng `__EFMigrationsHistory` được Entity Framework Core tự động tạo để quản lý lịch sử Migration.

---

## ⚙️ 5. Các chức năng đã hoàn thành

### 5.1. Đăng nhập và bảo mật JWT

- Đăng nhập bằng tài khoản lưu trong SQL Server.
- Kiểm tra tên đăng nhập và mật khẩu.
- Kiểm tra trạng thái hoạt động của tài khoản.
- Băm mật khẩu bằng PasswordHasher.
- Sinh JWT Token sau khi đăng nhập thành công.
- Lưu thông tin phiên đăng nhập bằng SessionManager.
- Kiểm tra thời hạn JWT Token.
- Phân quyền Admin và Cashier.
- Lấy thông tin tài khoản đang đăng nhập.

Các Form quản lý gửi JWT Token thông qua HTTP Header.

```http
Authorization: Bearer <JWT_TOKEN>
```

### 5.2. Quản lý nhóm hàng (Categories)

- Hiển thị danh sách nhóm hàng.
- Xem thông tin nhóm hàng theo ID.
- Thêm nhóm hàng.
- Cập nhật nhóm hàng.
- Xóa nhóm hàng.
- Tìm kiếm nhóm hàng theo tên.
- Kiểm tra tên nhóm hàng trùng lặp.
- Ngăn chặn xóa nhóm hàng đang có sản phẩm.
- Đồng bộ dữ liệu với SQL Server.

### 5.3. Quản lý khách hàng (Customers)

- Hiển thị danh sách khách hàng.
- Xem thông tin khách hàng theo ID.
- Thêm khách hàng.
- Cập nhật thông tin khách hàng.
- Xóa khách hàng theo quyền Admin.
- Tìm kiếm theo tên hoặc số điện thoại.
- Quản lý điểm tích lũy.
- Quản lý hạng thành viên.
- Kiểm tra định dạng số điện thoại.
- Kiểm tra số điện thoại trùng lặp.
- Ngăn chặn xóa khách hàng đã có hóa đơn.

### 5.4. Quản lý sản phẩm (Products)

- Hiển thị danh sách sản phẩm.
- Xem thông tin sản phẩm theo ID.
- Thêm sản phẩm.
- Cập nhật sản phẩm.
- Xóa sản phẩm.
- Tìm kiếm sản phẩm.
- Lọc sản phẩm theo nhóm hàng.
- Quản lý mã vạch.
- Quản lý giá bán.
- Quản lý số lượng tồn kho.
- Kiểm tra sản phẩm sắp hết hàng.
- Kiểm tra sản phẩm đã hết hàng.

### 5.5. Quản lý tài khoản nhân viên (Users)

- Hiển thị danh sách tài khoản.
- Xem thông tin tài khoản.
- Thêm tài khoản nhân viên.
- Cập nhật thông tin tài khoản.
- Xóa tài khoản theo điều kiện nghiệp vụ.
- Tìm kiếm tài khoản.
- Khóa tài khoản.
- Mở khóa tài khoản.
- Đặt lại mật khẩu.
- Thay đổi mật khẩu.
- Phân quyền Admin và Cashier.

### 5.6. Bán hàng tại quầy (POS)

- Lựa chọn khách hàng.
- Tìm kiếm và lựa chọn sản phẩm.
- Nhập số lượng sản phẩm.
- Thêm sản phẩm vào giỏ hàng.
- Cập nhật số lượng sản phẩm.
- Xóa sản phẩm khỏi giỏ hàng.
- Tính thành tiền từng sản phẩm.
- Tính tổng tiền hóa đơn.
- Kiểm tra số lượng tồn kho.
- Nhập số tiền khách đưa.
- Tính tiền thừa trả khách.
- Thực hiện thanh toán.
- Tạo hóa đơn và chi tiết hóa đơn.
- Tự động cập nhật số lượng tồn kho.

### 5.7. Quản lý hóa đơn (Orders)

- Hiển thị danh sách hóa đơn.
- Xem thông tin hóa đơn theo ID.
- Xem chi tiết sản phẩm trong hóa đơn.
- Tìm kiếm hóa đơn.
- Lọc hóa đơn theo khách hàng.
- Lọc hóa đơn theo nhân viên.
- Lọc hóa đơn theo khoảng thời gian.
- Quản lý trạng thái hóa đơn.
- Hủy hóa đơn theo quyền Admin.
- Hoàn lại số lượng tồn kho khi hủy hóa đơn.
- Ngăn chặn hủy hóa đơn nhiều lần.

### 5.8. Thống kê doanh thu (Statistics)

- Thống kê tổng số hóa đơn.
- Thống kê số hóa đơn đã thanh toán.
- Thống kê số hóa đơn đã hủy.
- Thống kê tổng doanh thu.
- Thống kê doanh thu hôm nay.
- Thống kê số hóa đơn hôm nay.
- Thống kê tổng số sản phẩm đã bán.
- Làm mới dữ liệu thống kê.
- Hiển thị thời gian cập nhật dữ liệu gần nhất.
- Giới hạn quyền truy cập dành cho Admin.

Doanh thu được tính dựa trên các hóa đơn đã thanh toán và loại trừ các hóa đơn đã hủy.

### 5.9. Tích hợp Entity Framework Core

- Kết nối SQL Server thông qua Connection String.
- Xây dựng SupermarketDbContext.
- Khai báo các DbSet tương ứng với 6 bảng.
- Cấu hình khóa chính và khóa ngoại.
- Cấu hình quan hệ giữa các bảng.
- Sử dụng Data Annotations.
- Sử dụng Fluent API.
- Sử dụng EF Core Code-First và Migrations.
- Khởi tạo dữ liệu mẫu bằng HasData().
- Truy vấn dữ liệu bằng LINQ.
- Sử dụng async/await để xử lý bất đồng bộ.
- Sử dụng AsNoTracking() cho các truy vấn chỉ đọc.
- Lưu thay đổi bằng SaveChangesAsync().

### 5.10. Quản lý giao dịch (Transaction)

Hệ thống sử dụng Transaction để đảm bảo tính nhất quán dữ liệu trong quá trình thanh toán và hủy hóa đơn.

**Khi thanh toán:**

1. Kiểm tra thông tin khách hàng.
2. Kiểm tra thông tin sản phẩm.
3. Kiểm tra số lượng tồn kho.
4. Lấy đơn giá sản phẩm từ cơ sở dữ liệu.
5. Tính tổng tiền.
6. Tạo hóa đơn.
7. Tạo chi tiết hóa đơn.
8. Trừ số lượng tồn kho.
9. Hoàn tất giao dịch.

**Khi hủy hóa đơn:**

1. Kiểm tra quyền Admin.
2. Kiểm tra hóa đơn tồn tại.
3. Kiểm tra trạng thái hóa đơn.
4. Hoàn lại số lượng tồn kho.
5. Cập nhật trạng thái thành Đã hủy.
6. Hoàn tất giao dịch.

Nếu xảy ra lỗi trong quá trình xử lý giao dịch, các thay đổi chưa được xác nhận sẽ được hoàn tác để đảm bảo tính toàn vẹn dữ liệu.

---

## 🔐 6. Phân quyền Người dùng

Hệ thống được phân chia thành hai vai trò chính là Admin và Cashier.

| Chức năng | Admin | Cashier |
|---|:---:|:---:|
| Đăng nhập hệ thống | ✅ | ✅ |
| Xem thông tin cá nhân | ✅ | ✅ |
| Quản lý nhóm hàng | ✅ | ✅ |
| Xem danh sách khách hàng | ✅ | ✅ |
| Thêm khách hàng | ✅ | ✅ |
| Cập nhật khách hàng | ✅ | ✅ |
| Tìm kiếm khách hàng | ✅ | ✅ |
| Xóa khách hàng | ✅ | ❌ |
| Xem danh sách sản phẩm | ✅ | ✅ |
| Tìm kiếm sản phẩm | ✅ | ✅ |
| Kiểm tra tồn kho | ✅ | ✅ |
| Thêm sản phẩm | ✅ | ❌ |
| Cập nhật sản phẩm | ✅ | ❌ |
| Xóa sản phẩm | ✅ | ❌ |
| Quản lý tài khoản nhân viên | ✅ | ❌ |
| Khóa và mở khóa tài khoản | ✅ | ❌ |
| Đặt lại mật khẩu nhân viên | ✅ | ❌ |
| Thay đổi mật khẩu cá nhân | ✅ | ✅ |
| Bán hàng tại quầy POS | ✅ | ✅ |
| Tạo hóa đơn | ✅ | ✅ |
| Xem danh sách hóa đơn | ✅ | ✅ |
| Xem chi tiết hóa đơn | ✅ | ✅ |
| Tìm kiếm hóa đơn | ✅ | ✅ |
| Lọc hóa đơn theo nhân viên | ✅ | ❌ |
| Hủy hóa đơn | ✅ | ❌ |
| Thống kê doanh thu | ✅ | ❌ |

**Lưu ý:** Quyền truy cập được kiểm tra tại Backend thông qua JWT Authentication và Authorization. Việc ẩn hoặc vô hiệu hóa các nút trên WinForms là lớp kiểm soát giao diện bổ sung.

### Tài khoản kiểm thử

| Tên đăng nhập | Mật khẩu mẫu | Vai trò |
|---|---|---|
| admin | 123456 | Admin |
| cashier | 123456 | Cashier |
| cashier03 | 123456 | Cashier |
| cashier04 | 123456 | Cashier |
| cashier05 | 123456 | Cashier |
| cashier06 | 123456 | Cashier |
| cashier07 | 123456 | Cashier |
| cashier08 | 123456 | Cashier |
| cashier09 | 123456 | Cashier |
| cashier10 | 123456 | Cashier |
| cashier11 | 123456 | Cashier |
| cashier12 | 123456 | Cashier |
| cashier13 | 123456 | Cashier |
| cashier14 | 123456 | Cashier |
| cashier15 | 123456 | Cashier |

Mật khẩu mẫu chỉ sử dụng trong môi trường thực hành Development. Mật khẩu được băm trước khi lưu vào SQL Server.

---

## 🌐 7. Danh sách RESTful API

### 7.1. Authentication API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| POST | `/api/Auth/login` | Đăng nhập và cấp JWT Token |
| GET | `/api/Auth/profile` | Lấy thông tin tài khoản hiện tại |

### 7.2. Categories API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/Categories` | Lấy danh sách nhóm hàng |
| GET | `/api/Categories/{id}` | Lấy nhóm hàng theo ID |
| GET | `/api/Categories/search?keyword=` | Tìm kiếm nhóm hàng |
| POST | `/api/Categories` | Thêm nhóm hàng |
| PUT | `/api/Categories/{id}` | Cập nhật nhóm hàng |
| DELETE | `/api/Categories/{id}` | Xóa nhóm hàng |
| GET | `/api/Categories/admin-dashboard` | Kiểm tra quyền Admin |
| GET | `/api/Categories/staff-pos` | Kiểm tra quyền nhân viên |

### 7.3. Customers API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/Customers` | Lấy danh sách khách hàng |
| GET | `/api/Customers/{id}` | Lấy khách hàng theo ID |
| GET | `/api/Customers/search?keyword=` | Tìm theo tên hoặc số điện thoại |
| POST | `/api/Customers` | Thêm khách hàng |
| PUT | `/api/Customers/{id}` | Cập nhật khách hàng |
| DELETE | `/api/Customers/{id}` | Xóa khách hàng |

### 7.4. Products API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/Products` | Lấy danh sách sản phẩm |
| GET | `/api/Products/{id}` | Lấy sản phẩm theo ID |
| GET | `/api/Products/search?keyword=` | Tìm kiếm sản phẩm |
| GET | `/api/Products/category/{categoryId}` | Lọc theo nhóm hàng |
| POST | `/api/Products` | Thêm sản phẩm |
| PUT | `/api/Products/{id}` | Cập nhật sản phẩm |
| DELETE | `/api/Products/{id}` | Xóa sản phẩm |
| GET | `/api/Products/out-of-stock` | Danh sách sản phẩm hết hàng |
| GET | `/api/Products/low-stock?threshold=10` | Danh sách sản phẩm sắp hết hàng |

### 7.5. Users API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/Users` | Lấy danh sách tài khoản |
| GET | `/api/Users/{id}` | Lấy tài khoản theo ID |
| GET | `/api/Users/search?keyword=` | Tìm kiếm tài khoản |
| POST | `/api/Users` | Thêm tài khoản |
| PUT | `/api/Users/{id}` | Cập nhật tài khoản |
| DELETE | `/api/Users/{id}` | Xóa tài khoản |
| PATCH | `/api/Users/{id}/lock` | Khóa tài khoản |
| PATCH | `/api/Users/{id}/unlock` | Mở khóa tài khoản |
| PUT | `/api/Users/{id}/reset-password` | Đặt lại mật khẩu |
| PUT | `/api/Users/change-password` | Thay đổi mật khẩu cá nhân |

### 7.6. Orders API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/Orders` | Lấy danh sách hóa đơn |
| GET | `/api/Orders/{id}` | Lấy hóa đơn theo ID |
| GET | `/api/Orders/{id}/details` | Xem chi tiết hóa đơn |
| GET | `/api/Orders/search?keyword=` | Tìm kiếm hóa đơn |
| GET | `/api/Orders/customer/{customerId}` | Lọc theo khách hàng |
| GET | `/api/Orders/user/{userId}` | Lọc theo nhân viên |
| GET | `/api/Orders/filter-date` | Lọc theo khoảng thời gian |
| POST | `/api/Orders` | Tạo hóa đơn bán hàng |
| PATCH | `/api/Orders/{id}/cancel` | Hủy hóa đơn và hoàn tồn kho |
| GET | `/api/Orders/statistics` | Thống kê doanh thu |

---

## 📂 8. Cấu trúc Solution

```text
Mini-SuperMarket-TuGiaThinh/
│
├── MiniSupermarket.API/
│   │
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   ├── ProductsController.cs
│   │   ├── UsersController.cs
│   │   └── OrdersController.cs
│   │
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── Customer.cs
│   │   ├── Product.cs
│   │   ├── User.cs
│   │   ├── Order.cs
│   │   └── OrderDetail.cs
│   │
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   │
│   ├── Migrations/
│   │   ├── 20261212075028_InitialCreateDatabase.cs
│   │   ├── 20261212080301_AddCustomersTable.cs
│   │   ├── 20261212091951_ExpandSixTables.cs
│   │   ├── 20261218011137_UpdateProductStock.cs
│   │   └── SupermarketDbContextModelSnapshot.cs
│   │
│   ├── Properties/
│   │   └── launchSettings.json
│   │
│   ├── appsettings.json
│   ├── Program.cs
│   └── MiniSupermarket.API.csproj
│
├── MiniSupermarket.WinForms/
│   │
│   ├── FormLogin.cs
│   ├── FormCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   ├── FormProductManagement.cs
│   ├── FormUserManagement.cs
│   ├── FormPOS.cs
│   ├── FormOrderManagement.cs
│   ├── FormStatistics.cs
│   ├── ApiClientService.cs
│   ├── SessionManager.cs
│   ├── Program.cs
│   └── MiniSupermarket.WinForms.csproj
│
├── Mini-SuperMarket-TuGiaThinh.sln
├── .gitignore
└── README.md
```

---

## 🚀 9. Hướng dẫn Cài đặt và Khởi chạy

### 9.1. Yêu cầu môi trường

- Windows 10 hoặc Windows 11.
- Visual Studio 2022.
- .NET 8.0 SDK.
- SQL Server Express.
- SQL Server Management Studio (SSMS).
- ASP.NET and web development.
- .NET desktop development.

### 9.2. Tải mã nguồn từ GitHub

```bash
git clone -b Buoi-3 https://github.com/tugiathinh9999-byte/Mini-SuperMarket-TuGiaThinh.git
```

Di chuyển vào thư mục dự án.

```bash
cd Mini-SuperMarket-TuGiaThinh
```

Khôi phục các thư viện NuGet.

```bash
dotnet restore
```

### 9.3. Cấu hình kết nối SQL Server

Mở tệp:

```text
MiniSupermarket.API/appsettings.json
```

Kiểm tra phần ConnectionStrings và giữ nguyên các cấu hình khác.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DaLatFarmDbV2;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Thông tin kết nối:

| Thuộc tính | Giá trị |
|---|---|
| Server | localhost\SQLEXPRESS |
| Database | DaLatFarmDbV2 |
| Authentication | Windows Authentication |
| TrustServerCertificate | True |

Nếu sử dụng SQL Server Instance khác, cần cập nhật chuỗi kết nối và điều kiện kiểm tra cơ sở dữ liệu thực hành trong Program.cs.

Khóa bí mật JWT được đọc từ cấu hình `JwtSettings:Secret`. Nên sử dụng User Secrets hoặc biến môi trường để quản lý khóa bí mật khi triển khai và không công khai khóa thật lên GitHub.

### 9.4. Khởi tạo cơ sở dữ liệu

Mở Visual Studio và mở tệp Solution.

```text
Mini-SuperMarket-TuGiaThinh.sln
```

Chọn:

**Tools → NuGet Package Manager → Package Manager Console**

Thực hiện lệnh cập nhật cơ sở dữ liệu.

```powershell
Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
```

Kiểm tra danh sách Migration.

```powershell
Get-Migration -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
```

Kết quả mong đợi:

| Migration | Applied |
|---|:---:|
| InitialCreateDatabase | True |
| AddCustomersTable | True |
| ExpandSixTables | True |
| UpdateProductStock | True |

Entity Framework Core sẽ áp dụng các Migration có sẵn và tạo cơ sở dữ liệu DaLatFarmDbV2 nếu chưa tồn tại.

Không cần tạo lại các Migration đã có trong mã nguồn.

### 9.5. Khởi chạy Backend và Frontend bằng Visual Studio

1. Mở tệp Solution bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution.
3. Chọn Properties.
4. Chọn Startup Project.
5. Chọn Multiple startup projects.
6. Thiết lập Action của hai project thành Start.
   - MiniSupermarket.API → Start.
   - MiniSupermarket.WinForms → Start.
7. Chọn Apply và OK.
8. Nhấn F5 để khởi chạy hệ thống.
9. Chờ Web API khởi động hoàn tất trước khi đăng nhập.

### 9.6. Khởi chạy bằng Command Prompt

Mở CMD tại thư mục chứa Solution.

**Khởi chạy Web API**

```cmd
dotnet run --project MiniSupermarket.API --launch-profile https
```

Giữ cửa sổ CMD đang chạy Backend.

**Khởi chạy WinForms**

Mở cửa sổ CMD thứ hai tại thư mục chứa Solution.

```cmd
dotnet run --project MiniSupermarket.WinForms
```

### 9.7. Thông tin kết nối API

| Dịch vụ | Đường dẫn |
|---|---|
| HTTPS | https://localhost:7267 |
| HTTP | http://localhost:5216 |
| Swagger UI | https://localhost:7267/swagger/index.html |
| API Base URL | https://localhost:7267/api/ |

WinForms sử dụng HTTPS cổng 7267 để giao tiếp với Backend.

### 9.8. Khởi tạo mật khẩu tài khoản mẫu

Khi chạy Web API trong môi trường Development, hệ thống kiểm tra các tài khoản mẫu chưa có mật khẩu trong cơ sở dữ liệu thực hành.

Hệ thống thực hiện:

1. Kết nối SQL Server.
2. Kiểm tra cơ sở dữ liệu DaLatFarmDbV2 trên localhost\SQLEXPRESS.
3. Tìm các tài khoản mẫu chưa có mật khẩu.
4. Băm mật khẩu mẫu bằng PasswordHasher.
5. Lưu giá trị PasswordHash vào SQL Server.

Mật khẩu mặc định của tài khoản mẫu là `123456`.

---

## 🧪 10. Kiểm thử Hệ thống

### 10.1. Kiểm thử đăng nhập trên Swagger

Truy cập:

https://localhost:7267/swagger/index.html

Chọn API:

```http
POST /api/Auth/login
```

Nhập thông tin tài khoản.

```json
{
  "username": "admin",
  "password": "123456"
}
```

Nhấn Execute để nhận JWT Token.

Sau đó:

1. Sao chép giá trị Token.
2. Nhấn nút Authorize.
3. Dán JWT Token vào ô nhập.
4. Nhấn Authorize.
5. Nhấn Close.
6. Thực hiện kiểm thử các API được bảo vệ.

### 10.2. Kiểm thử xác thực và phân quyền

| STT | Nội dung kiểm thử | Kết quả mong đợi |
|---|---|---|
| 1 | Đăng nhập đúng tài khoản | 200 OK |
| 2 | Đăng nhập sai mật khẩu | 401 Unauthorized |
| 3 | Truy cập API được bảo vệ khi chưa có Token | 401 Unauthorized |
| 4 | Truy cập bằng Token hết hạn | 401 Unauthorized |
| 5 | Cashier xóa khách hàng | 403 Forbidden |
| 6 | Cashier quản lý tài khoản nhân viên | 403 Forbidden |
| 7 | Cashier hủy hóa đơn | 403 Forbidden |
| 8 | Cashier xem thống kê doanh thu | 403 Forbidden |
| 9 | Admin xem thống kê doanh thu | 200 OK |

### 10.3. Kiểm thử quản lý nhóm hàng

- Lấy danh sách nhóm hàng.
- Thêm nhóm hàng mới.
- Cập nhật thông tin nhóm hàng.
- Tìm kiếm nhóm hàng theo tên.
- Kiểm tra thêm trùng tên nhóm hàng.
- Xóa nhóm hàng chưa có sản phẩm.
- Kiểm tra trường hợp xóa nhóm hàng đang chứa sản phẩm.
- Đối chiếu dữ liệu với SQL Server.

### 10.4. Kiểm thử quản lý khách hàng

- Lấy danh sách khách hàng.
- Thêm khách hàng mới.
- Cập nhật thông tin khách hàng.
- Tìm kiếm khách hàng theo tên.
- Tìm kiếm khách hàng theo số điện thoại.
- Kiểm tra số điện thoại trùng lặp.
- Kiểm tra hạng thành viên.
- Xóa khách hàng chưa có hóa đơn bằng tài khoản Admin.
- Kiểm tra quyền xóa bằng tài khoản Cashier.
- Đối chiếu dữ liệu với SQL Server.

### 10.5. Kiểm thử quản lý sản phẩm

- Thêm sản phẩm mới.
- Cập nhật giá bán.
- Cập nhật số lượng tồn kho.
- Kiểm tra mã vạch trùng lặp.
- Tìm kiếm sản phẩm.
- Lọc sản phẩm theo nhóm hàng.
- Kiểm tra sản phẩm hết hàng.
- Kiểm tra sản phẩm sắp hết hàng.

### 10.6. Kiểm thử bán hàng POS

1. Đăng nhập bằng tài khoản Admin hoặc Cashier.
2. Mở giao diện bán hàng POS.
3. Chọn khách hàng.
4. Chọn sản phẩm.
5. Nhập số lượng sản phẩm.
6. Thêm sản phẩm vào giỏ hàng.
7. Kiểm tra tổng tiền.
8. Nhập số tiền khách đưa.
9. Thực hiện thanh toán.
10. Kiểm tra hóa đơn vừa tạo.
11. Kiểm tra số lượng tồn kho sau khi thanh toán.
12. Kiểm tra doanh thu sau khi bán hàng.

### 10.7. Kiểm thử hủy hóa đơn

1. Đăng nhập bằng tài khoản Admin.
2. Mở giao diện quản lý hóa đơn.
3. Chọn hóa đơn thử nghiệm đã thanh toán.
4. Thực hiện hủy hóa đơn.
5. Kiểm tra trạng thái Đã hủy.
6. Kiểm tra số lượng tồn kho được hoàn lại.
7. Kiểm tra doanh thu sau khi hủy.
8. Thử hủy lại hóa đơn để kiểm tra xử lý trùng lặp.

### 10.8. Kiểm thử trên SQL Server

Mở SQL Server Management Studio và thực hiện các câu lệnh sau.

```sql
USE DaLatFarmDbV2;
GO

-- Kiểm tra danh sách nhóm hàng
SELECT * FROM Categories
ORDER BY CategoryId;

-- Kiểm tra danh sách sản phẩm
SELECT * FROM Products
ORDER BY ProductId;

-- Kiểm tra danh sách khách hàng
SELECT * FROM Customers
ORDER BY CustomerId;

-- Kiểm tra danh sách tài khoản
SELECT
    UserId,
    Username,
    FullName,
    Role,
    IsActive,
    CASE
        WHEN PasswordHash IS NULL OR PasswordHash = ''
            THEN N'Chưa có mật khẩu'
        ELSE N'Đã có mật khẩu'
    END AS [Trạng thái mật khẩu]
FROM Users
ORDER BY UserId;

-- Kiểm tra danh sách hóa đơn
SELECT * FROM Orders
ORDER BY OrderId DESC;

-- Kiểm tra chi tiết hóa đơn
SELECT * FROM OrderDetails
ORDER BY OrderDetailId DESC;

-- Kiểm tra lịch sử Migration
SELECT * FROM __EFMigrationsHistory;
```

### 10.9. Kiểm tra tính bền vững của dữ liệu

1. Thêm nhóm hàng và khách hàng mới trên WinForms.
2. Kiểm tra dữ liệu trong SQL Server.
3. Đóng ứng dụng WinForms.
4. Tắt Web API.
5. Khởi động lại Web API và WinForms.
6. Kiểm tra dữ liệu đã thêm trước đó.
7. Thực hiện cập nhật hoặc xóa dữ liệu thử nghiệm.
8. Đối chiếu kết quả với SQL Server.

Kết quả mong đợi là dữ liệu vẫn được lưu trữ đầy đủ sau khi khởi động lại hệ thống.

### 10.10. Kết quả kiểm thử thống kê doanh thu thực tế

Kết quả ghi nhận trong lần kiểm thử bán hàng ngày 18/12/2026 với 2 sản phẩm có tổng giá trị 50.000 đồng.

| Chỉ tiêu | Trước khi bán | Sau khi bán | Kết quả |
|---|---:|---:|:---:|
| Tổng hóa đơn | 16 | 17 | ✅ |
| Hóa đơn đã thanh toán | 15 | 16 | ✅ |
| Hóa đơn đã hủy | 1 | 1 | ✅ |
| Tổng doanh thu | 2.201.000 đ | 2.251.000 đ | ✅ |
| Doanh thu hôm nay | 0 đ | 50.000 đ | ✅ |
| Hóa đơn hôm nay | 0 | 1 | ✅ |
| Tổng sản phẩm đã bán | 45 | 47 | ✅ |

Các chỉ số thống kê được cập nhật phù hợp với giao dịch bán hàng đã thực hiện.

---

## ✅ 11. Kết quả đạt được

- Xây dựng thành công mô hình ứng dụng Client - Server.
- Tích hợp SQL Server với ASP.NET Core Web API.
- Triển khai Entity Framework Core Code-First.
- Xây dựng cơ sở dữ liệu gồm 6 bảng nghiệp vụ.
- Thiết lập khóa chính, khóa ngoại và quan hệ giữa các bảng.
- Khởi tạo dữ liệu mẫu bằng HasData().
- Quản lý cấu trúc cơ sở dữ liệu bằng Migrations.
- Chuyển đổi dữ liệu In-Memory sang SQL Server.
- Xây dựng chức năng CRUD nhóm hàng và khách hàng.
- Xây dựng chức năng quản lý sản phẩm.
- Xây dựng chức năng quản lý tài khoản nhân viên.
- Tích hợp JWT Authentication và Authorization.
- Băm mật khẩu bằng PasswordHasher.
- Phân quyền Admin và Cashier.
- Xây dựng chức năng bán hàng tại quầy POS.
- Xây dựng chức năng quản lý hóa đơn và chi tiết hóa đơn.
- Xây dựng chức năng quản lý tồn kho.
- Sử dụng Transaction trong nghiệp vụ bán hàng.
- Xây dựng chức năng thống kê doanh thu.
- Kết nối WinForms với Web API thông qua HttpClient.
- Hiển thị dữ liệu thông qua DataGridView.
- Xây dựng giao diện phù hợp với đề tài Siêu thị Mini Rau sạch Đà Lạt Farm.

---

## 📌 12. Định hướng Phát triển

Trong các giai đoạn tiếp theo, hệ thống có thể được mở rộng với các chức năng sau:

- Quản lý nhà cung cấp.
- Quản lý phiếu nhập hàng.
- Quản lý chi tiết phiếu nhập hàng.
- Quản lý sản phẩm theo từng lô hàng.
- Quản lý ngày sản xuất và hạn sử dụng.
- Cảnh báo rau củ và sản phẩm sắp hết hạn.
- Quản lý sản phẩm hư hỏng và hao hụt.
- Quản lý xuất xứ nông sản.
- Quản lý chương trình khuyến mãi.
- Tự động tích điểm khách hàng sau khi thanh toán.
- Tự động nâng hạng thành viên.
- Tích hợp máy quét mã vạch.
- In hóa đơn bán hàng.
- Xuất báo cáo Excel và PDF.
- Thống kê doanh thu bằng biểu đồ.
- Thống kê sản phẩm bán chạy.
- Thống kê doanh thu theo ngày, tháng và năm.
- Sao lưu và phục hồi cơ sở dữ liệu.
- Nâng cấp giao diện Dashboard quản trị.
- Tăng cường bảo mật và quản lý phiên đăng nhập.

---

## 👨‍💻 13. Tác giả

- **Họ tên sinh viên:** Từ Gia Thịnh.
- **Mã sinh viên:** 2124110231.
- **Lớp học phần:** CCQ2411G.
- **Trường:** Cao đẳng Công Thương TP.HCM.
- **Môn học:** Lập trình Ứng dụng .NET Core.
- **Mã môn học:** 229162.
- **Bài thực hành:** Lab 3.
- **Đề tài:** Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API – Siêu thị Mini Rau sạch Đà Lạt Farm.