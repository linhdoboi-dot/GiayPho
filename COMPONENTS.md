# Component giao diện Giày Phố

Cập nhật: 23/12/2026. [Xem gallery HTML](./wwwroot/components.html) tại `http://localhost:5000/components.html` khi chạy ứng dụng.

## Quy tắc triển khai

Dùng **Bootstrap 5.3.3** làm nền tảng cho component. Khi cần đổi màu, kích thước hoặc hình thức, mở rộng component Bootstrap bằng biến CSS, utility hoặc class bổ sung. Không dựng lại button, form control, modal, drawer hay accordion bằng CSS/JavaScript riêng.

- [Bootstrap CSS](./wwwroot/lib/bootstrap/dist/css/bootstrap.min.css) và [Bootstrap Bundle](./wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.min.js): lưu cục bộ, cùng phiên bản 5.3.3.
- [bootstrap-theme.css](./wwwroot/css/bootstrap-theme.css): tùy biến component Bootstrap, dùng chung cho cửa hàng, admin và gallery.
- [site.css](./wwwroot/css/site.css): bố cục trang, ảnh sản phẩm, typography và responsive.
- [catalog.js](./wwwroot/js/catalog.js): tìm kiếm trang chính khi nhấn Enter, không tự tìm khi gõ/ngừng gõ; bộ lọc nháp trong sidebar, đếm trước kết quả, chip lọc không chứa từ khóa, badge không đếm tìm kiếm và thao tác Xóa bộ lọc.
- [search-clear.js](./wwwroot/js/search-clear.js): nút Bootstrap btn-close cho mọi ô search; có nội dung thì hiện kể cả mất focus, ô trống thì ẩn; bấm để tải lại ngay mà không xóa bộ lọc khác.
- [admin-products.js](./wwwroot/js/admin-products.js): tìm/lọc sản phẩm khi bấm Áp dụng hoặc nhấn Enter; nhập tên/chọn dropdown chỉ thay đổi điều kiện nháp. Cập nhật bảng tại chỗ, URL, phân trang theo điều kiện đã áp dụng và Back/Forward.
- [password-toggle.js](./wwwroot/js/password-toggle.js): hiện/ẩn mật khẩu trong Bootstrap Input Group, cập nhật nhãn truy cập và trạng thái nút.
- [revenue-chart.js](./wwwroot/js/revenue-chart.js): Chart.js vẽ biểu đồ cột và tooltip; chuột/bàn phím mở đơn hàng, cảm ứng chạm một lần xem số liệu và lần nữa điều hướng; hủy instance và listener khi gallery thay dữ liệu. Thư viện [Chart.js 4.6.3](./wwwroot/lib/chartjs/chart.umd.js) và [giấy phép MIT](./wwwroot/lib/chartjs/LICENSE.md) lưu cục bộ.
- [site.js](./wwwroot/js/site.js): giỏ hàng, Toast và xác nhận xóa; Bootstrap quản lý mở/đóng, backdrop, bàn phím và focus của overlay. Xác nhận xóa dùng sự kiện ủy quyền để hoạt động cả sau khi cập nhật bảng.
- [Layout](./Views/Shared/_Layout.cshtml): nạp Bootstrap → theme → CSS bố cục; jQuery → Bootstrap Bundle → validation → JavaScript nghiệp vụ.

## Danh sách component

