# Use Case Nghiệp Vụ UrbanStep

## Actor

- **Anonymous**: Người dùng chưa đăng nhập.
- **Customer**: Khách hàng đã đăng nhập.
- **Admin**: Quản trị viên hệ thống.

## Ghi chú phạm vi

- Chức năng đăng nhập nghiệp vụ chỉ xét **Google** và **Facebook**.
- Không đưa local login, đăng ký local, OTP, xác thực email, refresh token/JWT vào sơ đồ use case nghiệp vụ.
- Không đưa tác vụ hệ thống tự động vào sơ đồ use case.
- Mỗi gạch đầu dòng là một use case riêng.
- Use case được đặt trong package đúng miền nghiệp vụ; ví dụ lịch sử đơn hàng thuộc **Quản Lý Đơn Hàng**, không thuộc hồ sơ khách hàng.

---

## Package: Quản Lý Đăng Nhập

**Actor tham gia:** Anonymous, Customer, Admin.

**Mục đích nghiệp vụ:** Cho phép người dùng vào hệ thống bằng tài khoản mạng xã hội và thoát khỏi phiên làm việc.

### Anonymous có thể

- Đăng nhập bằng Google.
- Đăng nhập bằng Facebook.

### Customer có thể

- Đăng xuất.

### Admin có thể

- Đăng xuất.

---

## Package: Quản Lý Tài Khoản

**Actor tham gia:** Admin, Customer.

**Mục đích nghiệp vụ:** Quản lý thông tin tài khoản đăng nhập, vai trò và trạng thái hoạt động của tài khoản.

### Customer có thể

- Xem thông tin tài khoản của mình.

### Admin có thể

- Xem danh sách tài khoản.
- Tìm kiếm tài khoản.
- Lọc tài khoản theo vai trò.
- Xem chi tiết tài khoản.
- Tạo tài khoản.
- Sửa tài khoản.
- Xóa tài khoản.
- Khóa tài khoản.
- Mở khóa tài khoản.
- Xem thông tin khóa tài khoản.

---

## Package: Quản Lý Hồ Sơ Khách Hàng

**Actor tham gia:** Admin, Customer.

**Mục đích nghiệp vụ:** Quản lý thông tin cá nhân, địa chỉ liên hệ và thông tin thành viên của khách hàng.

### Customer có thể

- Xem hồ sơ cá nhân.
- Cập nhật thông tin cá nhân.
- Xem điểm thành viên.
- Xem hạng thành viên.

### Admin có thể

- Xem danh sách khách hàng.
- Tạo hồ sơ khách hàng.
- Xem chi tiết hồ sơ khách hàng.
- Sửa hồ sơ khách hàng.
- Xóa hồ sơ khách hàng.
- Đối soát điểm thành viên.

---

## Package: Quản Lý Danh Mục

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Phân loại sản phẩm để người mua dễ tìm kiếm và Admin dễ quản lý danh mục hàng hóa.

### Anonymous có thể

- Xem danh sách danh mục.
- Lọc sản phẩm theo danh mục.

### Customer có thể

- Xem danh sách danh mục.
- Lọc sản phẩm theo danh mục.

### Admin có thể

- Xem danh sách danh mục.
- Tìm kiếm danh mục.
- Xem chi tiết danh mục.
- Tạo danh mục.
- Sửa danh mục.
- Xóa danh mục.

---

## Package: Quản Lý Nhà Cung Cấp

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Quản lý thương hiệu/nhà cung cấp của sản phẩm và hỗ trợ người mua lọc sản phẩm theo nguồn cung.

### Anonymous có thể

- Xem danh sách nhà cung cấp.
- Lọc sản phẩm theo nhà cung cấp.

### Customer có thể

- Xem danh sách nhà cung cấp.
- Lọc sản phẩm theo nhà cung cấp.

### Admin có thể

- Xem danh sách nhà cung cấp.
- Tạo nhà cung cấp.
- Sửa nhà cung cấp.
- Xóa nhà cung cấp.

---

## Package: Quản Lý Sản Phẩm

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Quản lý vòng đời sản phẩm và cho phép người mua tra cứu, xem thông tin sản phẩm.

### Anonymous có thể

