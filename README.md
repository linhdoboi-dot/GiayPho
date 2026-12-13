# Giày Phố

Website bán giày dùng ASP.NET Core MVC (.NET 10), Bootstrap 5.3.3 và SQLite. Sản phẩm, tài khoản, đơn hàng và chi tiết đơn được lưu trong cùng database SQLite; ảnh là file tĩnh cục bộ có đường dẫn trong bảng sản phẩm.

## Chạy ứng dụng

Cần **.NET SDK 10**. Trong thư mục project:

```sh
dotnet restore
dotnet run --launch-profile http
```

Giữ cửa sổ Terminal mở khi sử dụng website. Nhấn `Ctrl+C` để dừng.

## Live preview

Sau khi chạy ứng dụng ở trên, nhấp để mở trang đang chạy:

- [Mở storefront](http://localhost:5000/)
- [Mở trang Admin](http://localhost:5000/Admin)
- [Mở quản lý đơn hàng](http://localhost:5000/Admin/Orders)
- [Mở báo cáo doanh thu](http://localhost:5000/Admin/Revenue)
- [Mở UI components](http://localhost:5000/components.html)

Các link này là **live local preview**, hoạt động khi server đang chạy trên máy của bạn; repository hiện chưa được deploy lên hosting công khai. Admin cần đăng nhập để vào các trang quản trị.

Trên macOS có thể nhấp đúp [Chay-GiayPho.command](./Chay-GiayPho.command). Script ưu tiên SDK do dotnetup cài trong thư mục người dùng, sau đó dùng `dotnet` trên PATH. Nếu máy có nhiều SDK, chọn SDK 10 để chạy project.

Build:

```sh
dotnet build
```

Tài khoản demo cục bộ (được tạo trong bảng `Accounts` nếu chưa tồn tại):

- Admin: `admin@giaypho.local` / `Admin@123`
- Khách hàng 1: `customer1@giaypho.local` / `Customer@123`
- Khách hàng 2: `customer2@giaypho.local` / `Customer@123`

Khách hàng cũng có thể tạo tài khoản qua trang Đăng ký. Email, tên, role và password hash được lưu trong SQLite; mật khẩu rõ không được lưu. Khi nâng cấp từ bản cũ, ứng dụng nhập tài khoản từ `App_Data/users.json` một lần nếu bảng `Accounts` còn trống; file JSON cũ được giữ nguyên làm bản sao, các lần đăng nhập/đăng ký sau dùng SQLite. Đây là mật khẩu mẫu để chạy local; hãy thay đổi/xóa tài khoản demo trước khi triển khai công khai.

## Chức năng hiện có

### Khách hàng

- Đăng ký, đăng nhập, đăng xuất bằng cookie authentication.
- Xem danh sách và chi tiết sản phẩm; **12 sản phẩm/trang**.
- Tìm theo tên; lọc theo thương hiệu, loại giày, size, khoảng giá và sản phẩm đang giảm giá.
- Sắp xếp giá tăng hoặc giảm; phân trang giữ các điều kiện đang dùng.
- Chọn size, thêm giỏ, tăng/giảm số lượng, xóa từng sản phẩm hoặc xóa giỏ. Giảm từ số lượng 1 chuyển thành thao tác xóa.
- Giỏ hàng lưu trong `sessionStorage` của trình duyệt. Khách chưa đăng nhập được chuyển tới đăng nhập khi thanh toán.
- Khi thanh toán demo, server kiểm tra sản phẩm/size/số lượng, tự lấy giá hiện tại từ database và lưu đơn cùng chi tiết vào SQLite. Giỏ hàng được xóa sau khi tạo đơn thành công.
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

Hiện sử dụng **SQLite qua Microsoft.Data.Sqlite**, chưa dùng Entity Framework hoặc SQL Server.

| Dữ liệu | Nơi lưu |
|---|---|
| Sản phẩm | `App_Data/products.db` |
| Size sản phẩm | Bảng `ProductSizes` trong cùng database |
| Đơn hàng và chi tiết | Bảng `Orders` và `OrderItems` trong cùng database |
| Tài khoản và role | Bảng `Accounts` trong `App_Data/products.db` |
| Đường dẫn ảnh sản phẩm | Cột `Products.Image` trong SQLite |
| Nội dung ảnh | File tĩnh trong [wwwroot/images](./wwwroot/images) |

Đã kiểm tra database local: **30 sản phẩm**, **30 tên ảnh riêng biệt** và không có sản phẩm thiếu đường dẫn ảnh; cả 30 file ảnh tương ứng đều tồn tại trong `wwwroot/images`. SQLite có **3 tài khoản** (1 Admin, 2 User/khách hàng) và các bảng đơn hàng. Kết quả kiểm tra được tạo sau khi ứng dụng khởi tạo database; database cá nhân không nằm trong Git.

Khi chạy ứng dụng, `ProductStore` tạo `Products`/`ProductSizes` và nạp 30 sản phẩm mẫu vào SQLite; mỗi dòng sản phẩm chứa một tên file ảnh trong cột `Products.Image`. `OrderStore` áp dụng [Orders.sql](./Database/Orders.sql) để tạo bảng `Accounts`, `Orders`, `OrderItems` và thêm 10 đơn demo gần ngày hiện tại. `UserStore` lưu/đọc account trong `Accounts`, đồng thời tạo bổ sung 1 admin và 2 khách hàng demo nếu chưa tồn tại. Các đơn mẫu có đủ bốn trạng thái và chi tiết sản phẩm. Seed idempotent, không tạo trùng khi khởi động lại.

Xóa sản phẩm sẽ xóa size liên quan; chi tiết đơn giữ tên/giá sản phẩm dạng snapshot. Database chứa thông tin và đường dẫn ảnh, còn bytes của ảnh được phục vụ từ thư mục web tĩnh thay vì lưu BLOB trong SQLite. `Database/Orders.sql` được nhúng vào ứng dụng và chạy khi khởi động. Schema sản phẩm và seed 30 dòng hiện được quản lý trong `Services/ProductStore.cs`/`Services/ProductSeed.cs`; account, product, order và order-item records đều được lưu trong cùng SQLite, chưa dùng Entity Framework hay SQL Server.

Các bước chuyển dữ liệu tự chạy theo `PRAGMA user_version`:

1. Khởi tạo schema và 30 sản phẩm mẫu.
2. Bổ sung thương hiệu còn trống hoặc “Chưa cập nhật” của sản phẩm mẫu, đối chiếu ID/tên/ảnh; giữ thương hiệu đã sửa.
3. Đổi danh mục “Lifestyle / Đi hằng ngày” thành “Lifestyle”.

Thương hiệu mẫu gồm Nike, Adidas, Puma, New Balance, Vans, Converse, Jordan và Khác. Dữ liệu giới tính cũ chưa xác định được giữ là “Chưa cập nhật” để sửa trong admin.

Database SQLite được loại khỏi Git; source code tự tạo schema, tài khoản demo, sản phẩm demo và đơn demo khi chạy trên máy mới. Chạy [Verify.sql](./Database/Verify.sql) để xem số account/sản phẩm/đơn và kiểm tra tham chiếu ảnh trong SQL; để kiểm tra bytes của ảnh, đối chiếu các giá trị `Products.Image` với các file trong `wwwroot/images`. Ảnh mẫu được theo dõi trong Git; ảnh admin tải lên là file riêng trong `wwwroot/images`. Để sao lưu hoặc chuyển máy, dừng ứng dụng rồi sao chép `App_Data/products.db` và ảnh đã tải lên. Không ghi đè database đang được sử dụng.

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

Yêu cầu môn học có thể yêu cầu .NET Core MVC, Entity Framework và SQL Server. Bản hiện tại dùng MVC và SQLite, nên cần xác nhận với giảng viên liệu SQLite có được chấp nhận. Các phần còn cần triển khai/đối chiếu:

- Nếu bắt buộc, chuyển lưu trữ sang Entity Framework/SQL Server và xác nhận quy trình nộp database.
- Kiểm tra toàn bộ luồng khách hàng/admin và chuẩn bị ZIP project, SQL, video thuyết minh theo yêu cầu giảng viên.
