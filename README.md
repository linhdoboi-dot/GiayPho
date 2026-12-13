# Giày Phố

Website bán giày dùng ASP.NET Core MVC (.NET 10) và Bootstrap 5.3.3. Bản hiện tại phục vụ chạy local và demo giao diện khách hàng, quản trị sản phẩm.

## Chạy ứng dụng

Cần **.NET SDK 10**. Trong thư mục project:

```sh
dotnet restore
dotnet run --launch-profile http
```

Giữ cửa sổ Terminal mở khi sử dụng website. Nhấn `Ctrl+C` để dừng.

- Website: <http://localhost:5000>
- Quản trị: <http://localhost:5000/Admin>
- Component UI: <http://localhost:5000/components.html>

Trên macOS có thể nhấp đúp [Chay-GiayPho.command](./Chay-GiayPho.command). Script ưu tiên SDK do dotnetup cài trong thư mục người dùng, sau đó dùng `dotnet` trên PATH. Nếu máy có nhiều SDK, chọn SDK 10 để chạy project.

Build:

```sh
dotnet build
```

Tài khoản admin mẫu, được tạo khi chưa có dữ liệu tài khoản:

- Email: `admin@giaypho.local`
- Mật khẩu: `Admin@123`

Khách hàng tạo tài khoản qua trang Đăng ký. Dữ liệu tài khoản cục bộ được giữ qua các lần khởi động.

## Chức năng hiện có

### Khách hàng

- Đăng ký, đăng nhập, đăng xuất bằng cookie authentication.
- Xem danh sách và chi tiết sản phẩm; **12 sản phẩm/trang**.
- Tìm theo tên; lọc theo thương hiệu, loại giày, size, khoảng giá và sản phẩm đang giảm giá.
- Sắp xếp giá tăng hoặc giảm; phân trang giữ các điều kiện đang dùng.
- Chọn size, thêm giỏ, tăng/giảm số lượng, xóa từng sản phẩm hoặc xóa giỏ. Giảm từ số lượng 1 chuyển thành thao tác xóa.
- Giỏ hàng lưu trong `sessionStorage` của trình duyệt. Khách chưa đăng nhập được chuyển tới đăng nhập khi thanh toán.
- Trang kết quả thanh toán hiện là **demo**: tạo mã hiển thị và xóa giỏ; chưa lưu đơn hàng hoặc xử lý thanh toán thực tế.

### Quản trị

- Tổng quan và danh sách sản phẩm; thêm, sửa, xóa sản phẩm, tải ảnh.
- Tìm theo tên, lọc kết hợp thương hiệu/danh mục; **12 sản phẩm/trang**.
- Chọn thương hiệu, loại giày, giới tính bằng dropdown; chọn nhiều size bằng checkbox Bootstrap.
- Ảnh nằm một hàng riêng; giá gốc và giá bán nằm cùng hàng trên desktop.
- Xóa có Bootstrap Modal xác nhận, hiển thị tên sản phẩm in đậm và ID. Thông báo thêm/sửa/xóa dùng Toast, tự ẩn sau 5 giây.
- Kết quả lọc hiển thị “Tìm thấy X sản phẩm trong tổng số Y.”; **Đặt lại** nằm cạnh dòng này, xóa điều kiện và quay về trang 1.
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
| Tài khoản | `App_Data/users.json` |
| Ảnh sản phẩm | [wwwroot/images](./wwwroot/images) |

Database được tạo tự động, gồm `Products` và `ProductSizes`; xóa sản phẩm xóa các size liên quan. Có 30 sản phẩm mẫu, mỗi sản phẩm có ảnh. Seed chạy một lần trong transaction, không nạp đè sản phẩm đã sửa hoặc khôi phục sản phẩm đã xóa khi khởi động lại.

Các bước chuyển dữ liệu tự chạy theo `PRAGMA user_version`:

1. Khởi tạo schema và 30 sản phẩm mẫu.
2. Bổ sung thương hiệu còn trống hoặc “Chưa cập nhật” của sản phẩm mẫu, đối chiếu ID/tên/ảnh; giữ thương hiệu đã sửa.
3. Đổi danh mục “Lifestyle / Đi hằng ngày” thành “Lifestyle”.

Thương hiệu mẫu gồm Nike, Adidas, Puma, New Balance, Vans, Converse, Jordan và Khác. Dữ liệu giới tính cũ chưa xác định được giữ là “Chưa cập nhật” để sửa trong admin.

Các file database và tài khoản cục bộ được loại khỏi Git. Để sao lưu hoặc chuyển máy, dừng ứng dụng rồi sao chép dữ liệu trong `App_Data` và ảnh đã tải lên. Không ghi đè dữ liệu đang được sử dụng.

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

Yêu cầu môn học sử dụng .NET Core MVC, Entity Framework và SQL Server. Bản hiện tại **chưa hoàn tất yêu cầu đồ án**; các phần còn cần triển khai/đối chiếu:

- Chuyển lưu trữ sang Entity Framework và SQL Server; chuẩn bị file SQL tạo database để nộp.
- Bảo đảm dữ liệu nộp có 1 admin, 2 khách hàng và ít nhất 30 sản phẩm có ảnh.
- Lưu đơn hàng và chi tiết đơn khi thanh toán; quản lý theo ngày, xem chi tiết, cập nhật trạng thái đơn.
- Tính doanh thu ngày/tháng/năm và biểu đồ doanh thu 7 ngày theo ngày được chọn.
- Kiểm tra toàn bộ luồng khách hàng/admin và chuẩn bị ZIP project, SQL, video thuyết minh theo yêu cầu giảng viên.
