# Giày Phố

Website bán giày dùng ASP.NET Core MVC (.NET 10), Bootstrap 5.3.3, Entity Framework Core 10 và Microsoft SQL Server. Sản phẩm, tài khoản, đơn hàng và chi tiết đơn được lưu trong SQL Server; ảnh là file tĩnh cục bộ có đường dẫn trong bảng sản phẩm.

Field mật khẩu đăng nhập, đăng ký và xác nhận mật khẩu mặc định che ký tự; nút con mắt cho phép hiện/ẩn bằng chuột hoặc bàn phím. Component dùng Bootstrap Input Group và button Secondary. Admin xem storefront quay lại qua liên kết “Về quản trị” trong thanh chế độ xem.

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

Trên macOS có thể nhấp đúp [Chay-GiayPho.command](./Chay-GiayPho.command). Script ưu tiên SDK do dotnetup cài trong thư mục người dùng, sau đó dùng `dotnet` trên PATH. Nếu máy có nhiều SDK, chọn SDK 10 để chạy project.

Build:

```sh
dotnet build
```

## Chức năng hiện có

### Khách hàng

- Đăng ký, đăng nhập, đăng xuất bằng cookie authentication.
- Xem danh sách và chi tiết sản phẩm; **12 sản phẩm/trang**.
- Tìm theo tên; lọc theo thương hiệu, loại giày, size, khoảng giá và sản phẩm đang giảm giá.
- Trang chính: nhập từ khóa rồi **nhấn Enter mới tìm kiếm**; đang gõ hoặc ngừng gõ chưa tự tải dữ liệu. Kết quả cập nhật tại chỗ, về trang 1 và bỏ focus ô search sau khi submit. Trong sidebar, chọn điều kiện rồi bấm **Xem N sản phẩm** để áp dụng; đóng sidebar sẽ bỏ các thay đổi chưa áp dụng. Xóa chip điều kiện bên ngoài sidebar cập nhật kết quả ngay. URL giữ điều kiện để chia sẻ và dùng Back/Forward.
- Trang chủ chưa lọc **ẩn dòng tổng cộng và Xóa bộ lọc**; lọc có kết quả hiện **“Tìm thấy N sản phẩm.”**; lọc không có kết quả hiện **“Không tìm thấy sản phẩm phù hợp.”** và ẩn lưới/phân trang. Hai trạng thái đã lọc đều hiện **Xóa bộ lọc** cạnh thông báo; bấm để xóa tìm kiếm/bộ lọc, trả sắp xếp về mặc định và danh sách về trang 1 ngay tại chỗ, ẩn lại dòng trạng thái. Mỗi trang tối đa **12 đôi**, trang cuối hiển thị số đôi còn lại. Phân trang đơn thuần không làm hiện dòng trạng thái.
- Sắp xếp giá tăng hoặc giảm; phân trang giữ các điều kiện đang dùng.
- Chọn size, thêm giỏ, tăng/giảm số lượng, xóa từng sản phẩm hoặc xóa giỏ. Giảm từ số lượng 1 chuyển thành thao tác xóa.
- Giỏ hàng lưu trong `sessionStorage` của trình duyệt. Khách chưa đăng nhập được chuyển tới đăng nhập khi thanh toán.
- Khi thanh toán demo, server kiểm tra sản phẩm/size/số lượng, tự lấy giá hiện tại từ SQL Server và lưu đơn cùng chi tiết. Giỏ hàng được xóa sau khi tạo đơn thành công.
- Đây chưa phải cổng thanh toán thật: đơn mới được tạo ở trạng thái **Mới**, không có thu tiền trực tuyến.

### Quản trị