- Xem trang chủ.
- Xem sản phẩm mới.
- Xem sản phẩm bán chạy.
- Tìm kiếm sản phẩm.
- Lọc sản phẩm.
- Xem chi tiết sản phẩm.

### Customer có thể

- Xem trang chủ.
- Xem sản phẩm mới.
- Xem sản phẩm bán chạy.
- Tìm kiếm sản phẩm.
- Lọc sản phẩm.
- Xem chi tiết sản phẩm.

### Admin có thể

- Xem danh sách sản phẩm.
- Tìm kiếm sản phẩm.
- Lọc sản phẩm theo trạng thái.
- Tạo sản phẩm.
- Xem chi tiết sản phẩm.
- Sửa sản phẩm.
- Xóa mềm sản phẩm.
- Xem danh sách sản phẩm đã xóa.
- Khôi phục sản phẩm.
- Xóa vĩnh viễn sản phẩm.

---

## Package: Quản Lý Mô Tả Sản Phẩm

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Quản lý phần mô tả/tổng quan giúp người mua hiểu rõ thông tin sản phẩm.

### Anonymous có thể

- Xem mô tả sản phẩm.

### Customer có thể

- Xem mô tả sản phẩm.

### Admin có thể

- Xem mô tả sản phẩm.
- Tạo mô tả sản phẩm.
- Sửa mô tả sản phẩm.
- Xóa mô tả sản phẩm.

---

## Package: Quản Lý Biến Thể Sản Phẩm

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Quản lý các phiên bản cụ thể của sản phẩm như size, màu, SKU, trạng thái và tồn kho.

### Anonymous có thể

- Xem biến thể sản phẩm.
- Chọn biến thể sản phẩm.

### Customer có thể

- Xem biến thể sản phẩm.
- Chọn biến thể sản phẩm.

### Admin có thể

- Xem danh sách biến thể sản phẩm.
- Tạo biến thể sản phẩm.
- Cập nhật thông tin biến thể sản phẩm.
- Xóa biến thể sản phẩm.

---

## Package: Quản Lý Ảnh Biến Thể

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Quản lý hình ảnh hiển thị theo từng biến thể hoặc theo tùy chọn sản phẩm.

### Anonymous có thể

- Xem ảnh biến thể.

### Customer có thể

- Xem ảnh biến thể.

### Admin có thể

- Xem danh sách ảnh biến thể.
- Tạo ảnh biến thể.
- Sửa ảnh biến thể.
- Xóa ảnh biến thể.
- Xem ảnh dùng chung theo tùy chọn.
- Tạo ảnh dùng chung theo tùy chọn.
- Xóa ảnh dùng chung theo tùy chọn.

---

## Package: Quản Lý Giá Biến Thể

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Quản lý giá bán, giá khuyến mãi và giá theo tùy chọn của từng biến thể sản phẩm.

### Anonymous có thể

- Xem giá biến thể.
- Xem giá theo tùy chọn.

### Customer có thể

- Xem giá biến thể.
- Xem giá theo tùy chọn.

### Admin có thể

- Xem danh sách giá biến thể.
- Xem chi tiết giá biến thể.
- Tạo giá biến thể.
- Sửa giá biến thể.
- Xóa giá biến thể.
- Tính giá biến thể.

---

## Package: Quản Lý Tùy Chọn Sản Phẩm

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Quản lý các tùy chọn như size, màu hoặc thuộc tính khác để gán cho biến thể sản phẩm.

### Anonymous có thể

- Xem tùy chọn sản phẩm.
- Chọn tùy chọn sản phẩm.

### Customer có thể

- Xem tùy chọn sản phẩm.
- Chọn tùy chọn sản phẩm.

### Admin có thể

- Xem danh sách loại tùy chọn.
- Tạo loại tùy chọn.
- Sửa loại tùy chọn.
- Xóa loại tùy chọn.
- Xem danh sách giá trị tùy chọn.
- Tạo giá trị tùy chọn.
- Sửa giá trị tùy chọn.
- Xóa giá trị tùy chọn.
- Gán giá trị tùy chọn cho biến thể.
- Bỏ gán giá trị tùy chọn khỏi biến thể.

