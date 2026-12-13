# Component giao diện Giày Phố

Cập nhật: 13/12/2026. [Xem gallery HTML](./wwwroot/components.html) tại `http://localhost:5000/components.html` khi chạy ứng dụng.

## Quy tắc triển khai

Dùng **Bootstrap 5.3.3** làm nền tảng cho component. Khi cần đổi màu, kích thước hoặc hình thức, mở rộng component Bootstrap bằng biến CSS, utility hoặc class bổ sung. Không dựng lại button, form control, modal, drawer hay accordion bằng CSS/JavaScript riêng.

- [Bootstrap CSS](./wwwroot/lib/bootstrap/dist/css/bootstrap.min.css) và [Bootstrap Bundle](./wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.min.js): lưu cục bộ, cùng phiên bản 5.3.3.
- [bootstrap-theme.css](./wwwroot/css/bootstrap-theme.css): tùy biến component Bootstrap, dùng chung cho cửa hàng, admin và gallery.
- [site.css](./wwwroot/css/site.css): bố cục trang, ảnh sản phẩm, typography và responsive.
- [site.js](./wwwroot/js/site.js): nghiệp vụ lọc, chip lựa chọn, giỏ hàng và xác nhận xóa; Bootstrap quản lý mở/đóng, backdrop, bàn phím và focus của overlay.
- [Layout](./Views/Shared/_Layout.cshtml): nạp Bootstrap → theme → CSS bố cục; jQuery → Bootstrap Bundle → validation → JavaScript nghiệp vụ.

## Danh sách component

| Nhóm | Bootstrap được sử dụng | Nguồn triển khai |
|---|---|---|
| Nút chính | `btn btn-primary` | Các form, tìm kiếm, thanh toán; theme nền đen |
| Nút phụ | `btn btn-outline-secondary` | Nút mở lọc |
| Nút nhấn thương hiệu | `btn btn-accent` | [Thêm giỏ hàng](./Views/Shared/_AddToCartButton.cshtml); variant dùng biến `--bs-btn-*` |
| Thao tác văn bản | `btn btn-link` | Sửa sản phẩm, hủy, đặt lại, xóa tất cả; gạch dưới |
| Nút xóa | `btn btn-link text-danger` | [Danh sách admin](./Views/Admin/Index.cshtml) |
| Kích thước nút | Cao 54px, bo góc 12px; ô size và cụm số lượng cao 40px | Dùng cỡ mặc định `.btn`; không có biến thể nút chữ nhỏ |
| Nút đóng | `btn-close` | Drawer, modal, toast; giữ icon và hành vi Bootstrap; gallery có đủ Default, Hover, Pressed, Focus, Disabled |
| Input, select, textarea | `form-control`, `form-select`, `form-label`, `form-text` | [Form admin](./Views/Admin/_ProductForm.cshtml), [đăng nhập](./Views/Auth/Login.cshtml), [đăng ký](./Views/Auth/Register.cshtml) |
| Lỗi form | `invalid-feedback`, `text-danger` | Razor validation; class lỗi MVC được theme ánh xạ sang màu invalid của Bootstrap |
| Checkbox / radio | `form-check`, `form-check-input`, `form-check-label` | [Bộ lọc](./Views/Home/_CatalogFilters.cshtml), ghi nhớ đăng nhập |
| Chọn size | Cửa hàng: `btn-check` + `btn btn-outline-secondary`; admin: `form-check` + `form-check-input` + `form-check-label` | [Chi tiết](./Views/Home/Detail.cshtml), bộ lọc dùng ô size; [form admin](./Views/Admin/_ProductForm.cshtml) dùng checkbox chọn nhiều size |
| Size không có sẵn | `btn-check disabled` + `.size-option-unavailable` | Màu mờ, gạch ngang, không chọn được; trang chi tiết hiển thị size 36–44 và size có bán ngoài khoảng này. Size không thuộc danh sách có bán được vô hiệu hóa; chưa có dữ liệu tồn kho từng size |
| Drawer lọc | `offcanvas offcanvas-end`, Offcanvas JS | [Bộ lọc](./Views/Home/_CatalogFilters.cshtml); control liên kết với form GET bằng thuộc tính `form` |
| Nhóm lọc mở/đóng | `accordion`, `accordion-button`, `collapse` | Bộ lọc; Bootstrap Collapse quản lý trạng thái |
| Chip và số lượng | `badge`, `rounded-pill`, `btn-close` | Chip được tạo từ lựa chọn hiện tại bằng JavaScript |
| Card | `card`, `card-body` | Sản phẩm, chi tiết, form, thống kê, tóm tắt giỏ, kết quả thanh toán |
| Giá và giảm giá | Typography + `badge text-bg-success` | [Partial giá](./Views/Shared/_PriceDisplay.cshtml) |
| Danh sách | `list-group`, `list-group-item` | Dashboard, giỏ hàng, tên sản phẩm cần xóa |
| Bảng | `table`, `table-responsive`, `align-middle` | Danh sách admin |
| Phân trang | `pagination`, `page-item`, `page-link`, `active` | [Cửa hàng](./Views/Home/Index.cshtml), [admin](./Views/Admin/Index.cshtml); ô tròn 40 × 40px, cách nhau 8px; 12 sản phẩm/trang |
| Điều hướng | `navbar`, `nav`, `nav-pills`, `nav-link` | Header và sidebar trong layout |
| Số lượng giỏ | `input-group input-group-sm`, `input-group-text`, `btn` | Mỗi ô 56 × 40px, cùng chiều rộng ô chọn size qua biến `--shoe-control-width`; JavaScript xử lý tăng/giảm số lượng |
| Thông báo | `alert` và variant trạng thái | Trạng thái rỗng và lỗi; kết quả thêm/sửa/xóa admin dùng Bootstrap Toast góc phải dưới, tự ẩn sau 5 giây, có nút đóng |
| Toast | `toast`, `toast-header`, `toast-body`, Toast JS | Layout và thông báo thêm giỏ |
| Xác nhận xóa | `modal`, `modal-dialog`, `modal-content`, Modal JS | Danh sách admin; hiển thị tên/ID, giữ CSRF và chỉ gửi form khi xác nhận |

