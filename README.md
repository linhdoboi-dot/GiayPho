# Ghi chú dự án GiayPho

## Thông tin dự án

- Loại dự án: ASP.NET Core MVC
- Target framework: `.NET 10.0`
- Nullable reference types: bật
- Implicit usings: bật

## Build dự án

Chạy các lệnh sau từ thư mục chứa file `GiayPho.csproj`:

```bash
dotnet restore GiayPho.csproj
dotnet build GiayPho.csproj
```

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