---

## Package: Quản Lý Giỏ Hàng

**Actor tham gia:** Customer.

**Mục đích nghiệp vụ:** Cho phép khách hàng lưu sản phẩm muốn mua, điều chỉnh số lượng và chọn sản phẩm để thanh toán.

### Customer có thể

- Xem giỏ hàng.
- Xem số lượng sản phẩm trong giỏ hàng.
- Thêm sản phẩm vào giỏ hàng.
- Cập nhật số lượng sản phẩm trong giỏ hàng.
- Xóa sản phẩm khỏi giỏ hàng.
- Chọn sản phẩm để thanh toán.
- Bỏ chọn sản phẩm thanh toán.
- Đi đến trang checkout.

---

## Package: Quản Lý Đơn Hàng

**Actor tham gia:** Admin, Customer.

**Mục đích nghiệp vụ:** Quản lý quá trình đặt hàng, xem lịch sử đơn hàng và xử lý trạng thái đơn hàng.

### Customer có thể

- Tạo đơn hàng.
- Xem lịch sử đơn hàng của mình.
- Xem chi tiết đơn hàng của mình.
- Xem danh sách sản phẩm trong đơn hàng.
- Xem tổng tiền đơn hàng.
- Xem trạng thái đơn hàng.
- Hủy đơn hàng.

### Admin có thể

- Xem danh sách đơn hàng.
- Lọc đơn hàng theo trạng thái.
- Lọc đơn hàng theo ngày.
- Lọc đơn hàng theo khách hàng.
- Xem chi tiết đơn hàng.
- Xem danh sách sản phẩm trong đơn hàng.
- Xem tổng tiền đơn hàng.
- Xem trạng thái đơn hàng.
- Thêm sản phẩm vào đơn hàng.
- Hoàn tác thao tác đơn hàng.
- Cập nhật trạng thái đơn hàng.
- Chuyển đơn hàng sang đang giao.
- Hoàn tất giao hàng.
- Hủy đơn hàng.

---

## Package: Quản Lý Thanh Toán

**Actor tham gia:** Admin, Customer.

**Mục đích nghiệp vụ:** Cho phép khách hàng chọn phương thức thanh toán và cho phép Admin kiểm tra thông tin thanh toán của đơn hàng.

### Customer có thể

- Chọn phương thức thanh toán.
- Thanh toán COD.
- Khởi tạo thanh toán VNPAY.
- Xem kết quả thanh toán thành công.
- Xem kết quả thanh toán thất bại.

### Admin có thể

- Xem thông tin thanh toán.
- Xem phương thức thanh toán của đơn hàng.
- Xem kết quả thanh toán của đơn hàng.

---

## Package: Quản Lý Theo Dõi Sản Phẩm

**Actor tham gia:** Customer.

**Mục đích nghiệp vụ:** Cho phép khách hàng theo dõi sản phẩm quan tâm.

### Customer có thể

- Đăng ký theo dõi sản phẩm.
- Xem sản phẩm đang theo dõi.
- Hủy theo dõi sản phẩm.

---

## Package: Quản Lý Thông Báo

**Actor tham gia:** Customer.

**Mục đích nghiệp vụ:** Cho phép khách hàng xem và quản lý trạng thái đọc của thông báo.

### Customer có thể

- Xem thông báo.
- Đánh dấu thông báo đã đọc.

---

## Package: Quản Lý Thống Kê

**Actor tham gia:** Admin.

**Mục đích nghiệp vụ:** Cho phép Admin xem số liệu doanh thu và tình hình đơn hàng.

### Admin có thể

- Xem thống kê doanh thu.
- Lọc thống kê theo thời gian.
- Xem tổng doanh thu.
- Xem số lượng đơn hàng.
- Xem biểu đồ doanh thu.

---

## Package: Hỗ Trợ AI

**Actor tham gia:** Admin, Customer, Anonymous.

**Mục đích nghiệp vụ:** Cho phép người dùng gửi câu hỏi đến trợ lý AI.

### Anonymous có thể

- Gửi câu hỏi AI.

### Customer có thể

- Gửi câu hỏi AI.

### Admin có thể

- Gửi câu hỏi AI.
