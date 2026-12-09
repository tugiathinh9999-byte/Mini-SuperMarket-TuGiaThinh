# \# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

# 

# > \*\*Môn học:\*\* Lập trình Ứng dụng .NET Core (Mã môn: 229162)\\

# > \*\*Bài thực hành:\*\* Buổi 1 – Xây dựng RESTful Web API (In-Memory) \& Kết nối WinForms Client (CRUD)

# 

# \---

# 

# \## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

# 

# Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

# 

# \- \*\*`MiniSupermarket.API` (Backend):\*\* Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).

# \- \*\*`MiniSupermarket.WinForms` (Frontend Client):\*\* Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.

# 

# \---

# 

# \## 🛠️ 2. Công nghệ \& Công cụ Sử dụng

# 

# \- \*\*Ngôn ngữ lập trình:\*\* C# (.NET 8.0)

# \- \*\*Backend:\*\* ASP.NET Core Web API, Controllers, In-Memory Data, LINQ

# \- \*\*Frontend:\*\* Windows Forms App (.NET 8.0), `System.Net.Http.Json`

# \- \*\*Kiểm thử API:\*\* Swagger UI (`Swashbuckle.AspNetCore`)

# \- \*\*Môi trường phát triển:\*\* Visual Studio 2022

# 

# \---

# 

# \## 📂 3. Cấu trúc Solution \& Các phân hệ đã hoàn thành

# 

# ```

# Mini-SuperMarket-TuGiaThinh/

# │

# ├── MiniSupermarket.API/                # Dự án Backend Web API

# │   ├── Models/

# │   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa

# │   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết

# │   ├── Controllers/

# │   │   ├── CategoriesController.cs     # API CRUD \& Tìm kiếm Nhóm hàng

# │   │   └── CustomersController.cs      # API CRUD, Tìm kiếm \& Kiểm tra trùng SĐT

# │   └── Program.cs                      # Cấu hình dịch vụ \& Swagger UI

# │

# ├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms

# │   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD \& Search)

# │   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD \& Search)

# │

# └── README.md                           # Tài liệu mô tả dự án

# ```

# 

# \---

# 

# \## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

# 

# \### Cách chạy đồng thời cả 2 Project trên Visual Studio

# 

# 1\. Mở tệp `.sln` bằng Visual Studio.

# 2\. Nhấp chuột phải vào tên Solution (trên cùng) → chọn \*\*Properties\*\*.

# 3\. Chọn mục \*\*Startup Project\*\* → tích chọn \*\*Multiple startup projects\*\*.

# 4\. Thiết lập cột Action cho cả 2 project thành Start:

# &#x20;  - MiniSupermarket.API → Start

# &#x20;  - MiniSupermarket.WinForms → Start

# 5\. Nhấn \*\*Apply → OK\*\*, chọn profile HTTPS cho API, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

# 

# \*\*Lưu ý:\*\* API mở HTTPS tại `https://localhost:7267` và HTTP tại `http://localhost:5216` khi sử dụng profile HTTPS. WinForms kết nối qua HTTPS cổng `7267`; hãy khởi chạy API cùng WinForms bằng cấu hình Multiple startup projects như hướng dẫn trên.

# 

# \---

# 

# \## 👨‍💻 5. Tác giả

# 

# \- \*\*Họ tên sinh viên:\*\* Từ Gia Thịnh

# \- \*\*Mã sinh viên:\*\* \[2124110231]

# \- \*\*Lớp học phần:\*\* \[CCQ2411G]

