# Bối cảnh giới thiệu đồ án và xác định yêu cầu ứng dụng

## 1. Bối cảnh giới thiệu đồ án
Trong bối cảnh thương mại điện tử phát triển mạnh, nhu cầu mua giày dép trực tuyến ngày càng tăng do tính tiện lợi, khả năng so sánh sản phẩm nhanh và nhiều lựa chọn về mẫu mã, kích cỡ, màu sắc. Tuy nhiên, nhiều cửa hàng vẫn quản lý thủ công hoặc phân tán dữ liệu, gây khó khăn trong việc đồng bộ sản phẩm, tồn kho, đơn hàng và chăm sóc khách hàng.

Đồ án **UrbanStep Sale Shoes** được xây dựng nhằm giải quyết bài toán đó thông qua một hệ thống bán giày trực tuyến có phân quyền quản trị, quản lý danh mục sản phẩm theo biến thể, xử lý giỏ hàng - đặt hàng - thanh toán và theo dõi trạng thái đơn. Hệ thống hướng tới việc chuẩn hóa quy trình vận hành bán hàng, giảm sai sót, nâng cao trải nghiệm người dùng và hỗ trợ quản trị dựa trên dữ liệu thống kê.

## 2. Xác định yêu cầu ứng dụng

### 2.1 Mục tiêu hệ thống
- Cung cấp nền tảng bán giày trực tuyến cho khách hàng.
- Hỗ trợ quản trị viên quản lý tài khoản, sản phẩm, biến thể, giá, đơn hàng và khách hàng.
- Đảm bảo quy trình mua hàng xuyên suốt: tìm kiếm -> giỏ hàng -> đặt hàng -> theo dõi đơn.
- Hỗ trợ thanh toán qua cổng thanh toán tích hợp và thống kê doanh thu.

### 2.2 Đối tượng sử dụng
- **Khách hàng**: đăng nhập, xem sản phẩm, thêm giỏ hàng, đặt hàng, theo dõi đơn, cập nhật hồ sơ.
- **Quản trị viên (Admin)**: quản lý dữ liệu hệ thống, vận hành đơn hàng, theo dõi báo cáo.

### 2.3 Yêu cầu chức năng
#### 2.3.1 Nhóm chức năng tài khoản và phân quyền
- Đăng nhập (Google/Facebook), đăng xuất.
- Làm mới token phiên đăng nhập.
- Quản lý tài khoản: xem danh sách, xem chi tiết, khóa/mở khóa.
- Quản lý vai trò: tạo, xem, sửa, xóa.

#### 2.3.2 Nhóm chức năng khách hàng
- Quản lý hồ sơ khách hàng.
- Cập nhật thông tin cá nhân.
- Xem thông tin loyalty và điểm thành viên.

#### 2.3.3 Nhóm chức năng sản phẩm
- Quản lý danh mục, nhà cung cấp.
- Quản lý sản phẩm và biến thể sản phẩm.
- Quản lý giá biến thể, thuộc tính tùy chọn, ảnh biến thể.

#### 2.3.4 Nhóm chức năng mua hàng
- Quản lý giỏ hàng (thêm/sửa/xóa/chọn mua).
- Tạo đơn hàng (checkout COD).
- Xem danh sách đơn, chi tiết đơn, đơn hàng của tôi.
- Cập nhật trạng thái đơn (giao, hoàn tất, hủy).

#### 2.3.5 Nhóm chức năng thanh toán
- Khởi tạo thanh toán qua cổng thanh toán.
- Xử lý callback trả kết quả thanh toán.

#### 2.3.6 Nhóm chức năng thông báo và theo dõi
- Nhận và đọc thông báo hệ thống.
- Đăng ký/hủy theo dõi sản phẩm.

#### 2.3.7 Nhóm chức năng báo cáo
- Thống kê doanh thu theo điều kiện thời gian.

### 2.4 Yêu cầu phi chức năng
- **Bảo mật**: xác thực JWT/refresh token, phân quyền theo vai trò, bảo vệ API theo quyền truy cập.
- **Hiệu năng**: phản hồi nhanh với các chức năng tra cứu danh sách (phân trang, lọc).
- **Toàn vẹn dữ liệu**: ràng buộc dữ liệu giữa sản phẩm - biến thể - giá - đơn hàng.
- **Khả năng mở rộng**: dễ bổ sung phương thức thanh toán, kênh đăng nhập và module nghiệp vụ mới.
- **Khả dụng**: giao diện rõ ràng cho cả khách hàng và quản trị viên.
- **Bảo trì**: kiến trúc phân lớp (Domain/Application/Infrastructure/Client) giúp dễ bảo trì và nâng cấp.

### 2.5 Phạm vi triển khai hiện tại
- Ứng dụng web gồm backend API và frontend giao diện.
- Hỗ trợ quy trình bán hàng cơ bản và quản trị vận hành chính.
- Chưa bao gồm ứng dụng mobile native trong phạm vi hiện tại.