| Nhóm | Bootstrap được sử dụng | Nguồn triển khai |
|---|---|---|
| Nút chính | `btn btn-primary` | Lưu form, xem đơn hàng, lưu trạng thái, thanh toán, Áp dụng bộ lọc sản phẩm/đơn hàng admin; theme nền đen |
| Nút phụ | `btn btn-outline-secondary` | Giỏ hàng, mở lọc, xem doanh thu, hiện/ẩn mật khẩu |
| Nút nhấn thương hiệu | `btn btn-accent` | [Thêm giỏ hàng](./Views/Shared/_AddToCartButton.cshtml); variant dùng biến `--bs-btn-*` |
| Thao tác văn bản | `btn btn-link` | Sửa sản phẩm, hủy, Xóa bộ lọc; gạch dưới. Xóa hết giỏ hàng là thao tác riêng, không đổi tên theo bộ lọc |
| Nút xóa | `btn btn-link text-danger` | [Danh sách admin](./Views/Admin/Index.cshtml) |
| Kích thước nút | Nút nền/viền cao 54px, bo góc 12px; text action ôm chữ; ô size và cụm số lượng cao 40px | Dùng cỡ mặc định `.btn`; không có biến thể nút chữ nhỏ |
| Nút đóng | `btn-close` | Drawer, modal, toast; giữ icon và hành vi Bootstrap; gallery có đủ Default, Hover, Pressed, Focus, Disabled |
| Input, select, textarea | `form-control`, `form-select`, `form-label`, `form-text` | [Form admin](./Views/Admin/_ProductForm.cshtml), [đăng nhập](./Views/Auth/Login.cshtml), [đăng ký](./Views/Auth/Register.cshtml) |
| Mật khẩu | `input-group`, `form-control`, `btn btn-outline-secondary` | Mặc định `type="password"`, con mắt hiện/ẩn ở cả đăng nhập, đăng ký và xác nhận; [partial dùng chung](./Views/Shared/_PasswordToggle.cshtml) |
| Lỗi form | `invalid-feedback`, `text-danger` | Razor validation; class lỗi MVC được theme ánh xạ sang màu invalid của Bootstrap |
| Checkbox / radio | `form-check`, `form-check-input`, `form-check-label` | [Bộ lọc](./Views/Home/_CatalogFilters.cshtml), ghi nhớ đăng nhập |
| Chọn size | Cửa hàng: `btn-check` + `btn btn-outline-secondary`; admin: `form-check` + `form-check-input` + `form-check-label` | [Chi tiết](./Views/Home/Detail.cshtml), bộ lọc dùng ô size; [form admin](./Views/Admin/_ProductForm.cshtml) dùng checkbox chọn nhiều size |
| Size không có sẵn | `btn-check disabled` + `.size-option-unavailable` | Màu mờ, gạch ngang, không chọn được; trang chi tiết hiển thị size 36–44 và size có bán ngoài khoảng này. Size không thuộc danh sách có bán được vô hiệu hóa; chưa có dữ liệu tồn kho từng size |
| Drawer lọc | `offcanvas offcanvas-end`, Offcanvas JS | [Bộ lọc](./Views/Home/_CatalogFilters.cshtml); control liên kết với form GET bằng thuộc tính `form` |
| Nhóm lọc mở/đóng | `accordion`, `accordion-button`, `collapse` | Bộ lọc; Bootstrap Collapse quản lý trạng thái |
| Chip và số lượng | `badge`, `rounded-pill`, `btn-close` | Chỉ biểu diễn điều kiện lọc/sắp xếp; không tạo chip “Tìm: từ khóa”, badge không đếm từ khóa |
| Card | `card`, `card-body` | Sản phẩm, chi tiết, form, thống kê, tóm tắt giỏ, kết quả thanh toán |
| Giá và giảm giá | Typography + `badge text-bg-success` | [Partial giá](./Views/Shared/_PriceDisplay.cshtml); badge giảm giá chữ 14px |
| Danh sách | `list-group`, `list-group-item` | Dashboard, giỏ hàng, tên sản phẩm cần xóa |
| Bảng | `table`, `table-responsive`, `align-middle` | Bảng cao tự nhiên, cuộn theo trang. Khi heading vượt mép trên màn hình, bản sao heading bám đầu trang và dừng ở cuối bảng; nền heading kéo hết chiều ngang vùng nội dung, tên cột giữ căn theo bảng; đồng bộ chiều rộng cột/cuộn ngang. Bản sao ẩn với trình đọc màn hình; padding ô 20px; số lượng/tiền đơn hàng căn phải |
| Phân trang | `pagination`, `page-item`, `page-link`, `active`, `disabled` | [_Pagination](./Views/Shared/_Pagination.cshtml) dùng chung trang chủ, sản phẩm/đơn hàng admin. Bootstrap Pagination tùy biến bằng `--bs-pagination-*` trong [theme](./wwwroot/css/bootstrap-theme.css): nền trắng, border xám 1px, active xanh lime/chữ tối và viền xanh, nút tròn 40 × 40px, gap 8px; cả cụm `< 1 2 3 … >` sát phải; giữ bộ lọc khi chuyển trang |
| Điều hướng | `navbar`, `nav`, `nav-pills`, `nav-link` | Header và sidebar trong layout |
| Icon sidebar | SVG Tabler outline trong `nav-link` | 20px, nét 1.8px, `currentColor`; dashboard, giày, biên nhận, biểu đồ, về cửa hàng, đăng xuất đều cùng bộ |
| Thông tin khách hàng | `card card-body`, `dl`, Bootstrap Grid | Ba dòng nhãn–giá trị: Họ tên, Email, Thời gian đặt; nhãn xám, tên in đậm; màn hình nhỏ xếp dọc |
| Trạng thái đơn hàng | `card`, `form-select`, `btn-primary`, `badge rounded-pill` | Heading “Trạng thái đơn hàng”, không có label lặp; select dùng `aria-labelledby`; nút “Lưu trạng thái”; badge chữ 14px, bốn màu từ token Bootstrap |
| Doanh thu | `card`, Bootstrap Grid, `form-control`, `btn-primary`, `overflow-x-auto` | Ba tổng ngày/tháng/năm; biểu đồ cột dùng Chart.js trên canvas, 7 mốc gồm ngày chọn và 6 ngày trước; ngày 0 không có cột màu; trục tiền rút gọn, tooltip hiển thị số tiền đầy đủ |
| Tương tác biểu đồ | Chart.js tooltip, viền focus riêng cho cột khi dùng bàn phím | Hover/chạm xem ngày + số tiền; phím ← →/Home/End chọn ngày, Enter mở đơn hàng; ngày chọn dùng accent; animation 400ms, tắt với `prefers-reduced-motion` |
| Nền biểu đồ | Canvas trong suốt, đường lưới theo trục tiền | Ngày 0đ chỉ có mốc ngày, xem số tiền qua tooltip; không có khối nền dễ nhầm với cột doanh thu |
| Số lượng giỏ | `input-group input-group-sm`, `input-group-text`, `btn` | Mỗi ô 56 × 40px, cùng chiều rộng ô chọn size qua biến `--shoe-control-width`; JavaScript xử lý tăng/giảm số lượng |
| Thông báo | `alert`, text trạng thái và Toast | Dòng kết quả dùng mẫu 3 trạng thái bên dưới; trống không nền/viền, không lặp thông báo. Phản hồi cập nhật admin dùng Toast góc phải dưới, tự ẩn sau 5 giây |
| Toast | `toast`, `toast-header`, `toast-body`, Toast JS | Layout và thông báo thêm giỏ |
| Xác nhận xóa | `modal`, `modal-dialog`, `modal-content`, Modal JS | Danh sách admin; hiển thị tên/ID, giữ CSRF và chỉ gửi form khi xác nhận |

