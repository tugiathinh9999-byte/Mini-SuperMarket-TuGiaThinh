# Đà Lạt Farm · Siêu thị mini rau sạch

**Lab 5 · ADO.NET, Stored Procedure và giao dịch tại quầy**

**[Hướng dẫn thực hành Lab 5](#10-thực-hành-lab-5)**

**Đề tài** — Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API – Siêu thị Mini Rau sạch Đà Lạt Farm.

| Sinh viên | Mã sinh viên | Lớp học phần | Môn học | Trường |
|---|---|---|---|---|
| Từ Gia Thịnh | 2124110231 | CCQ2411G | Lập trình Ứng dụng .NET Core (229162) | Cao đẳng Công Thương TP.HCM |

Ứng dụng Windows hỗ trợ thu ngân bán hàng, thủ kho quản lý danh mục và quản trị viên theo dõi doanh thu, quản lý tài khoản. Sau khi đăng nhập, mỗi nhân viên thấy các chức năng được cấp quyền trong cùng một cửa sổ.

[Kiến trúc](#1-kiến-trúc) · [Phân quyền](#2-phân-quyền) · [Màn hình nghiệp vụ](#3-màn-hình-nghiệp-vụ) · [Cài đặt](#4-cài-đặt-và-khởi-chạy) · [Tài khoản mẫu](#5-tài-khoản-mẫu) · [API](#6-danh-sách-api) · [Mã nguồn](#7-cấu-trúc-mã-nguồn) · [Kiểm thử](#8-kiểm-thử) · [Đánh giá](#9-kết-quả-và-checklist-lab-4)

## 1. Kiến trúc

### Từ Lab 1 đến Lab 5

| Buổi | Nội dung kế thừa và phát triển |
|---|---|
| Lab 1 | Xây dựng REST API với dữ liệu trong bộ nhớ. WinForms dùng `HttpClient` và JSON để tải danh sách, tìm kiếm, thêm, sửa và xóa trên `DataGridView`. |
| Lab 2 | Bổ sung đăng nhập, JWT Bearer, kiểm tra quyền Admin và Cashier, thử API được bảo vệ trong Swagger. |
| Lab 3 | Chuyển sang SQL Server với EF Core Code First và migrations. Mở rộng lên 6 bảng nghiệp vụ, lưu hóa đơn và quản lý tồn kho. |
| **Lab 4** | Tổ chức 6 màn hình chính và hai trang hóa đơn riêng của Cashier trong `FormMainShell`, bổ sung Warehouse, kiểm soát điều hướng theo vai trò, hoàn thiện thao tác tại quầy và báo cáo nhanh theo ngày. |
| **Lab 5** | Đọc dữ liệu bằng ADO.NET, báo cáo bằng thủ tục SQL và thanh toán, hoàn kho, tích điểm trong SqlTransaction. |

### Luồng ứng dụng

```mermaid
flowchart LR
    subgraph Client["WinForms · .NET 8 trên Windows"]
        Login["FormLogin"] -->|Đăng nhập thành công| Shell["FormMainShell"]
        Shell -->|Chọn chức năng| Child["Form con trong panelMainContent"]
        Shell -->|Đăng xuất và xóa phiên| Login
        Login --> Session["SessionManager"]
        Session -->|JWT và vai trò| Child
    end
    Login -->|POST /api/Auth/login| API["ASP.NET Core Web API"]
    Child <-->|HTTPS · JSON · Bearer token| API
    API <-->|EF Core 8 và ADO.NET| DB[("SQL Server Express")]
```

Solution gồm API, WinForms và Console `Lab05_Tiet1_AdoNet`. `MiniSupermarket.WinForms` hiển thị dữ liệu và thu nhận thao tác. `MiniSupermarket.API` xác thực, phân quyền, kiểm tra dữ liệu và truy cập SQL Server qua EF Core và ADO.NET. Bộ kiểm thử `tests/Lab4` chạy riêng.

### Cơ chế nhúng form

1. `Program.cs` của WinForms chạy `FormLogin`. Sau khi đăng nhập, `SessionManager` giữ JWT, họ tên và vai trò trong bộ nhớ. Form đăng nhập ẩn đi và mở Shell.
2. Shell tạo menu theo `Allowed(role, page)`. Sự kiện `Shown` mở màn hình mặc định của vai trò. Khi chuyển mục, `OpenChildForm` kiểm tra lại quyền và bỏ qua yêu cầu mở lại màn hình đang hoạt động.
3. `CloseChild` đóng form cũ. Nếu POS đang thanh toán hoặc nhân viên chọn giữ giỏ, thao tác đóng bị hủy. Shell chỉ chuyển tiếp sau khi form cũ đã được giải phóng.
4. Shell đặt `TopLevel = false`, `FormBorderStyle = None` và `Dock = Fill` cho form mới, thêm vào `panelMainContent`, cập nhật tiêu đề và đánh dấu mục đang chọn.
5. Khi xác nhận đăng xuất, ứng dụng xóa thông tin phiên bằng `SessionManager.Clear()` và quay về màn hình đăng nhập.

### Dữ liệu

```mermaid
erDiagram
    Categories ||--o{ Products : "phân nhóm"
    Customers ||--o{ Orders : "mua hàng"
    Users ||--o{ Orders : "lập hóa đơn"
    Orders ||--|{ OrderDetails : "gồm"
    Products ||--o{ OrderDetails : "được bán"
```

`Categories` và `Products` lưu nhóm hàng, mã vạch, giá bán và tồn kho. `Customers` lưu thông tin thành viên, hạng và điểm. `Users` lưu vai trò, trạng thái và mật khẩu đã băm. `Orders` lưu người bán, khách hàng, thời gian, tổng tiền và trạng thái. `OrderDetails` lưu sản phẩm, số lượng, đơn giá lúc bán và thành tiền.

## 2. Phân quyền

| Màn hình | Admin | Cashier | Warehouse |
|---|:---:|:---:|:---:|
| Bán hàng (POS) | Có | **Mặc định** | — |
| Nhóm hàng | **Mặc định** | — | Có |
| Sản phẩm | Có | — | **Mặc định** |
| Khách hàng | Có | Có¹ | — |
| Quản lý hóa đơn | — | Có | — |
| Quét mã vạch | — | Có | — |
| Báo cáo nhanh | Có | — | — |
| Tài khoản | Có | — | — |

**Mặc định** là màn hình tự mở sau đăng nhập. Dấu **—** nghĩa là không có quyền mở màn hình. Nút **Đăng xuất** nằm riêng ở cuối thanh bên cho cả ba vai trò.

¹ Cashier được xem, tìm, thêm và sửa khách hàng. Chỉ Admin được xóa khách hàng. POS cần đọc sản phẩm, mã vạch và nhóm hàng nên Cashier được gọi các API tra cứu tương ứng, dù hai trang quản lý hàng hóa bị ẩn.

- **Giao diện:** thanh bên chỉ hiện mục được phép. Trước khi mở form, Shell kiểm tra lại vai trò. `btnReports_Click` và thao tác tải báo cáo đều kiểm tra Admin.
- **Máy chủ:** API dùng `[Authorize]` và giới hạn vai trò trên controller hoặc action. JWT có thời hạn 2 giờ. Khi xác thực token, API kiểm tra tài khoản còn hoạt động và vai trò vẫn khớp với cơ sở dữ liệu.
- **Tài khoản:** `PasswordHasher<User>` băm và kiểm tra mật khẩu. API chặn vai trò không hợp lệ và bảo vệ tài khoản Admin hoạt động cuối cùng. Khi quyền thay đổi, người dùng cần đăng nhập lại.

## 3. Màn hình nghiệp vụ

### 3.1. Bán hàng tại quầy · `FormPOS`

Hai vùng co giãn theo tỷ lệ khoảng **55% danh sách sản phẩm / 45% giỏ hàng**. Tổng tiền, tiền khách đưa, tiền thừa và nút thanh toán nằm dưới giỏ.

| Thao tác | Cách sử dụng và kết quả |
|---|---|
| Tra cứu sản phẩm | Nhập tên hoặc mã vạch và bấm **Tìm kiếm**, hoặc chọn nhóm hàng rồi bấm **Lọc**. Có thể chọn số lượng và thêm vào giỏ hoặc nhấp đúp một sản phẩm. |
| Quét mã vạch | Tại ô tìm sản phẩm, nhập hoặc quét mã rồi nhấn **Enter**. POS gọi `GET /api/ado-products/barcode/{barcode}`. Mỗi lần thành công thêm 1 đơn vị, gộp dòng trùng, xóa ô và đặt lại con trỏ. Mã sai, hết hàng hoặc vượt tồn được thông báo. |
| Chọn thành viên | Nhập SĐT gồm 10 chữ số, bắt đầu bằng 0, rồi nhấn **Enter**. POS đối chiếu chính xác với danh sách khách từ API, hiển thị họ tên, hạng và điểm hiện có. Có thể chọn trực tiếp trong danh sách. |
| Khách vãng lai | Bấm **Khách vãng lai** hoặc xóa SĐT rồi nhấn **Enter**. POS gửi `customerId = 0`. API dùng chung bản ghi dành riêng có số `0000000000`, tạo trong giao dịch đầu tiên nếu cần. |
| Sửa giỏ | Dùng nút tăng, giảm, xóa dòng hoặc xóa giỏ. Giá trị tổng và tiền thừa được tính lại khi thay đổi số lượng hoặc số tiền khách đưa. |
| Thanh toán | Nhập tiền khách đưa, nhấn **F9** hoặc **THANH TOÁN (F9)** rồi xác nhận. POS kiểm tra giỏ, khách hàng, số lượng và tiền nhận, đồng thời chặn gửi lặp khi đang xử lý. |
| Xem trước và in | Sau khi hóa đơn đã lưu, chọn xem trước. Dùng biểu tượng máy in trong `PrintPreviewDialog` để in qua `PrintDocument`. Đóng cửa sổ xem trước không đồng nghĩa với đã in. |

**Khi ghi hóa đơn**, máy chủ xác định nhân viên từ JWT, kiểm tra lại giá và tồn kho, trừ tồn có điều kiện rồi lưu hóa đơn và chi tiết trong cùng giao dịch. Nếu tổng tiền khác `expectedTotal` do POS gửi, API từ chối giao dịch. Hãy tải lại giá và cập nhật giỏ trước khi thử lại. Sau khi thành công, POS dọn giỏ, xóa tiền và SĐT, trở về khách vãng lai và tải lại dữ liệu.

### 3.2. Nhóm hàng · `FormCategoryManagement`

Tìm theo tên, tải lại danh sách, thêm nhóm hoặc chọn dòng để sửa và xóa. Bảng hiển thị mã nhóm, tên và mô tả. Vùng nhập liệu mở ngay trong trang với nút **Lưu** và **Hủy**.

### 3.3. Sản phẩm · `FormProductManagement`

Quản lý mã vạch, tên sản phẩm, nhóm hàng, giá bán và số lượng tồn. Có thể tìm theo tên hoặc mã vạch, lọc nhóm, xem hàng sắp hết và hàng đã hết. Bốn thẻ được tính từ danh sách đầy đủ khi tải sản phẩm.

| Tổng sản phẩm | Còn hàng | Sắp hết hàng | Hết hàng |
|---|---|---|---|
| Số mặt hàng trong danh sách | Tồn trên 10 | Tồn từ 1 đến 10 | Tồn bằng 0 |

### 3.4. Khách hàng · `FormCustomerManagement`

Tìm theo tên hoặc SĐT, quản lý họ tên, điện thoại, địa chỉ, điểm tích lũy và hạng **Chuẩn, Bạc, Vàng, Bạch Kim**. Bảng phân biệt hạng bằng màu. POS liên kết hóa đơn với khách đã chọn và hiển thị điểm hiện có. Mỗi 10.000 ₫ trọn vẹn trên hóa đơn được cộng 1 điểm cho thành viên. Khách vãng lai không tích điểm.

### 3.5. Báo cáo nhanh · `FormQuickReport`

Chọn ngày và bấm **Xem báo cáo** hoặc **Tải lại**. API chỉ tính hóa đơn có trạng thái `Đã thanh toán` từ đầu ngày đã chọn đến trước đầu ngày kế tiếp.

| Chỉ số | Cách tính |
|---|---|
| Tổng doanh thu | Tổng `TotalAmount` của các hóa đơn hợp lệ |
| Tổng số hóa đơn | Số hóa đơn hợp lệ trong ngày |
| Sản phẩm bán chạy nhất | Nhóm chi tiết theo sản phẩm, cộng số lượng bán, chọn tổng cao nhất. Nếu bằng nhau, ưu tiên mã sản phẩm nhỏ hơn. |

Ngày trống hiển thị **0 ₫**, **0 hóa đơn** và **Chưa có giao dịch**. Giao diện dùng đúng ba giá trị `totalRevenue`, `totalOrders`, `bestSeller` do API trả về.

### 3.6. Tài khoản · `FormUserManagement`

Admin xem tổng tài khoản, số hoạt động và số đã khóa, tìm theo tên đăng nhập hoặc họ tên, lọc theo vai trò và trạng thái. Màn hình hỗ trợ tạo, sửa, xóa, phân quyền, khóa, mở khóa và đặt lại mật khẩu cho Cashier hoặc Warehouse. Khi tạo hoặc đặt lại mật khẩu, biểu mẫu yêu cầu **12–128 ký tự**. API kiểm tra trùng tên đăng nhập.

### 3.7. Quản lý hóa đơn · `FormOrderManagement`

Cashier xem danh sách hóa đơn mình đã lập, tìm theo số phiếu, tên khách hoặc SĐT, lọc theo ngày và chọn dòng để xem chi tiết. Khi phiếu rách mất mã, nhập số sau dấu # hoặc tìm theo ngày rồi đối chiếu mặt hàng và tổng tiền.

### 3.8. Quét mã vạch · `FormReceiptScanner`

Mở mục **Quét mã vạch** trên thanh bên Cashier. Quét mã Code 128 bằng máy quét USB ở chế độ bàn phím hoặc nhập đủ mã gồm `HD` và 10 chữ số. Nhấn **Enter** hoặc **Quét mã** để xem một phiếu. Chọn **Quét tiếp** để xóa kết quả. Mã được in ở đầu hóa đơn và lặp ở cuối nếu đủ chỗ.

**Phiếu bị rách:** nhập `HD` và đủ 10 vị trí, thay từng chữ số không đọc được bằng một dấu `?`. Ví dụ `HD00000000??` bị mất 2 số cuối, còn `HD??????0014` chỉ đọc được 4 số cuối. Cần ít nhất một chữ số. Bấm **Quét mã**, đối chiếu mã phiếu, khách hàng, ngày bán, tổng tiền và trạng thái rồi chọn dòng để xem chi tiết. Ngay cả khi chỉ có một kết quả, thu ngân vẫn cần chọn phiếu trước khi in lại. Nếu không xác định được vị trí các số, dùng **Quản lý hóa đơn**.

Cả hai trang chỉ cho phép tra cứu hóa đơn do thu ngân đang đăng nhập lập. Chọn **In lại hóa đơn** với phiếu đã thanh toán để xem trước bản in lại theo giá bán đã lưu. Không tạo đơn mới hoặc trừ tồn kho. Tiền khách đưa và tiền thừa không được lưu nên không xuất hiện trên bản in lại.

### Giao diện dùng chung

- Thanh bên xanh đậm `#153D32` rộng khoảng 226 px ở 96 DPI, logo lá, biểu tượng nét vẽ và mục đang chọn màu `#347B59`. Header trắng hiển thị chức năng, mô tả, chữ cái đại diện, họ tên và vai trò.
- Font Segoe UI, nút chính `#26734D`, bảng có tiêu đề xanh nhạt, dòng xen kẽ, giá tiền căn phải, màu trạng thái và nút thao tác trực tiếp trên dòng.
- `TableLayoutPanel`, `FlowLayoutPanel`, `Dock`, `Anchor` và vùng cuộn giúp bố cục thích ứng với cửa sổ. Bố cục mới được áp dụng khi chạy, nên bản xem trong Designer có thể khác giao diện thực tế.
- `RetailDialog` thống nhất hộp thoại xác nhận, cảnh báo và lỗi. Các màn hình dùng lại control và sự kiện nghiệp vụ hiện có.

## 4. Cài đặt và khởi chạy

### 4.1. Chuẩn bị môi trường

- Windows, .NET 8 SDK và Visual Studio 2022 có các workload **.NET desktop development** và **ASP.NET and web development** nếu chạy bằng Visual Studio.
- SQL Server Express với instance `SQLEXPRESS` đang chạy. Tài khoản Windows cần quyền tạo hoặc cập nhật database thực hành. Có thể dùng SSMS để kiểm tra.
- Git để tải mã nguồn. Các lệnh bên dưới dùng PowerShell 7, chạy từ thư mục chứa solution sau bước tải mã.

```powershell
git clone --branch Buoi-4 https://github.com/tugiathinh9999-byte/Mini-SuperMarket-TuGiaThinh.git
cd Mini-SuperMarket-TuGiaThinh
dotnet restore
dotnet build --no-restore
```

### 4.2. Cấu hình SQL Server và JWT

Kiểm tra `ConnectionStrings:DefaultConnection` trong [appsettings.json](MiniSupermarket.API/appsettings.json). Đoạn dưới chỉ minh họa phần kết nối, cần giữ các mục cấu hình khác.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DaLatFarmDbV2;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

API cần `JwtSettings:Secret`. Có thể cấu hình riêng trên máy bằng biến môi trường `JwtSettings__Secret`. Không đưa khóa ký hoặc JWT thật vào tài liệu.

**Áp dụng migration trước khi chạy API.** Mở solution, vào **Tools → NuGet Package Manager → Package Manager Console** và chạy:

```powershell
Get-Migration -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
Update-Database -Project MiniSupermarket.API -StartupProject MiniSupermarket.API
```

Hoặc dùng CLI nếu đã cài công cụ `dotnet-ef` tương thích EF Core 8:

```powershell
dotnet ef database update --project MiniSupermarket.API --startup-project MiniSupermarket.API
```

Các migration theo thứ tự là `InitialCreateDatabase`, `AddCustomersTable`, `ExpandSixTables`, `UpdateProductStock` và `Lab5OrderRewards`. Migration cuối thêm `Orders.RewardPoints` mặc định 0 và ba thủ tục báo cáo, không cộng điểm hồi tố. Khi chạy trên máy mới, tiếp tục với bước khởi tạo tài khoản ở [mục 5](#5-tài-khoản-mẫu).

### 4.3. Chạy API và WinForms

WinForms gọi `https://localhost:7267/api/`. Chọn profile **https** của API. Nếu máy chưa tin cậy chứng chỉ phát triển, chạy `dotnet dev-certs https --trust`.

| Cách chạy | Thao tác |
|---|---|
| Visual Studio | Mở [solution](Mini-SuperMarket-TuGiaThinh.sln) → **Configure Startup Projects** → **Multiple startup projects**. Đặt API và WinForms thành **Start**, chọn profile **https** cho API rồi nhấn **F5**. |
| Terminal 1 | `dotnet run --project MiniSupermarket.API --launch-profile https` |
| Terminal 2 | Khi API đã lắng nghe, chạy `dotnet run --project MiniSupermarket.WinForms` |

Trong môi trường Development, mở [Swagger UI](https://localhost:7267/swagger/index.html). Profile `https` cũng khai báo `http://localhost:5216`. API có chuyển hướng sang HTTPS.

Nếu gặp lỗi khóa tệp `MSB3021` lúc build, hãy dừng phiên đang chạy bằng **Shift + F5** trước khi build lại. Nếu không đăng nhập được trên máy mới, kiểm tra instance SQL, migrations, trạng thái tài khoản và bước cấp mật khẩu bên dưới.

## 5. Tài khoản mẫu

Danh sách dưới đây lấy từ [chương trình khởi động API](MiniSupermarket.API/Program.cs). Có **4 Admin, 6 Cashier và 5 Warehouse**. Đây là 15 tên đăng nhập mà Lab 4 dự kiến khởi tạo. Database đã dùng từ các buổi trước có thể chứa thêm tài khoản khác.

| STT | Tên đăng nhập | Họ tên mẫu | Vai trò |
|---:|---|---|---|
| 1 | `admin01` | Nguyễn Quản Trị | Admin |
| 2 | `admin02` | Trần Giám Đốc | Admin |
| 3 | `cashier01` | Lê Thu Ngân | Cashier |
| 4 | `cashier02` | Phạm Bán Hàng | Cashier |
| 5 | `cashier03` | Hoàng Thu Ngân | Cashier |
| 6 | `cashier04` | Vũ Thị Quầy | Cashier |
| 7 | `cashier05` | Đỗ Bán Lẻ | Cashier |
| 8 | `ware01` | Ngô Quản Kho | Warehouse |
| 9 | `ware02` | Bùi Kiểm Kê | Warehouse |
| 10 | `ware03` | Dương Thủ Kho | Warehouse |
| 11 | `ware04` | Lý Nhập Hàng | Warehouse |
| 12 | `admin_backup` | Đặng Hỗ Trợ | Admin |
| 13 | `cashier06` | Hồ Ca Chiều | Cashier |
| 14 | `ware05` | Trương Vận Chuyển | Warehouse |
| 15 | `supervisor` | Mai Giám Sát | Admin |

### Khởi tạo trên máy thực hành

Chương trình chỉ chạy phần khởi tạo Lab 4 khi đồng thời thỏa ba điều kiện:

1. API đang ở môi trường `Development`.
2. Kết nối tới `localhost\SQLEXPRESS`, database `DaLatFarmDbV2`.
3. Biến môi trường `LAB4_SEED_PASSWORD` có giá trị khác rỗng.

Chạy một lần trong PowerShell 7, khi chưa có API khác chiếm cổng. Nhập mật khẩu tại lời nhắc. Sau khi thấy log khởi tạo và API đã lắng nghe, nhấn **Ctrl+C**, rồi chạy bình thường theo mục 4.3.

```powershell
$env:LAB4_SEED_PASSWORD = Read-Host "Mật khẩu mẫu Lab 4" -MaskInput
try {
    dotnet run --project MiniSupermarket.API --launch-profile https
} finally {
    Remove-Item Env:LAB4_SEED_PASSWORD -ErrorAction SilentlyContinue
}
```

> **Chỉ dùng trên database thực hành riêng.** Đề bài dùng `123456` cho dữ liệu mẫu. Chương trình lấy mật khẩu từ biến môi trường, không mặc định mọi tài khoản đều dùng mật khẩu này. Bốn tài khoản trong danh sách có quyền Admin.

Cơ chế seed so sánh username không phân biệt hoa thường, thêm tài khoản thiếu và chỉ cấp mật khẩu đã băm khi chưa có `PasswordHash`. Nếu vai trò hiện tại khác danh sách, chương trình ghi log và bỏ qua tài khoản đó. Chạy lại không đặt lại mật khẩu, mở khóa hay xóa tài khoản đã có.

## 6. Danh sách API

Các đường dẫn bên dưới tính từ `https://localhost:7267/api/`. **A** = Admin, **C** = Cashier, **W** = Warehouse. **Cả ba** yêu cầu đăng nhập. Các tham số trong ngoặc nhọn cần được thay bằng giá trị thực tế.

### Xác thực và tài khoản

| Phương thức | Đường dẫn | Quyền | Chức năng |
|---|---|---|---|
| POST | `Auth/login` | Công khai | Nhận `username`, `password` và trả JWT cùng thông tin phiên |
| GET | `Auth/profile` | Cả ba | Hồ sơ người đăng nhập |
| GET | `Users`, `Users/{id}` | A | Danh sách hoặc chi tiết tài khoản |
| GET | `Users/search?keyword=...` | A | Tìm tài khoản |
| POST | `Users` | A | Tạo tài khoản |
| PUT | `Users/{id}` | A | Cập nhật thông tin và vai trò |
| PATCH | `Users/{id}/lock`, `Users/{id}/unlock` | A | Khóa hoặc mở khóa |
| PUT | `Users/{id}/reset-password` | A | Đặt lại mật khẩu cho Cashier hoặc Warehouse |
| PUT | `Users/change-password` | Cả ba | Đổi mật khẩu của chính người đăng nhập qua API |
| DELETE | `Users/{id}` | A | Xóa tài khoản nếu thỏa ràng buộc |

### Nhóm hàng, sản phẩm và khách hàng

| Phương thức | Đường dẫn | Quyền | Chức năng |
|---|---|---|---|
| GET | `Categories`, `Categories/{id}`, `Categories/search?keyword=...` | Cả ba | Danh sách, chi tiết, tìm nhóm |
| POST | `Categories` | A, W | Thêm nhóm |
| PUT, DELETE | `Categories/{id}` | A, W | Sửa hoặc xóa nhóm |
| GET | `Categories/admin-dashboard` | A | Kiểm tra quyền Admin từ Lab 2 |
| GET | `Categories/staff-pos` | A, C | Kiểm tra quyền bán hàng từ Lab 2 |
| GET | `Products`, `Products/{id}` | Cả ba | Danh sách, chi tiết sản phẩm |
| GET | `ado-products/barcode/{barcode}`, `ado-products/disconnected-cache` | Cả ba | Tra nhanh hoặc nạp danh sách qua DataTable |
| GET | `ado-products/filter-stock?minStock=50`, `ado-products/category-counts` | A, W | Tồn dưới ngưỡng, số sản phẩm mỗi nhóm có hàng trong danh mục |
| GET | `Reports/revenue-by-cashier`, `Reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31` | A | Doanh thu, số đơn và điểm theo người bán, tính cả ngày cuối |
| GET | `Reports/top-selling-products` | A | Tối đa 5 sản phẩm bán nhiều nhất theo số lượng |
| POST | `checkout` | A, C | POS tạo đơn, ghi chi tiết, trừ kho, cộng điểm |
| DELETE | `checkout/cancel/{orderId}` | A | Hoàn kho, thu hồi điểm và xóa đơn cùng chi tiết |
| GET | `Products/barcode/{barcode}` | Cả ba | Tra đúng mã vạch |
| GET | `Products/search?keyword=...` | Cả ba | Tìm theo tên hoặc một phần mã vạch |
| GET | `Products/category/{categoryId}` | Cả ba | Lọc theo nhóm |
| GET | `Products/out-of-stock`, `Products/low-stock?threshold=10` | A, W | Hết hàng hoặc tồn dương đến ngưỡng chỉ định |
| POST | `Products` | A, W | Thêm sản phẩm |
| PUT, DELETE | `Products/{id}` | A, W | Sửa hoặc xóa sản phẩm |
| GET | `Customers`, `Customers/{id}`, `Customers/search?keyword=...` | A, C | Danh sách, chi tiết, tìm theo tên hoặc SĐT |
| POST | `Customers` | A, C | Thêm khách hàng |
| PUT | `Customers/{id}` | A, C | Sửa hồ sơ, điểm và hạng |
| DELETE | `Customers/{id}` | A | Xóa khách hàng |

### Hóa đơn và báo cáo

| Phương thức | Đường dẫn | Quyền | Chức năng |
|---|---|---|---|
| POST | `Orders` | A, C | Lập hóa đơn với `customerId`, `items` và tổng dự kiến `expectedTotal` |
| GET | `Orders`, `Orders/{id}` | A, C | Danh sách hoặc thông tin hóa đơn |
| GET | `Orders/{id}/details` | A, C | Chi tiết các mặt hàng |
| GET | `Orders/search?keyword=...` | A, C | Tìm hóa đơn |
| GET | `Orders/customer/{customerId}`, `Orders/user/{userId}` | A | Lọc theo khách hàng hoặc nhân viên |
| GET | `Orders/filter-date?fromDate=2026-12-01&toDate=2026-12-02` | A, C | Lọc theo khoảng ngày |
| PATCH | `Orders/{id}/cancel` | A | Hủy hóa đơn hợp lệ và hoàn tồn kho |
| GET | `Orders/statistics` | A | Số liệu thống kê tổng hợp |
| GET | `Orders/quick-report?date=2026-12-02` | A | Ba chỉ số báo cáo nhanh theo ngày |

Các API tra cứu hóa đơn cho Cashier chỉ trả về phiếu do chính thu ngân đó lập. Admin vẫn có thể tra cứu toàn bộ qua API. Thống kê tổng hợp không nằm trong menu. Endpoint mẫu `GET /WeatherForecast` nằm ngoài tiền tố `/api` và ngoài nghiệp vụ siêu thị.

## 7. Cấu trúc mã nguồn

```text
Mini-SuperMarket-TuGiaThinh/
├── Mini-SuperMarket-TuGiaThinh.sln
├── MiniSupermarket.API/
│   ├── MiniSupermarket.API.csproj
│   ├── Program.cs                       # EF Core, JWT, Swagger, seed Lab 4
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Properties/launchSettings.json
│   ├── Controllers/
│   │   ├── AdoProductController.cs
│   │   ├── CheckoutController.cs
│   │   ├── ReportsController.cs
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── ProductsController.cs
│   │   ├── CustomersController.cs
│   │   ├── OrdersController.cs          # Giao dịch và báo cáo nhanh
│   │   ├── UsersController.cs
│   │   └── WeatherForecastController.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── Product.cs
│   │   ├── Customer.cs
│   │   ├── User.cs
│   │   ├── Order.cs
│   │   └── OrderDetail.cs
│   ├── Models/CheckoutDtos.cs
│   ├── Models/CashierRevenueDto.cs
│   ├── Sql/Lab5Reports.sql
│   ├── Data/OrderTransactions.cs
│   ├── Data/SupermarketDbContext.cs
│   ├── Migrations/                      # 5 migration và model snapshot
│   ├── MiniSupermarket.API.http
│   └── WeatherForecast.cs
├── MiniSupermarket.WinForms/
│   ├── MiniSupermarket.WinForms.csproj
│   ├── Program.cs
│   ├── ApiClientService.cs
│   ├── SessionManager.cs
│   ├── FormLogin.cs
│   ├── FormMainShell.cs
│   ├── FormPOS.cs
│   ├── FormPOS.Input.cs                 # Enter, F9 và tra cứu
│   ├── ReceiptPrinter.cs                # Code 128 (ZXing.Net), xem trước và in lại
│   ├── FormCategoryManagement.cs
│   ├── FormProductManagement.cs
│   ├── FormCustomerManagement.cs
│   ├── FormQuickReport.cs
│   ├── FormUserManagement.cs
│   ├── UITheme.cs                       # Màu, font, icon, control và DPI
│   ├── UITheme.Grid.cs                  # Bảng, định dạng và thao tác trên dòng
│   ├── UITheme.Workspace.cs             # Bộ lọc, thẻ số liệu và vùng nhập
│   ├── RetailDialog.cs                  # Hộp thoại dùng chung
│   ├── FormOrderManagement.cs           # Danh sách hóa đơn (Cashier)
│   ├── FormReceiptScanner.cs            # Quét mã hóa đơn (Cashier)
│   ├── FormStatistics.cs                # Ngoài menu Lab 4
│   └── Form1.cs                         # Form mẫu
├── tests/Lab4/
│   ├── Lab4.csproj
│   ├── Program.cs
│   └── WorkspaceChecks.cs
└── README.md
```

Cây thư mục lược bớt các tệp `.Designer.cs`, `.resx`, tệp riêng của máy phát triển và thư mục đầu ra. `FormPOS.cs` và `FormPOS.Input.cs` thuộc cùng một lớp `partial`. Ba tệp `UITheme` cùng định nghĩa một lớp dùng chung.

## 8. Kiểm thử

### Kiểm thử tự động

Chạy từ thư mục gốc trên Windows. [Bộ kiểm thử Lab 4](tests/Lab4/Program.cs) là chương trình thực thi riêng. Lệnh build solution không tự chạy chương trình này.

```powershell
dotnet restore tests/Lab4
dotnet build tests/Lab4 -c Release --no-restore
dotnet run --project tests/Lab4 -c Release --no-build
```

Lần chạy không tham số kiểm tra khởi tạo 10 form, giỏ hàng, tiền thừa và thiếu, quyền mở trang, xóa phiên và các chính sách phân quyền ASP.NET Core. [WorkspaceChecks.cs](tests/Lab4/WorkspaceChecks.cs) đo bố cục ngoài màn hình, thử mở và hủy vùng nhập, kiểm tra kích thước bảng ở 1366×768, 1600×900, 1920×1080 và 2560×1440. Phép thử 125% và 150% mô phỏng diện tích làm việc theo DPI.

Để kiểm tra thêm với SQL Server, truyền một ngày theo định dạng `yyyy-MM-dd`:

```powershell
dotnet run --project tests/Lab4 -c Release --no-build -- 2026-12-02
```

Chế độ này kết nối trực tiếp tới `localhost\SQLEXPRESS/DaLatFarmDbV2` bằng tài khoản Windows, cần ít nhất một sản phẩm. Chương trình kiểm tra quyền xem hóa đơn giữa hai mã nhân viên, mã vạch tồn tại, mã không tìm thấy, DTO của POS và in JSON của báo cáo. Truy vấn gọi trực tiếp controller nên cần kiểm tra riêng luồng HTTP và JWT.

### Kiểm tra thủ công trên Swagger và WinForms

Các bước sau mô tả **kết quả mong đợi**. Chỉ thử các thao tác ghi trên dữ liệu thực hành phù hợp.

| Tình huống | Thao tác và kết quả cần đối chiếu |
|---|---|
| Xác thực HTTP | Trong Swagger, gọi `POST /api/Auth/login` với `username` và `password`. Sao chép trường `token` vào **Authorize**, gọi `GET /api/Auth/profile` và kiểm tra đúng người dùng, vai trò. Xóa token trước khi thử vai trò khác. |
| Bảo vệ báo cáo | Gọi `GET /api/Orders/quick-report?date=2026-12-02`. Không gửi JWT phải nhận `401`, JWT hợp lệ của Cashier hoặc Warehouse phải nhận `403`, Admin nhận `200`. |
| Chuyển phiên | Đăng nhập lần lượt `admin01`, `cashier01`, `ware01`. Đối chiếu màn hình mặc định và số mục **6 / 4 / 2**. Đăng xuất giữa các lần thử và kiểm tra không giữ quyền phiên trước. |
| POS | Quét cùng một mã hai lần, thử mã sai, hàng hết và số lượng vượt tồn. Tra SĐT, chuyển về khách vãng lai, thử thiếu tiền và nhấn F9 khi giỏ trống. |
| Giao dịch | Với giỏ hợp lệ, xác nhận thanh toán một lần. Kiểm tra hóa đơn, chi tiết, tồn kho, số tiền trả lại và việc làm mới POS. Mở xem trước và thử in qua máy in đã cấu hình. |
| Quản lý | Thử thêm, sửa, tìm và xóa bản ghi thực hành. Kiểm tra lọc nhóm, ngưỡng tồn và quyền xóa khách hàng. Thử trùng username, khóa, mở khóa, đặt lại mật khẩu nhân viên. |
| Báo cáo | So sánh ba chỉ số với dữ liệu ngày có giao dịch và ngày trống. Kiểm tra hóa đơn đã hủy không được tính. |

Có thể đối chiếu kết quả báo cáo bằng hai truy vấn chỉ đọc trong SSMS:

```sql
USE DaLatFarmDbV2;
DECLARE @Ngay date = '20261202';

SELECT COUNT(*) AS SoHoaDon, COALESCE(SUM(TotalAmount), 0) AS DoanhThu
FROM Orders
WHERE Status = N'Đã thanh toán'
  AND OrderDate >= @Ngay AND OrderDate < DATEADD(day, 1, @Ngay);

SELECT TOP (1) p.ProductName, SUM(d.Quantity) AS SoLuongBan
FROM Orders AS o
JOIN OrderDetails AS d ON d.OrderId = o.OrderId
JOIN Products AS p ON p.ProductId = d.ProductId
WHERE o.Status = N'Đã thanh toán'
  AND o.OrderDate >= @Ngay AND o.OrderDate < DATEADD(day, 1, @Ngay)
GROUP BY p.ProductId, p.ProductName
ORDER BY SUM(d.Quantity) DESC, p.ProductId;
```

## 9. Kết quả và checklist Lab 4

Lab 4 tập trung 6 chức năng chính và hai trang hóa đơn của thu ngân vào một Shell, tách quyền quản lý kho khỏi bán hàng, bổ sung thao tác POS bằng bàn phím và giới hạn báo cáo tài chính cho Admin. Bảng dưới phân biệt phạm vi đã kiểm tra với phần cần xác nhận trên máy thực hành.

| Tiêu chí đánh giá | Bằng chứng hiện có | Cần kiểm tra thêm khi nghiệm thu |
|---|---|---|
| Shell, nhúng form và phân quyền thanh bên | Đã khởi tạo 10 form, đo bố cục 6 trang và kiểm tra ma trận quyền, kể cả vai trò không hợp lệ | Chạy thật ở các mức DPI Windows và chuyển trang khi giỏ đang có hàng |
| POS, sản phẩm, tài khoản và các form quản lý | Đã thử gộp dòng giỏ, tổng tiền, tiền thừa, thiếu tiền, tra mã vạch và ánh xạ DTO từ SQL | CRUD, tra SĐT, thanh toán F9, trừ tồn và in trọn quy trình |
| Ba vai trò và đăng xuất | Đã kiểm tra xóa phiên và 80 trường hợp chính sách ASP.NET Core, gồm 20 action với 4 trạng thái người dùng | Đăng nhập bằng 3 tài khoản thật, chuyển phiên, thử khóa tài khoản và đổi vai trò |
| Báo cáo nhanh và bảo vệ nhiều lớp | Đã kiểm tra quyền báo cáo, truy vấn SQL ngày có dữ liệu và ngày trống | Thử HTTP với JWT thật của từng vai trò và so sánh với giao diện |
| Mã nguồn và tài liệu | Đã build Release, có hướng dẫn chạy, danh sách API, tài khoản, sơ đồ và bộ kiểm thử | Xác nhận đủ tệp trên nhánh `Buoi-4` trước khi nộp |

**Mốc đối chiếu cục bộ.** Trong lần kiểm tra với database thực hành, ngày 02/12/2026 trả về 2 hóa đơn, 220.000 ₫ và sản phẩm bán chạy nhất là **Cải ngọt Đà Lạt 500g**. Ngày 01/01/2001 trả về 0 hóa đơn, 0 ₫ và `bestSeller = null`. Kết quả phụ thuộc dữ liệu tại thời điểm chạy.

## 10. Thực hành Lab 5

### Chạy kiểm thử độc lập

Từ thư mục solution trên Windows có .NET 8 và SQL Express, chạy:

```powershell
dotnet build -c Release
dotnet run --project tests/Lab4 -c Release -- --lab5
```

[Bộ kiểm thử](tests/Lab4/Lab5Checks.cs) tạo database tên ngẫu nhiên `DlfLab5Test_...` trên `localhost\SQLEXPRESS` bằng tài khoản Windows có quyền tạo database. Bộ kiểm thử chạy migrations và dọn database tạm khi kết thúc. Các lệnh gọi controller dùng danh tính thử nghiệm và SQL thật. Thời gian tra cứu trung bình của 10 lần sau khi làm nóng kết nối chưa bao gồm HTTP và xác thực JWT.

### Console và ACID

Chạy `dotnet run --project Lab05_Tiet1_AdoNet`, chọn một số mỗi lần chạy. Console ưu tiên biến môi trường `ConnectionStrings__DefaultConnection`, nếu trống thì đọc appsettings.json của API.

| Chọn | Cách kiểm tra |
|---|---|
| 1 | `ExecuteScalar` trả số sản phẩm. |
| 2 | Nhập ID và tồn mới. `ExecuteNonQuery` chỉ ghi khi xác nhận `CO`. Chỉ thử ghi trên dữ liệu thực hành. |
| 3 | `ExecuteReader` đọc lần lượt mã, tên, giá và tồn. |
| 4 | Ghi nhận tồn sản phẩm 1, trừ một đơn vị, giả lập lỗi sản phẩm 2 rồi đối chiếu tồn sau rollback. |

[OrderTransactions](MiniSupermarket.API/Data/OrderTransactions.cs) mở `BeginTransaction` trên một kết nối. Mỗi lệnh đều dùng chung giao dịch và truyền giá trị bằng tham số.

| ACID | Áp dụng tại quầy |
|---|---|
| Atomicity · Nguyên tử | Chỉ `Commit` khi mọi bước thành công. `Rollback` hoàn tác cả món đã ghi nếu món sau lỗi. |
| Consistency · Nhất quán | Kiểm tra số lượng, giá trong database, tổng dự kiến và giới hạn điểm. |
| Isolation · Cô lập | Cập nhật có điều kiện tồn đủ ngay trong SQL, khóa cập nhật khi đọc đơn cần hủy để tránh hoàn hai lần. |
| Durability · Bền vững | Sau khi commit, SQL Server lưu giao dịch qua nhật ký để có thể khôi phục khi khởi động lại. |

### Kiểm tra bằng Swagger và WinForms

1. Áp dụng migration theo mục 4 nếu dùng máy mới. Chạy lại API và WinForms. Trong [Swagger](https://localhost:7267/swagger/index.html), gọi `POST /api/Auth/login`, dán token vào **Authorize**. Dùng Admin để thử toàn bộ API.
2. Tra `GET /api/ado-products/barcode/DLF000001`. Mã sai phải trả 404. So sánh thời gian phản hồi HTTP sau lần đầu với mục tiêu dưới 100 ms. Thử thêm `disconnected-cache` (ảnh chụp dữ liệu tại mỗi lần gọi), `filter-stock` và `category-counts`.
3. Trên **database thực hành**, ghi lại tồn sản phẩm 1, điểm khách 1 và số dòng Orders, OrderDetails. Gọi `POST /api/checkout` với giỏ sau để thử thiếu hàng ở món thứ hai.

```json
{
  "customerId": 1,
  "items": [
    { "productId": 1, "quantity": 2, "unitPrice": 25000 },
    { "productId": 2, "quantity": 999999 }
  ]
}
```

4. Với giá mẫu và tồn sản phẩm 2 dưới 999999, mong đợi HTTP 400. Đối chiếu bốn giá trị bên dưới trước và sau, tất cả phải giữ nguyên. SQL Server có thể bỏ qua số ID đã cấp khi rollback.

```sql
SELECT StockQuantity FROM dbo.Products WHERE ProductId = 1;
SELECT RewardPoints FROM dbo.Customers WHERE CustomerId = 1;
SELECT COUNT(*) AS OrdersCount FROM dbo.Orders;
SELECT COUNT(*) AS LinesCount FROM dbo.OrderDetails;
```

5. Bỏ món thứ hai và dấu phẩy ngăn cách rồi gửi lại. Kỳ vọng HTTP 200, tổng 50.000 ₫, cộng 5 điểm, tồn giảm 2 và mỗi bảng tăng 1 dòng. Nếu giá đã đổi, dùng giá vừa tra. Máy chủ lấy nhân viên từ JWT. Nếu gửi `cashierUsername`, tên phải khớp tài khoản đăng nhập.
6. Gọi ba API Reports trong mục 6 để đối chiếu với [thủ tục SQL](MiniSupermarket.API/Sql/Lab5Reports.sql). Chỉ tính đơn đã thanh toán, kể cả Admin trực tiếp bán. Số người phụ thuộc dữ liệu. Bộ kiểm thử độc lập dựng 15 đơn của 5 thu ngân, mỗi người 3 đơn, 150.000 ₫ và 15 điểm.
7. Dùng Admin gọi `DELETE /api/checkout/cancel/{orderId}` **chỉ với ID đơn thử vừa tạo**. Bốn giá trị trở về ban đầu. Gọi lại trả 404. Khi cần giữ lịch sử, dùng `PATCH /api/Orders/{id}/cancel` trên đơn khác. Cả hai cách hoàn kho và thu hồi điểm đã cấp, tối đa bằng số điểm còn lại.
8. Thử luồng WinForms riêng bằng Cashier. Chọn thành viên, quét `DLF000001` hai lần bằng Enter, nhập tiền khách đưa và nhấn F9. Kiểm tra tổng tiền, điểm cộng và bản xem trước hóa đơn. Thanh toán thành công sẽ ghi thêm một đơn. Khách vãng lai dùng `customerId = 0`, được 0 điểm.
