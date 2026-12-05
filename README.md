# Ghi chú dự án GiayPho

## Thông tin dự án

- Loại dự án: ASP.NET Core MVC
- Target framework: `.NET 10.0`
- SDK đã kiểm tra: `10.0.404`
- Nullable reference types: bật
- Implicit usings: bật

## Nâng cấp .NET

Dự án đã được nâng cấp từ `net8.0` lên `net10.0` trong file `GiayPho.csproj`.

Sau khi thay đổi target framework, cần restore lại dependencies để tạo assets file cho `net10.0`.

## Build dự án

Chạy các lệnh sau từ thư mục chứa file `GiayPho.csproj`:

```bash
dotnet restore GiayPho.csproj
dotnet build GiayPho.csproj
```

Kết quả kiểm tra hiện tại: build thành công, không có warning hoặc error.

## Chạy ứng dụng

```bash
dotnet run --project GiayPho.csproj
```

Sau đó mở địa chỉ URL được hiển thị trong terminal bằng trình duyệt.

## Cấu trúc chính

- `Controllers/`: các MVC controller
- `Models/`: model dữ liệu và view model
- `Views/`: giao diện Razor
- `wwwroot/`: CSS, JavaScript và thư viện frontend tĩnh
- `Program.cs`: cấu hình ứng dụng và pipeline HTTP
- `appsettings.json`: cấu hình mặc định