- [admin-orders.js](./wwwroot/js/admin-orders.js): bấm Áp dụng hoặc nhấn Enter để tìm/lọc; thay đổi field chỉ là điều kiện nháp. Cập nhật kết quả tại chỗ, giữ điều kiện đã áp dụng khi phân trang, hỗ trợ đặt lại ngay và Back/Forward.

- [admin-revenue.js](./wwwroot/js/admin-revenue.js): chọn ngày rồi bấm Xem báo cáo hoặc nhấn Enter mới cập nhật tổng doanh thu, biểu đồ và link đơn hàng tại chỗ. Đổi ngày chỉ là bản nháp, không gửi request; giữ trạng thái đang tải, hủy request cũ và Back/Forward.

## Tùy biến dùng chung

| Thuộc tính | Quy ước |
|---|---|
| Primary | Đen, hover xám đậm |
| Accent | Lime `#d3f457`; lựa chọn size đang chọn dùng cùng màu |
| Secondary | Trắng, viền trung tính |
| Thao tác xóa / trạng thái thành công | Xóa dùng `btn-link text-danger`; thành công dùng variant Bootstrap tương ứng |
| Text action | Dùng chung `.btn.btn-link`: chữ 16px, weight 600, width fit-content, height auto (một dòng 24px), padding 0 và border 0; radius 4px để vòng focus không tròn; gạch dưới 1px cách chữ 4px |
| Text đi cùng action | Dùng `.text-action-row`: text 16px weight 400, nút/link `.btn.btn-link` weight 600, gap 4px; áp dụng cho dòng kết quả/đặt lại, thông báo trống, banner admin và chuyển đăng nhập/đăng ký |
| Link Về quản trị | Text action trong banner Chế độ xem dùng màu xanh theo `--bs-alert-color`; hover/pressed dùng `--bs-alert-link-color`, giữ gạch dưới và focus Bootstrap |
| Thao tác sản phẩm | “Sửa” và “Xóa” trong `.admin-actions` cách nhau 16px |
| Form sản phẩm | Tiêu đề cách form 24px; form thêm và sửa `.card.admin-form` không viền, padding ngoài 0; field giữ padding ngang 20px |
| Field | Input và dropdown cao 54px, bo góc 12px, padding ngang 20px; dropdown chừa khoảng riêng cho mũi tên; label cách field 8px; textarea giữ chiều cao nhiều dòng |
| Trạng thái field | Nền trắng; hover viền xám `#92988E`; focus/nhấn viền tối; autofill giữ nền trắng; lỗi dùng viền đỏ và thông báo; không có vòng shadow ở input/select; disabled giữ trạng thái Bootstrap |
| Trạng thái button | Default, hover, active/nhấn, focus bàn phím và disabled dùng Bootstrap; focus vòng trung tính 3px, disabled opacity .45; text action đỏ đậm hơn khi hover/nhấn; gallery có 5 ô Default, Hover, Pressed, Focus và Disabled cho từng variant |
| Icon action / close | Vùng bấm 54px; icon xóa trong chip giữ 24px |
| Font | Be Vietnam Pro, fallback system sans-serif; chữ thường 400, text action Semibold 600, heading và chữ nhấn Semibold 600 |
| Heading trang quản lý | Sản phẩm, đơn hàng và doanh thu dùng `.admin-page-header`: dòng ngữ cảnh cách heading 8px, nút căn giữa với heading, cách bộ lọc 24px; trên điện thoại nút xuống dòng |
| Bộ lọc quản lý | Field mặc định chữ 16px, cao 54px, padding ngang 20px; gap 16px; kết quả và “Xóa bộ lọc” ở dưới field. Sản phẩm và đơn hàng bấm Áp dụng hoặc Enter để tìm/lọc; nút ở cột cuối trên desktop, xếp lại theo grid trên màn hình nhỏ |
| Bộ lọc đơn hàng | Thứ tự: mã đơn hàng, khách hàng, ngày tạo đơn, trạng thái; label dùng `visually-hidden`, ô tìm kiếm có placeholder; giữ label liên kết với field cho trình đọc màn hình |
| Sticky bảng quản trị | Search/filter cuộn theo trang, không sticky và không divider riêng. Chỉ heading bảng bám đầu màn hình sau khi cuộn khỏi vị trí ban đầu; giữ thẳng cột, nền/divider phủ hết vùng nội dung, bảng cao tự nhiên |
| Giỏ hàng và thành công | Dòng số sản phẩm/Xóa hết có divider bên dưới, cách nội dung 16px. Trang thanh toán thành công có body trắng toàn trang, khối thông báo và mã đơn không viền |
| Ô ngày | Chưa chọn ngày: chữ định dạng ngày dùng màu placeholder; đã chọn ngày: dùng màu chữ chính, tự cập nhật khi chọn hoặc xóa ngày |
| Thông tin đơn hàng | Dùng “Mã đơn hàng”, “Ngày tạo đơn” ở danh sách và chi tiết; dòng “Tổng đơn hàng” có nền xanh nhạt `#eef6d6`, số tiền 18px weight 600 |
| Card doanh thu | Tiêu đề gộp ngày/tháng/năm, chữ 16px weight 400 cùng màu chữ chính; số tiền weight 600, không lặp kỳ thống kê ở dòng dưới |
| Heading doanh thu | Tiêu đề bên trái; ô ngày 220px và nút Bootstrap Primary Xem báo cáo thành cụm sát bên phải, gap 12px; label ngày ẩn, màn hình hẹp xuống dòng và vẫn căn phải. Chỉ tải báo cáo khi bấm nút hoặc Enter; đổi ngày chưa cập nhật số liệu/biểu đồ/link đơn hàng. Text action Xem đơn hàng trong ngày nằm dưới số tiền trong card doanh thu ngày |
| Sidebar admin | Padding ngoài 12px, không margin ngoài; mục menu và cụm logo/tài khoản có padding ngang 8px; sticky và cao bằng viewport trên desktop; chữ menu weight 500, nav active xanh nhạt `#eef6d6` |
| Tài khoản sidebar | Đầu sidebar: logo, dấu gạch đứng và Trang quản trị cùng hàng. Tên user và Quản trị viên đặt ngay trên Về cửa hàng, cách nhau 4px; tên dài rút gọn và có tooltip. Divider cuối sidebar kéo sát hai mép, padding ngoài 12px, padding ngang nội dung 8px |

