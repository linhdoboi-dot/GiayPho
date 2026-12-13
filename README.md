# Giày Phố

Website bán giày dùng ASP.NET Core MVC (.NET 10), Bootstrap 5.3.3, Entity Framework Core 10 và Microsoft SQL Server. Sản phẩm, tài khoản, đơn hàng và chi tiết đơn được lưu trong SQL Server; ảnh là file tĩnh cục bộ có đường dẫn trong bảng sản phẩm.

## Chạy ứng dụng

Cần **.NET SDK 10** và một SQL Server có thể truy cập từ máy chạy ứng dụng. Trên macOS, dùng SQL Server/Azure SQL trên máy chủ hoặc dịch vụ tương thích; SQL Server không chạy native trên macOS. Không commit connection string hay mật khẩu.

Lưu connection string riêng cho project bằng .NET User Secrets:

```sh
dotnet restore
dotnet user-secrets set "ConnectionStrings:GiayPho" "Server=YOUR_SERVER;Database=GiayPho;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True"
dotnet run --launch-profile http
```

Thay `YOUR_SERVER`, `YOUR_USER`, `YOUR_PASSWORD` bằng thông tin SQL Server của bạn. Có thể dùng biến môi trường `ConnectionStrings__GiayPho` thay cho User Secrets. Tài khoản SQL cần quyền tạo bảng; nếu database `GiayPho` chưa tồn tại, EF Core sẽ tạo database khi tài khoản có quyền tương ứng.

Giữ cửa sổ Terminal mở khi sử dụng website. Nhấn `Ctrl+C` để dừng.

## Live preview

Sau khi đã cấu hình `ConnectionStrings:GiayPho` và chạy ứng dụng thành công, nhấp để mở trang đang chạy:

- [Mở storefront](http://localhost:5000/)
- [Mở trang Admin](http://localhost:5000/Admin)
- [Mở quản lý đơn hàng](http://localhost:5000/Admin/Orders)
- [Mở báo cáo doanh thu](http://localhost:5000/Admin/Revenue)
- [Mở UI components](http://localhost:5000/components.html)

Các link này là **live local preview**, chỉ hoạt động khi ứng dụng kết nối được SQL Server và server đang chạy trên máy của bạn; repository hiện chưa được deploy lên hosting công khai. Người khác mở link `localhost` trên máy của họ sẽ không truy cập được server của bạn.

Tài khoản dùng để xem preview:

- **Admin** (trang Admin, Đơn hàng, Doanh thu): `admin@giaypho.local` / `Admin@123`
- **Khách hàng**: `customer1@giaypho.local` / `Customer@123`

Hai tài khoản demo mặc định được lưu trong bảng SQL Server `dbo.Accounts` nếu chưa tồn tại; chạy lại ứng dụng không đặt lại mật khẩu hoặc ghi đè/xóa tài khoản hiện có. Database đã dùng với phiên bản cũ có thể vẫn còn account demo bổ sung. Cần cấu hình connection string SQL Server theo phần trên trước khi đăng nhập.

Trên macOS có thể nhấp đúp [Chay-GiayPho.command](./Chay-GiayPho.command). Script ưu tiên SDK do dotnetup cài trong thư mục người dùng, sau đó dùng `dotnet` trên PATH. Nếu máy có nhiều SDK, chọn SDK 10 để chạy project.

Build:

```sh
dotnet build
```

Tài khoản demo mặc định:

- Admin: `admin@giaypho.local` / `Admin@123`
- Khách hàng: `customer1@giaypho.local` / `Customer@123`

Khách hàng cũng có thể tạo tài khoản qua trang Đăng ký. Email, tên, role và password hash được lưu trong SQL Server; mật khẩu rõ không được lưu. Đây là mật khẩu mẫu; hãy thay đổi/xóa tài khoản demo trước khi triển khai công khai.

## Chức năng hiện có

### Khách hàng

- Đăng ký, đăng nhập, đăng xuất bằng cookie authentication.
- Xem danh sách và chi tiết sản phẩm; **12 sản phẩm/trang**.
- Tìm theo tên; lọc theo thương hiệu, loại giày, size, khoảng giá và sản phẩm đang giảm giá.
- Sắp xếp giá tăng hoặc giảm; phân trang giữ các điều kiện đang dùng.
- Chọn size, thêm giỏ, tăng/giảm số lượng, xóa từng sản phẩm hoặc xóa giỏ. Giảm từ số lượng 1 chuyển thành thao tác xóa.
- Giỏ hàng lưu trong `sessionStorage` của trình duyệt. Khách chưa đăng nhập được chuyển tới đăng nhập khi thanh toán.
- Khi thanh toán demo, server kiểm tra sản phẩm/size/số lượng, tự lấy giá hiện tại từ SQL Server và lưu đơn cùng chi tiết. Giỏ hàng được xóa sau khi tạo đơn thành công.
- Đây chưa phải cổng thanh toán thật: đơn mới được tạo ở trạng thái **Mới**, không có thu tiền trực tuyến.

### Quản trị

- Tổng quan và danh sách sản phẩm; thêm, sửa, xóa sản phẩm, tải ảnh.
- Tìm theo tên, lọc kết hợp thương hiệu/danh mục; **12 sản phẩm/trang**.
- Chọn thương hiệu, loại giày, giới tính bằng dropdown; chọn nhiều size bằng checkbox Bootstrap.
- Ảnh nằm một hàng riêng; giá gốc và giá bán nằm cùng hàng trên desktop.
- Xóa có Bootstrap Modal xác nhận, hiển thị tên sản phẩm in đậm và ID. Thông báo thêm/sửa/xóa dùng Toast, tự ẩn sau 5 giây.
- Kết quả lọc hiển thị “Tìm thấy X sản phẩm trong tổng số Y.”; **Đặt lại** nằm cạnh dòng này, xóa điều kiện và quay về trang 1.
- Khi đăng nhập Admin, nút **Quản trị** xuất hiện trên storefront; sidebar admin có tab **Đơn hàng** và **Doanh thu**.
- Đơn hàng: chọn ngày, xem danh sách/chi tiết và đổi trạng thái giữa Mới, Đã giao, Đã thanh toán, Đã hủy.
- Doanh thu: chọn ngày để xem tổng ngày/tháng/năm và biểu đồ doanh thu 7 ngày kết thúc ở ngày đó. Doanh thu tính các đơn **Đã thanh toán** và **Đã giao**; loại trừ Mới và Đã hủy.
- Khi admin xem storefront: có Giỏ hàng ở ngoài cùng bên phải, ẩn Đăng xuất trên top nav; thao tác mua trong trang chi tiết bị vô hiệu hóa. Đăng xuất vẫn nằm trong sidebar quản trị.

## Bộ lọc và dữ liệu size

“Lọc & Sắp xếp” mở Bootstrap Offcanvas bên phải. Accordion chứa các nhóm lọc; lựa chọn hiện thành chip có thể xóa riêng. “Xóa tất cả” xóa lựa chọn trong bảng; “Hiển thị sản phẩm” gửi bộ lọc tới server. Đóng bằng X, Esc hoặc nền che khôi phục các lựa chọn trước khi mở.

Thương hiệu, loại giày và size cho chọn nhiều. Trong cùng một nhóm, sản phẩm chỉ cần khớp một lựa chọn; giữa các nhóm, sản phẩm phải khớp tất cả điều kiện. Giới tính lưu trong quản trị, chưa dùng làm bộ lọc storefront.

Khoảng giá tính theo giá bán, bao gồm hai đầu. Sản phẩm đang giảm giá khi giá bán nhỏ hơn giá gốc. Áp dụng bộ lọc trở về trang 1; phân trang giữ bộ lọc và sắp xếp. Khi không có kết quả, link **Xem tất cả sản phẩm** đưa về danh sách đầy đủ.

Size hiện là **danh sách size có bán**, chưa có tồn kho từng size. Admin chọn size từ 30–50. Trang chi tiết hiển thị dải 36–44 cùng những size có bán ngoài dải này; size không có sẵn bị làm mờ, gạch ngang và không chọn được. Không suy diễn danh sách size thành số lượng tồn kho.

## Lưu trữ dữ liệu

Ứng dụng dùng **Entity Framework Core 10 với SQL Server provider** (`Microsoft.EntityFrameworkCore.SqlServer`). `GiayPhoDbContext` ánh xạ các entity vào database SQL Server được chọn trong connection string `ConnectionStrings:GiayPho`.

| Dữ liệu | Nơi lưu |
|---|---|
| Sản phẩm | Bảng `dbo.Products` trong SQL Server |
| Size sản phẩm | Bảng `dbo.ProductSizes` trong cùng database |
| Đơn hàng và chi tiết | Bảng `dbo.Orders` và `dbo.OrderItems` |
| Tài khoản và role | Bảng `dbo.Accounts` |
| Đường dẫn ảnh sản phẩm | Cột `dbo.Products.Image` |
| Nội dung ảnh | File tĩnh trong [wwwroot/images](./wwwroot/images) |

### Dữ liệu demo và khởi tạo

Trên một database mới, ứng dụng tạo schema SQL Server từ model EF Core rồi khởi tạo dữ liệu mẫu:

- **30 sản phẩm** và size tương ứng; mỗi sản phẩm có một tên file ảnh trong `Products.Image`.
- **10 đơn demo** cùng chi tiết đơn, trải trên các trạng thái để minh họa quản trị và doanh thu.
- **2 tài khoản demo** trong `Accounts`: 1 Admin và 1 khách hàng. Password được hash trước khi lưu.

`[Seed.sql](https://github.com/linhdoboi-dot/GiayPho/blob/main/Database/Seed.sql)` chỉ thêm sản phẩm khi bảng `Products` trống và chỉ thêm đơn khi bảng `Orders` trống. Tài khoản demo chỉ được thêm nếu email chưa tồn tại. Ứng dụng có thể kiểm tra/chạy các bước khởi tạo khi start, nhưng **không xóa dữ liệu, không ghi đè sản phẩm/đơn đã có, và không nhân bản các dòng demo mỗi lần chạy**. Sau lần khởi tạo đầu tiên, thay đổi và đơn mới được lưu bền vững trong SQL Server. Không xóa database để “reset” nếu cần giữ dữ liệu.

SQL Server database đã được khởi tạo từ phiên bản trước có thể vẫn còn tài khoản demo cũ; phiên bản mới không tự xóa account đó để tránh làm mất dữ liệu. Trên database mới, hai account mặc định là Admin và khách hàng ở trên.

Schema đầy đủ nằm ở `[Schema.sql](https://github.com/linhdoboi-dot/GiayPho/blob/main/Database/Schema.sql)` và được EF Core tạo tự động khi khởi động nếu database chưa có bảng. `[Verify.sql](https://github.com/linhdoboi-dot/GiayPho/blob/main/Database/Verify.sql)` dùng trong SSMS/Azure Data Studio để kiểm tra số account, sản phẩm, tham chiếu ảnh và đơn hàng.

### Ảnh, sao lưu và chuyển máy

SQL Server lưu đường dẫn ảnh; file ảnh mẫu nằm trong `wwwroot/images` và được đóng gói cùng source. Ảnh admin tải lên cũng được lưu thành file trong thư mục này, không lưu BLOB trong SQL Server. Khi sao lưu/chuyển project, cần giữ cả database SQL Server **và** các ảnh tải lên.

Có thể sao lưu online theo một trong các cách sau:

1. **Azure SQL / SQL Server được quản lý:** bật và kiểm tra chính sách automatic backup/retention của dịch vụ; thử restore định kỳ để chắc chắn bản sao dùng được.
2. **SQL Server tự quản lý:** tạo file `.bak` theo lịch, rồi tải bản sao mã hóa lên Azure Blob Storage, OneDrive/SharePoint hoặc một kho cloud riêng có phân quyền và MFA. Không đưa `.bak`, password hay connection string lên GitHub hoặc link công khai.
3. Đồng bộ `wwwroot/images` (đặc biệt ảnh admin đã tải lên) riêng lên nơi lưu trữ an toàn; bản backup SQL chỉ có tên/đường dẫn ảnh.

### Chạy project từ ZIP trên máy khác

ZIP chứa source, `Database/Seed.sql`, schema và ảnh mẫu; nó **không** chứa database SQL Server, tài khoản kết nối, hoặc dữ liệu đang chạy trên máy này. Trên máy khác, cài .NET SDK 10, giải nén project, cấu hình connection string SQL Server riêng bằng User Secrets/biến môi trường theo phần **Chạy ứng dụng**, rồi chạy `dotnet restore` và `dotnet run --launch-profile http`. SQL Server phải chạy và truy cập được; nếu database mới, ứng dụng tự tạo schema và dữ liệu demo khi khởi động. Nếu cần tiếp tục dùng database hiện tại, phải khôi phục `.bak` lên SQL Server đích và dùng connection string trỏ tới database đã khôi phục. File `.zip` một mình không thể mang theo/chạy SQL Server database.

## Component và quy ước UI

Dùng **Bootstrap 5.3.3 lưu cục bộ**. Component mới phải dựa trên Bootstrap và tùy biến từ component gốc.

| Nguồn | Vai trò |
|---|---|
| [bootstrap-theme.css](./wwwroot/css/bootstrap-theme.css) | Theme, biến CSS và trạng thái của component Bootstrap |
| [site.css](./wwwroot/css/site.css) | Bố cục trang, responsive, ảnh và typography theo ngữ cảnh |
| [site.js](./wwwroot/js/site.js) | Nghiệp vụ bộ lọc, giỏ hàng, Toast và xác nhận xóa |
| [COMPONENTS.md](./COMPONENTS.md) | Kiểm kê component và quy ước bảo trì |
| [Gallery HTML](./wwwroot/components.html) | Mẫu UI dùng chung CSS/Bootstrap với ứng dụng; không sửa dữ liệu thật |

- Typography ngay sau Theme trong gallery: font Be Vietnam Pro; nội dung thường **400**, mức chữ nhấn duy nhất **Bold 700**.
- Button cao **54px**, radius **12px**. Primary nền đen; Accent xanh lime; Secondary có viền; text action gạch dưới, **padding ngang 0**; thao tác xóa dùng text đỏ.
- Input và dropdown cao **54px**, nền trắng, radius **12px**, padding ngang **20px**; dropdown chừa khoảng cho mũi tên. Label cách field **8px**; textarea giữ nhiều dòng.
- Field hover viền xám, focus viền tối, lỗi viền đỏ kèm thông báo; không có vòng shadow ngoài input/select. Autofill giữ nền trắng.
- Ô size và từng ô trong cụm số lượng: **56 × 40px**. Chữ size không in đậm; dấu cộng/trừ **20px**.
- Badge số lượng giỏ hàng/bộ lọc: hình tròn **32px**, nền xanh, chữ tối.
- Pagination: hình tròn **40px**, cách nhau **8px**.
- Chip bộ lọc cao **40px**, chữ và nút đóng căn giữa. Drawer lọc nền trắng.
- Nền nội dung admin và toàn bộ body trang đăng nhập màu trắng. Sidebar admin cao theo viewport trên desktop; mục đang chọn xanh nhạt.
- Ô bảng sản phẩm admin có padding **20px**. Form tạo/sửa sản phẩm không có viền khung ngoài.
- Toast padding **20px**; heading và nút đóng được căn giữa. Trạng thái giỏ trống/không có kết quả không có nền và viền.

Gallery có 5 ô **Default, Hover, Pressed, Focus, Disabled** cho từng loại button và [nút đóng](./wwwroot/components.html#close-button-states). Các bản xem trước dùng chung biến Bootstrap; mẫu Default hỗ trợ thử bằng chuột và phím Tab. [Typography](./wwwroot/components.html#typography) minh họa heading, body, label, chữ phụ, giá và text action.

## Tình trạng so với yêu cầu đồ án

Yêu cầu môn học sử dụng .NET Core MVC, Entity Framework và SQL Server. Bản hiện tại đã dùng EF Core/SQL Server; các phần còn cần triển khai/đối chiếu:

- Cấu hình connection string SQL Server của môi trường triển khai; không đưa secrets vào Git.
- Kiểm tra toàn bộ luồng với SQL Server thật và chuẩn bị ZIP project, SQL, video thuyết minh theo yêu cầu giảng viên.
