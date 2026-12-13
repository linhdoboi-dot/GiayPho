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

Các link này là **live local preview**, chỉ hoạt động khi ứng dụng kết nối được SQL Server và server đang chạy trên máy của bạn; repository hiện chưa được deploy lên hosting công khai. Admin cần đăng nhập để vào các trang quản trị.

Trên macOS có thể nhấp đúp [Chay-GiayPho.command](./Chay-GiayPho.command). Script ưu tiên SDK do dotnetup cài trong thư mục người dùng, sau đó dùng `dotnet` trên PATH. Nếu máy có nhiều SDK, chọn SDK 10 để chạy project.

Build:

```sh
dotnet build
```

Tài khoản demo (được tạo trong bảng SQL Server `Accounts` nếu chưa tồn tại):

- Admin: `admin@giaypho.local` / `Admin@123`
- Khách hàng 1: `customer1@giaypho.local` / `Customer@123`
- Khách hàng 2: `customer2@giaypho.local` / `Customer@123`

Khách hàng cũng có thể tạo tài khoản qua trang Đăng ký. Email, tên, role và password hash được lưu trong SQL Server; mật khẩu rõ không được lưu. Khi khởi động SQL Server database mới, ứng dụng nhập account từ `App_Data/users.json` (nếu có) khi bảng `Accounts` còn trống, sau đó tạo account demo còn thiếu. Đây là mật khẩu mẫu; hãy thay đổi/xóa tài khoản demo trước khi triển khai công khai.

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

Khi khởi động, EF Core tạo database/schema nếu chưa có; [Seed.sql](./Database/Seed.sql) được áp dụng idempotent để nạp **30 sản phẩm**, size và **10 đơn demo**. `UserStore` tạo 1 Admin và 2 khách hàng trong `Accounts` nếu chưa có, và hash mật khẩu trước khi lưu. Trên SQL Server mới, seed sẽ cho 30 product rows, mỗi row có một tên ảnh; các file ảnh mẫu được theo dõi trong Git.

Schema đầy đủ và quan hệ SQL Server được mô tả trong [Schema.sql](./Database/Schema.sql); ứng dụng tạo schema từ model EF Core bằng `EnsureCreated` khi khởi động. [Verify.sql](./Database/Verify.sql) kiểm tra số account, sản phẩm, ảnh tham chiếu và đơn hàng. Orders demo có đủ bốn trạng thái; seed không nhân đôi dữ liệu khi khởi động lại.

Xóa sản phẩm sẽ xóa size liên quan; chi tiết đơn giữ tên/giá sản phẩm dạng snapshot và ProductId thành NULL. SQL Server lưu đường dẫn ảnh, còn bytes ảnh được phục vụ từ `wwwroot/images` thay vì lưu BLOB. Mỗi sản phẩm mẫu có một ảnh riêng; ảnh admin tải lên là file riêng trong thư mục đó.

Database SQLite cũ trong `App_Data/products.db` **không tự động được nhập** vào SQL Server; sản phẩm/đơn hàng đã chỉnh sửa ở database cũ cần được export/import riêng nếu muốn giữ. Account từ `App_Data/users.json` được nhập một lần theo mô tả trên. SQL Server database không được commit lên Git. Hãy sao lưu SQL Server và các ảnh tải lên; [Verify.sql](./Database/Verify.sql) kiểm tra dữ liệu sau seed.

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