## Kết quả và hành vi lọc

### Pagination Bootstrap tùy chỉnh

- Giữ cấu trúc `nav > ul.pagination > li.page-item > .page-link`, trạng thái `active` / `disabled`; không dựng lại cơ chế component bằng thư viện khác.
- Chỉ dùng mũi tên `<` / `>` hai bên số trang, không có chữ Trước/Sau; vẫn có nhãn truy cập Trang trước/Trang sau và disabled ở hai đầu. Trang hiện tại có `aria-current="page"`. Cả cụm sát phải bằng Bootstrap `justify-content-end`; mọi nút tròn 40 × 40px, không giãn.
- Focus pagination không có vòng viền/shadow ngoài (`--bs-pagination-focus-box-shadow: none`); giữ bo góc nút, dùng nền xám nhạt để phân biệt focus. Trang đang chọn vẫn dùng màu xanh branding.
- Pagination có border như kiểu cũ: `--bs-pagination-border-width: 1px`; mặc định/hover/disabled dùng `var(--line)`, active dùng `#adc642`. Nút thường nền trắng, hover/focus xám nhạt, trang hiện tại nền xanh branding. Gallery dùng trực tiếp theme chung, không ghi đè màu hoặc border riêng.
- Không quá 10 trang thì hiện đủ số; nhiều hơn thì rút gọn quanh trang hiện tại, giữ trang đầu/cuối và dấu `…` không bấm được. Dưới 2 trang thì ẩn component.
- Dùng [PaginationViewModel](./Models/PaginationViewModel.cs) để tạo số trang và URL; mỗi trang truyền URL giữ điều kiện đã áp dụng. AJAX hiện có tiếp tục xử lý link Bootstrap, không thêm thư viện pagination.
- Mobile thiếu chỗ thì cuộn ngang, không xuống nhiều hàng. Sản phẩm 12 mục/trang; đơn hàng 10 mục/trang.