## Tùy biến dùng chung

| Thuộc tính | Quy ước |
|---|---|
| Primary | Đen, hover xám đậm |
| Accent | Lime `#d3f457`; lựa chọn size đang chọn dùng cùng màu |
| Secondary | Trắng, viền trung tính |
| Thao tác xóa / trạng thái thành công | Xóa dùng `btn-link text-danger`; thành công dùng variant Bootstrap tương ứng |
| Text action | Dùng chung `.btn.btn-link`: chữ 16px, weight 700, cao 54px, padding ngang 0, padding dọc 10px, gạch dưới 1px cách chữ 4px |
| Field | Input và dropdown cao 54px, bo góc 12px, padding ngang 20px; dropdown chừa khoảng riêng cho mũi tên; label cách field 8px; textarea giữ chiều cao nhiều dòng |
| Trạng thái field | Nền trắng; hover viền xám `#92988E`; focus/nhấn viền tối; autofill giữ nền trắng; lỗi dùng viền đỏ và thông báo; không có vòng shadow ở input/select; disabled giữ trạng thái Bootstrap |
| Trạng thái button | Default, hover, active/nhấn, focus bàn phím và disabled dùng Bootstrap; focus vòng trung tính 3px, disabled opacity .45; text action đỏ đậm hơn khi hover/nhấn; gallery có 5 ô Default, Hover, Pressed, Focus và Disabled cho từng variant |
| Icon action / close | Vùng bấm 54px; icon xóa trong chip giữ 24px |
| Font | Be Vietnam Pro, fallback system sans-serif; chữ thường 400, chữ nhấn duy nhất Bold 700 |

Logo, hero, ảnh/giá sản phẩm, sidebar và lưới trang là phần bố cục/nội dung riêng. Chúng được phép có CSS bố cục, nhưng control bên trong phải dùng Bootstrap.

## Đã thay đổi

- Thay class nút tự dựng bằng các variant Bootstrap; hợp nhất text action và kích thước nút.
- Thay native dialog bằng Bootstrap Offcanvas/Modal; thay details/summary bằng Accordion/Collapse.
- Thống nhất input, chọn size, card, list, bảng, phân trang, alert và input group.
- Tách theme khỏi CSS bố cục, bỏ CSS component cũ và bổ sung jQuery cho client validation.
- Gallery dùng đúng tài nguyên CSS/JS của ứng dụng; dữ liệu thao tác trong gallery chỉ là mẫu.

## Đối chiếu tài liệu

[Buttons](https://getbootstrap.com/docs/5.3/components/buttons/), [Checks và radios](https://getbootstrap.com/docs/5.3/forms/checks-radios/), [Offcanvas](https://getbootstrap.com/docs/5.3/components/offcanvas/), [Modal](https://getbootstrap.com/docs/5.3/components/modal/).
