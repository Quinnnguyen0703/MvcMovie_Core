# Cửa hàng phim trực tuyến

Ứng dụng web ASP.NET Core MVC để quản lý và bán các tựa phim trong một cửa hàng trực tuyến mô phỏng. Dự án hỗ trợ danh mục thể loại, quản lý sản phẩm, giỏ hàng, thông tin giao hàng và luồng thanh toán mô phỏng; dữ liệu chỉ dành cho mục đích học tập và không xử lý thanh toán thật.

## Tính năng chính

- Duyệt danh sách phim và xem chi tiết.
- Tìm kiếm/quản lý theo thể loại (giao diện quản trị dành cho người được cấp quyền).
- Thêm, sửa, xóa và tải hình ảnh cho phim.
- Thêm sản phẩm vào giỏ, thay đổi số lượng và xóa khỏi giỏ.
- Nhập thông tin giao hàng và xem thông tin đơn hàng đã hoàn tất.
- Tài khoản đăng nhập bằng ASP.NET Core Identity.
- Giao diện Bootstrap, tương thích cơ bản trên máy tính và điện thoại.

## Yêu cầu dữ liệu

- Sinh viên tự nhập tối thiểu **5 sản phẩm** và **3 thể loại** bằng chức năng quản lý của ứng dụng.
- Tên, mô tả, giá và hình ảnh phải phù hợp với cửa hàng phim; không sao chép toàn bộ dữ liệu minh họa vào tài liệu.
- Chỉ sử dụng hình ảnh được phép sử dụng hoặc tài nguyên minh họa; không đưa dữ liệu cá nhân hoặc thông tin thanh toán thật vào ứng dụng.

## Công nghệ

- ASP.NET Core MVC, .NET 10
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Bootstrap, jQuery
- Session để lưu giỏ hàng

## Cấu trúc thư mục nổi bật

- `Controllers/`: xử lý luồng phim, thể loại và trang chủ.
- `Models/`: mô hình phim, thể loại, giỏ hàng và giao hàng.
- `Views/`: giao diện Razor.
- `Data/`: `DbContext` và cấu hình dữ liệu.
- `Migrations/`: lịch sử migration cơ sở dữ liệu.
- `wwwroot/`: CSS, JavaScript, thư viện và hình ảnh tĩnh.

## Hướng dẫn chạy dự án

### 1. Yêu cầu

- .NET SDK 10.
- SQL Server (LocalDB/SQL Server Developer/Express hoặc máy chủ tương thích).
- Visual Studio 2022/2026 hoặc VS Code có tiện ích C#/.NET.

### 2. Cấu hình cơ sở dữ liệu

Không commit chuỗi kết nối hoặc mật khẩu thật vào mã nguồn. Với môi trường phát triển, có thể dùng .NET User Secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<chuoi_ket_noi_SQL_Server_cua_ban>"
```

Nếu không dùng User Secrets, đặt chuỗi kết nối qua biến môi trường hoặc cấu hình bảo mật của môi trường triển khai.

### 3. Cập nhật cơ sở dữ liệu

Từ thư mục dự án:

```powershell
dotnet ef database update
dotnet run
```

Nếu chưa cài công cụ EF CLI:

```powershell
dotnet tool install --global dotnet-ef
```

Đăng ký tài khoản/đăng nhập có thể yêu cầu xác nhận email tùy cấu hình Identity và môi trường.

### 4. Cấu hình email (nếu sử dụng chức năng gửi email)

Để tránh lưu bí mật trong `appsettings.json`, cấu hình qua User Secrets:

```powershell
dotnet user-secrets set "Email:Address" "<địa_chỉ_email_test>"
dotnet user-secrets set "Email:AppPassword" "<mật_khẩu_ứng_dụng_test>"
```

Không sử dụng mật khẩu tài khoản/email thật trong tài liệu, hình ảnh hoặc repository.

## Quyền riêng tư và thanh toán

- Không nhập CMND, số điện thoại cá nhân thật, địa chỉ thật hoặc thông tin thẻ/thanh toán của người khác.
- Các trường giao hàng chỉ nên dùng dữ liệu thử; luồng thanh toán trong dự án không kết nối cổng thanh toán thật.
- Nếu repository từng chứa bí mật hoặc chuỗi kết nối thật, hãy thu hồi/đổi chúng và chuyển sang User Secrets hoặc biến môi trường.

## Kiểm thử cơ bản

Trước khi nộp hoặc triển khai, kiểm tra:

- Trang danh sách mở và hiển thị đúng trên desktop và mobile.
- Thể loại và ít nhất 5 sản phẩm được nhập bằng dữ liệu tự chọn.
- Hình ảnh sản phẩm tải được và phù hợp.
- Giỏ hàng thêm/xóa/cập nhật số lượng chính xác.
- Luồng checkout không yêu cầu dữ liệu thanh toán thật.
- Không còn chuỗi kết nối, mật khẩu, khóa hoặc dữ liệu cá nhân thật trong repository.