### Mẫu trạng thái dùng chung

Áp dụng cho trang chủ và các danh sách quản trị qua [_AdminListSummary](./Views/Shared/_AdminListSummary.cshtml). Trạng thái dựa trên điều kiện **đã áp dụng**, không phải field đang sửa nháp; số lượng đếm toàn bộ kết quả, không chỉ trang hiện tại.

| Trạng thái | Câu hiển thị phía trên lưới/bảng | Nút Xóa bộ lọc |
|---|---|---|
| Mới vào trang, chưa lọc | `Tổng cộng {soLuong} {tenDoiTuong}.` | Ẩn |
| Đang lọc, có kết quả | `Tìm thấy {soLuong} {tenDoiTuong}.` | Hiện |
| Đang lọc, 0 kết quả | `Không tìm thấy {tenDoiTuong} phù hợp.` | Hiện |

**Ngoại lệ trang chủ:** chưa tìm/lọc thì ẩn toàn bộ dòng tổng cộng và Xóa bộ lọc, kể cả khi phân trang. Sau khi xóa hết điều kiện thì ẩn lại. Truyền `ShowUnfilteredTotal = false` cho component; quản trị vẫn giữ dòng tổng cộng. Trang chủ hiển thị tối đa 12 đôi/trang, trang cuối chỉ hiển thị số đôi còn lại.