- Sau khi Admin đăng nhập hoặc mở `/Admin`, màn hình mặc định là **Doanh thu**. Không còn trang Tổng quan riêng.
- Sidebar có các tab theo thứ tự **Doanh thu**, **Sản phẩm**, **Đơn hàng**; các thao tác **Về cửa hàng** và **Đăng xuất** ở cuối sidebar.
- Sidebar dùng cùng bộ [Tabler Icons](https://tabler.io/icons), dạng outline: `chart-line` cho Doanh thu, `shoe` cho Sản phẩm, `receipt` cho Đơn hàng, `arrow-up-right` cho Về cửa hàng và `logout` cho Đăng xuất. Cùng kích thước 20px, nét 1.8px, màu kế thừa từ Nav (mặc định xám, hover/active tối).
- Tìm theo tên, lọc kết hợp thương hiệu/danh mục; **12 sản phẩm/trang**.
- Trang quản lý sản phẩm: nhập tên hoặc chọn thương hiệu/danh mục rồi bấm **Áp dụng** (hoặc nhấn Enter) để tìm/lọc; thay đổi field chưa tự cập nhật kết quả. Bảng và số kết quả cập nhật tại chỗ; áp dụng điều kiện hoặc Xóa bộ lọc quay về trang 1. Phân trang dùng điều kiện đã áp dụng, không dùng các thay đổi chưa áp dụng; URL và Back/Forward giữ điều kiện đang dùng. Trang Đơn hàng dùng cùng behavior; Doanh thu dùng nút **Xem báo cáo** cạnh ô ngày.
- Chọn thương hiệu, loại giày, giới tính bằng dropdown; chọn nhiều size bằng checkbox Bootstrap.
- Ảnh nằm một hàng riêng; giá gốc và giá giảm nằm cùng hàng trên desktop. Giá giảm có thể để trống hoặc nhập 0 nếu sản phẩm không giảm; khi lưu, giá bán được đặt bằng giá gốc.
- Xóa có Bootstrap Modal xác nhận, hiển thị tên sản phẩm in đậm và ID. Thông báo thêm/sửa/xóa dùng Toast, tự ẩn sau 5 giây.
- Các danh sách quản trị dùng chung component [dòng trạng thái](./Views/Shared/_AdminListSummary.cshtml): chưa lọc hiện **“Tổng cộng {soLuong} {tenDoiTuong}.”** và ẩn **Xóa bộ lọc**; đã lọc có kết quả hiện **“Tìm thấy {soLuong} {tenDoiTuong}.”**; đã lọc không có kết quả hiện **“Không tìm thấy {tenDoiTuong} phù hợp.”**. Hai trạng thái đã lọc đều hiện **Xóa bộ lọc**, xóa điều kiện ngay và quay về trang 1.
- Khi không có kết quả, ẩn toàn bộ bảng (gồm tiêu đề cột, viền và phân trang); chỉ giữ một dòng trạng thái phía trên bảng, không lặp thông báo hay link xem tất cả ở dưới. Tên đối tượng là “sản phẩm” hoặc “đơn hàng” theo trang.
- Khi Admin xem storefront, liên kết **Về quản trị** trong thanh chế độ xem mở trang Doanh thu mặc định.
- Đơn hàng: nhập mã đơn/khách hàng, chọn ngày/trạng thái rồi bấm **Áp dụng** hoặc nhấn Enter để tìm/lọc; thay đổi field chưa tự cập nhật kết quả. Không có kết quả thì ẩn bảng, hiện “Không tìm thấy đơn hàng phù hợp.”. Xem danh sách/chi tiết và đổi trạng thái giữa Mới, Đã giao, Đã thanh toán, Đã hủy. Danh sách có 10 đơn/trang, phân trang bên phải và giữ điều kiện đã áp dụng; áp dụng bộ lọc mới về trang 1, dòng tổng đếm toàn bộ kết quả phù hợp. Xóa bộ lọc xóa lọc ngay; URL và Back/Forward giữ điều kiện đang dùng.
- UI đơn hàng dùng cùng heading, field/button 54px và bảng padding 20px với quản lý sản phẩm. Bộ lọc ngày dùng Bootstrap Grid; số lượng/tiền căn phải, trạng thái dùng Badge nền nhạt từ token Bootstrap. Phản hồi cập nhật trạng thái dùng Toast tự ẩn sau 5 giây.
- Doanh thu: chọn ngày để xem tổng ngày/tháng/năm và biểu đồ doanh thu 7 ngày kết thúc ở ngày đó. Doanh thu tính các đơn **Đã thanh toán** và **Đã giao**; loại trừ Mới và Đã hủy.
- Heading Doanh thu: tiêu đề bên trái; ô chọn ngày và nút **Xem báo cáo** nằm thành cụm sát phải, cách nhau 12px; màn hình nhỏ xuống dòng, vẫn căn phải.
- Các trang quản lý sản phẩm, đơn hàng và doanh thu dùng chung bố cục heading/nút; field chữ 16px, cao 54px, padding ngang 20px và gap 16px. Kết quả lọc và “Xóa bộ lọc” của các danh sách nằm dưới field; tiền trong bảng căn phải.
- Dòng text kèm hành động dùng `.text-action-row`, khoảng cách 4px: nội dung thường 400, text button 600, cùng cỡ 16px. Áp dụng trên cửa hàng, quản trị, banner chế độ xem và chuyển đăng nhập/đăng ký.
- Trang doanh thu: chọn ngày rồi bấm **Xem báo cáo** cạnh ô ngày (hoặc nhấn Enter) để cập nhật tổng doanh thu và biểu đồ; đổi ngày chưa tự tải báo cáo. Khi chưa bấm, số liệu, biểu đồ và link đơn hàng vẫn thuộc ngày báo cáo đã xem. Có trạng thái đang tải và hỗ trợ Back/Forward; tiêu đề card gộp kỳ thống kê (ví dụ “Doanh thu ngày 19/12/2026”), chữ thường 400; số tiền nhấn ở mức 600. Tổng tháng/năm tính toàn bộ tháng/năm chứa ngày được chọn. Biểu đồ luôn có 7 mốc từ ngày báo cáo trừ 6 ngày đến ngày báo cáo, cuộn ngang khi màn hình hẹp. Ngày bằng 0 không vẽ cột màu; cả 7 ngày bằng 0 có thông báo và vẫn giữ đủ mốc ngày.
- Biểu đồ cột dùng **Chart.js 4.6.3**, lưu cục bộ trong dự án, với tooltip khi hover/focus; bấm mở đơn hàng đúng ngày. Trên điện thoại, chạm lần đầu xem số liệu, chạm lần nữa mở đơn hàng. Dùng phím ← → chọn ngày, Enter mở đơn hàng. Ngày chọn dùng accent, ngày khác xanh nhạt; animation cột nhẹ và tắt khi người dùng bật giảm chuyển động.
- Khi admin xem storefront: có Giỏ hàng ở ngoài cùng bên phải, ẩn Đăng xuất trên top nav; thao tác mua trong trang chi tiết bị vô hiệu hóa. Đăng xuất vẫn nằm trong sidebar quản trị.

## Bộ lọc và dữ liệu size

“Lọc & Sắp xếp” mở Bootstrap Offcanvas bên phải. Accordion chứa các nhóm lọc; lựa chọn hiện thành chip có thể xóa riêng, không tạo chip cho từ khóa tìm kiếm. “Xóa bộ lọc” trong bảng xóa lựa chọn lọc/sắp xếp, giữ nguyên từ khóa; “Xem N sản phẩm” áp dụng bộ lọc và cập nhật danh sách tại chỗ. Đóng bằng X, Esc hoặc nền che khôi phục các lựa chọn trước khi mở. Nút “Xóa bộ lọc” bên ngoài cạnh dòng kết quả vẫn xóa cả tìm kiếm và bộ lọc.

Thương hiệu, loại giày và size cho chọn nhiều. Trong cùng một nhóm, sản phẩm chỉ cần khớp một lựa chọn; giữa các nhóm, sản phẩm phải khớp tất cả điều kiện. Giới tính lưu trong quản trị, chưa dùng làm bộ lọc storefront.

Khoảng giá tính theo giá bán, bao gồm hai đầu. Sản phẩm đang giảm giá khi giá bán nhỏ hơn giá gốc. Áp dụng bộ lọc trở về trang 1; phân trang giữ bộ lọc và sắp xếp. Khi không có kết quả, **Xóa bộ lọc** đưa về danh sách đầy đủ.

Size hiện là **danh sách size có bán**, chưa có tồn kho từng size. Admin chọn size từ 30–50. Trang chi tiết hiển thị dải 36–44 cùng những size có bán ngoài dải này; size không có sẵn bị làm mờ, gạch ngang và không chọn được. Không suy diễn danh sách size thành số lượng tồn kho.

## Lưu trữ dữ liệu

Ứng dụng dùng **Entity Framework Core 10 với SQL Server provider** (`Microsoft.EntityFrameworkCore.SqlServer`). `GiayPhoDbContext` ánh xạ các entity vào database SQL Server được chọn trong connection string `ConnectionStrings:GiayPho`.

Project đáp ứng yêu cầu Entity Framework bằng cách dùng **EF Core làm ORM**: các lớp entity trong `Data/Entities.cs` mô tả dữ liệu; `GiayPhoDbContext` cấu hình bảng, khóa, quan hệ, index và ràng buộc; các store thao tác với SQL Server thông qua `DbContext`/LINQ thay vì tự ghép câu SQL cho nghiệp vụ CRUD. `Program.cs` đăng ký EF Core SQL Server provider và khởi tạo schema/dữ liệu demo khi ứng dụng bắt đầu.

| Dữ liệu | Nơi lưu |
|---|---|
| Sản phẩm | Bảng `dbo.Products` trong SQL Server |
| Size sản phẩm | Bảng `dbo.ProductSizes` trong cùng database |
| Đơn hàng và chi tiết | Bảng `dbo.Orders` và `dbo.OrderItems` |
| Tài khoản và role | Bảng `dbo.Accounts` |
| Đường dẫn ảnh sản phẩm | Cột `dbo.Products.Image` |
| Nội dung ảnh | File tĩnh trong [wwwroot/images](./wwwroot/images) |

Tài khoản demo để đăng nhập:

- **Admin:** `admin@giaypho.local` / `Admin@123`
- **Khách hàng 1:** `customer1@giaypho.local` / `Customer@123`
- **Khách hàng 2:** `customer2@giaypho.local` / `Customer@123`

Trên database mới, ứng dụng tạo ba tài khoản này nếu email tương ứng chưa có trong `dbo.Accounts`; mật khẩu được hash trước khi lưu. Khởi động lại không đặt lại mật khẩu, ghi đè hoặc xóa account hiện hữu. Đây là tài khoản demo; hãy đổi mật khẩu trước khi triển khai công khai.

Khách hàng cũng có thể đăng ký thêm tài khoản. Email, tên, role và password hash được lưu trong SQL Server; mật khẩu rõ không được lưu.

### Dữ liệu demo và khởi tạo

Trên một database mới, ứng dụng tạo schema SQL Server từ model EF Core rồi khởi tạo dữ liệu mẫu:

- **30 sản phẩm** và size tương ứng; mỗi sản phẩm có một tên file ảnh trong `Products.Image`.
- **10 đơn demo** cùng chi tiết đơn, trải trên các trạng thái để minh họa quản trị và doanh thu.
- **3 tài khoản demo** trong `Accounts`: 1 Admin và 2 khách hàng. Password được hash trước khi lưu.

`[Seed.sql](https://github.com/linhdoboi-dot/GiayPho/blob/main/Database/Seed.sql)` chỉ thêm sản phẩm khi bảng `Products` trống và chỉ thêm đơn khi bảng `Orders` trống. Ba tài khoản demo chỉ được thêm nếu email tương ứng chưa tồn tại. Ứng dụng có thể kiểm tra/chạy các bước khởi tạo khi start, nhưng **không xóa dữ liệu, không ghi đè sản phẩm/đơn/account đã có, và không nhân bản các dòng demo mỗi lần chạy**. Sau lần khởi tạo đầu tiên, thay đổi và đơn mới được lưu bền vững trong SQL Server. Không xóa database để “reset” nếu cần giữ dữ liệu.

Database SQL Server đã khởi tạo trước đó sẽ được bổ sung khách hàng thứ hai nếu email demo đó chưa có; các tài khoản hiện tại không bị xóa hoặc sửa mật khẩu. Trên database mới có ba tài khoản demo: Admin và hai khách hàng ở trên.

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

Ô search hiện nút **× khi có nội dung**, dù đang focus hay mất focus; **chỉ ẩn khi ô trống**. Nút dùng Bootstrap `btn-close`, cùng style nút đóng chip và hỗ trợ bàn phím. Bấm × xóa riêng từ khóa ô đó và tải lại ngay, về trang 1; giữ nguyên dropdown, bộ lọc/sắp xếp và các ô tìm kiếm khác. Trang chủ giữ bộ lọc đã áp dụng; quản trị dùng các giá trị hiện chọn trong form. Không phải bấm Enter/Áp dụng sau khi bấm ×.

Các ô search trang chủ, quản lý sản phẩm và đơn hàng dùng Bootstrap `form-control`; nhấn Enter để tìm kiếm sẽ tự bỏ focus khỏi ô search. Phần tương tác này dùng JavaScript chuẩn `blur()`, không thay component Bootstrap. Không tự tìm khi gõ; Enter khi đang ghép ký tự tiếng Việt không gửi tìm kiếm hoặc bỏ focus.

Dùng **Bootstrap 5.3.3 lưu cục bộ**. Component mới phải dựa trên Bootstrap và tùy biến từ component gốc.

| Nguồn | Vai trò |
|---|---|
| [bootstrap-theme.css](./wwwroot/css/bootstrap-theme.css) | Theme, biến CSS và trạng thái của component Bootstrap |
| [site.css](./wwwroot/css/site.css) | Bố cục trang, responsive, ảnh và typography theo ngữ cảnh |
| [site.js](./wwwroot/js/site.js) | Nghiệp vụ bộ lọc, giỏ hàng, Toast và xác nhận xóa |
| [catalog.js](./wwwroot/js/catalog.js) | Tìm kiếm trang chủ bằng Enter; bộ lọc nháp, chip/badge, phân trang và Xóa bộ lọc |
| [search-clear.js](./wwwroot/js/search-clear.js) | Nút × của ô search: hiện khi có nội dung, xóa riêng từ khóa và tải lại ngay, giữ bộ lọc |
| [_AdminListSummary.cshtml](./Views/Shared/_AdminListSummary.cshtml) | Dòng trạng thái kết quả dùng chung; trang chủ ẩn tổng cộng khi chưa lọc |
| [_Pagination.cshtml](./Views/Shared/_Pagination.cshtml) | Bootstrap Pagination dùng chung, nút tròn có viền và mũi tên hai bên, cả cụm căn phải |
| [COMPONENTS.md](./COMPONENTS.md) | Kiểm kê component và quy ước bảo trì |
| [Gallery HTML](./wwwroot/components.html) | Mẫu UI dùng chung CSS/Bootstrap với ứng dụng; không sửa dữ liệu thật |

- Typography ngay sau Theme trong gallery: font Be Vietnam Pro; nội dung thường **400**, mức chữ nhấn duy nhất **Semibold 600**.
- Button cao **54px**, radius **12px**. Primary nền đen; Accent xanh lime; Secondary có viền; text action gạch dưới, **padding ngang 0**; thao tác xóa dùng text đỏ.
- Input và dropdown cao **54px**, nền trắng, radius **12px**, padding ngang **20px**; dropdown chừa khoảng cho mũi tên. Label cách field **8px**; textarea giữ nhiều dòng.
- Field hover viền xám, focus viền tối, lỗi viền đỏ kèm thông báo; không có vòng shadow ngoài input/select. Autofill giữ nền trắng.
- Ô size và từng ô trong cụm số lượng: **56 × 40px**. Chữ size không in đậm; dấu cộng/trừ **20px**.
- Badge số lượng giỏ hàng/bộ lọc: hình tròn **32px**, nền xanh, chữ tối.
- Pagination: **Bootstrap Pagination** tùy biến bằng biến CSS; cả cụm **`< 1 2 3 … >` căn sát phải**, nút **tròn 40 × 40px**, gap **8px**, **nền trắng, border xám 1px** như kiểu cũ; active **xanh lime branding/chữ tối, border xanh**. Hover/focus nền xám nhạt, không shadow ngoài. Giữ bộ lọc khi chuyển trang, hai mũi tên disabled ở đầu/cuối, nhiều trang có dấu `…`; thiếu chỗ thì cuộn ngang. Gallery dùng cùng theme, không ghi đè màu/viền riêng.
- Chip bộ lọc cao **40px**, chữ và nút đóng căn giữa. Drawer lọc nền trắng.
- Nền nội dung admin và toàn bộ body trang đăng nhập màu trắng. Sidebar admin cao theo viewport trên desktop; mục đang chọn xanh nhạt.
- Ô bảng sản phẩm admin có padding **20px**. Form tạo/sửa sản phẩm không có viền khung ngoài.
- Toast padding **20px**; heading và nút đóng được căn giữa. Trạng thái giỏ trống/không có kết quả không có nền và viền.

Gallery có 5 ô **Default, Hover, Pressed, Focus, Disabled** cho từng loại button và [nút đóng](./wwwroot/components.html#close-button-states). Các bản xem trước dùng chung biến Bootstrap; mẫu Default hỗ trợ thử bằng chuột và phím Tab. [Typography](./wwwroot/components.html#typography) minh họa heading, body, label, chữ phụ, giá và text action.

## Tình trạng so với yêu cầu đồ án

Yêu cầu môn học sử dụng .NET Core MVC, Entity Framework và SQL Server. Bản hiện tại đã dùng EF Core/SQL Server; các phần còn cần triển khai/đối chiếu:

- Cấu hình connection string SQL Server của môi trường triển khai; không đưa secrets vào Git.
- Kiểm tra toàn bộ luồng với SQL Server thật và chuẩn bị ZIP project, SQL, video thuyết minh theo yêu cầu giảng viên.