Tên đối tượng: **sản phẩm** trên trang chủ/quản lý sản phẩm; **đơn hàng** trên quản lý đơn hàng. Chỉ một dòng trạng thái, có dấu chấm cuối câu. Không có kết quả thì không hiển thị lưới/bảng, tiêu đề cột, viền hoặc phân trang; không thêm link “Xem tất cả sản phẩm” ở dòng khác.

### Phạm vi Xóa bộ lọc trên trang chủ

| Vị trí | Hành vi |
|---|---|
| Cạnh dòng kết quả | Xóa từ khóa, lọc và sắp xếp; về trang 1 và cập nhật ngay |
| Đầu drawer Lọc & Sắp xếp | Nhãn Xóa bộ lọc, không dùng Xóa tất cả; chỉ xóa điều kiện lọc/sắp xếp nháp, giữ từ khóa; bấm Xem N sản phẩm để áp dụng |

Badge và chip chỉ tính/hiện điều kiện lọc/sắp xếp. Ví dụ: chỉ tìm “cloud” thì badge và nhóm Lựa chọn đang dùng ẩn; tìm “cloud” kèm Size 38 thì badge là 1 và chỉ có chip Size 38. Từ khóa vẫn quyết định trạng thái đã lọc của dòng kết quả.

### Tương tác

- Ô search hiện nút × khi có nội dung, cả đang focus lẫn mất focus; chỉ ẩn khi ô trống. Nút dùng Bootstrap `btn-close`, cùng style/kích thước 24px như nút đóng chip; [search-clear.js](./wwwroot/js/search-clear.js) bổ sung nút vào Bootstrap `form-control`, ẩn dấu x native để không trùng và hỗ trợ bàn phím. Bấm × xóa riêng nội dung ô đó và tải kết quả ngay, về trang 1, giữ các dropdown/điều kiện lọc/sắp xếp. Trang chủ giữ bộ lọc đã áp dụng; quản trị giữ giá trị hiện chọn trong form và các ô search khác. Đang gõ bình thường vẫn chờ Enter/Áp dụng. Gallery dùng cùng script và theme với website.

- Ô search trang chủ, quản lý sản phẩm và đơn hàng vẫn dùng Bootstrap `form-control`; nút submit dùng `btn btn-primary`. Khi submit bằng Enter, ô search đang focus tự `blur()` bằng JavaScript chuẩn; không thay component Bootstrap. Đang gõ/ngừng gõ không tự tìm; Enter khi đang ghép ký tự tiếng Việt không gửi tìm kiếm hoặc bỏ focus. Trang chủ submit bằng Enter, sidebar dùng Xem N sản phẩm; quản trị dùng Enter hoặc Áp dụng, doanh thu dùng Enter hoặc Xem báo cáo.

- Trang chính dùng chung [_AdminListSummary](./Views/Shared/_AdminListSummary.cshtml) với quản trị, truyền controller Home, fragment san-pham và `ShowUnfilteredTotal = false`. Chưa lọc: ẩn toàn bộ dòng trạng thái; đã lọc có kết quả: “Tìm thấy N sản phẩm.”; đã lọc không có kết quả: “Không tìm thấy sản phẩm phù hợp.”, ẩn lưới/phân trang. Hai trạng thái đã lọc hiện “Xóa bộ lọc”; chỉ phân trang không làm hiện dòng trạng thái. Không lặp thông báo bên dưới. Nhập từ khóa rồi Enter mới tìm, về trang 1 và bỏ focus; giữ cơ chế áp dụng bộ lọc trong sidebar; 12 đôi/trang.
- Trong sidebar, lựa chọn chưa áp dụng chỉ cập nhật số đếm. Bấm “Xem N sản phẩm” mới thay danh sách; đóng sidebar sẽ hủy thay đổi nháp. Xóa chip ngoài sidebar cập nhật ngay.
- Badge trong nút “Lọc & Sắp xếp” chỉ đếm điều kiện lọc/sắp xếp đã áp dụng, không đếm từ khóa tìm kiếm. Chỉ tìm kiếm thì badge ẩn; từ khóa vẫn được tính khi xác định trạng thái kết quả và hiển thị “Xóa bộ lọc”.
- Chip bộ lọc không bao gồm “Tìm: từ khóa”, cả trong drawer và bên ngoài. Nếu chỉ có từ khóa, ẩn nhóm “Lựa chọn đang dùng” trong drawer. “Xóa bộ lọc” ở đầu drawer chỉ xóa điều kiện lọc/sắp xếp nháp và giữ từ khóa; nút cùng tên cạnh dòng kết quả bên ngoài xóa cả tìm kiếm và bộ lọc.
- Danh sách quản trị dùng chung [_AdminListSummary](./Views/Shared/_AdminListSummary.cshtml) và [AdminListSummaryViewModel](./Models/AdminListSummaryViewModel.cs). Chưa lọc: “Tổng cộng {soLuong} {tenDoiTuong}.”, ẩn “Xóa bộ lọc”. Đã lọc có kết quả: “Tìm thấy {soLuong} {tenDoiTuong}.”. Đã lọc không có kết quả: “Không tìm thấy {tenDoiTuong} phù hợp.”. Cả hai trạng thái đã lọc đều hiện “Xóa bộ lọc”. Chỉ có một dòng trạng thái phía trên bảng; không có dữ liệu thì ẩn bảng/viền/heading/phân trang, không thêm thông báo hoặc link trùng lặp ở dưới.
- Sản phẩm và đơn hàng chỉ tìm/lọc khi bấm Áp dụng hoặc Enter. Phân trang giữ điều kiện đã áp dụng; Xóa bộ lọc xóa điều kiện ngay và quay về trang 1. Tên đối tượng lấy theo trang: sản phẩm / đơn hàng; số lượng là toàn bộ kết quả, không phải số dòng trên trang.

Logo, hero, ảnh/giá sản phẩm, sidebar và lưới trang là phần bố cục/nội dung riêng. Chúng được phép có CSS bố cục, nhưng control bên trong phải dùng Bootstrap.

## Đã thay đổi

- Thay class nút tự dựng bằng các variant Bootstrap; hợp nhất text action và kích thước nút.
- Thay native dialog bằng Bootstrap Offcanvas/Modal; thay details/summary bằng Accordion/Collapse.
- Thống nhất input, chọn size, card, list, bảng, phân trang, alert và input group.
- Tách theme khỏi CSS bố cục, bỏ CSS component cũ và bổ sung jQuery cho client validation.
- Gallery dùng đúng tài nguyên CSS/JS của ứng dụng; dữ liệu thao tác trong gallery chỉ là mẫu.

## Đối chiếu tài liệu

[Buttons](https://getbootstrap.com/docs/5.3/components/buttons/), [Checks và radios](https://getbootstrap.com/docs/5.3/forms/checks-radios/), [Offcanvas](https://getbootstrap.com/docs/5.3/components/offcanvas/), [Modal](https://getbootstrap.com/docs/5.3/components/modal/).
