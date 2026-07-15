# Website UrbanStep Sale Shoes

## 1. Khối chức năng xác thực và phiên đăng nhập

### 1.1 Xác thực người dùng

#### 1.1.1 Đăng nhập

##### 1.1.1.1 Đăng nhập bằng Google (`POST /api/auth/google-login`)

##### 1.1.1.2 Đăng nhập bằng Facebook (`POST /api/auth/login-facebook`)

#### 1.1.2 Đăng xuất

##### 1.1.2.1 Đăng xuất tài khoản (`POST /api/auth/logout`)

### 1.2 Quản lý token

#### 1.2.1 Làm mới token

##### 1.2.1.1 Làm mới access token bằng refresh token (`POST /api/token/refresh`)

#### 1.2.2 Dọn dẹp token

##### 1.2.2.1 Dọn dẹp refresh token hết hạn/không còn dùng (`POST /api/token/cleanup`)

## 2. Khối chức năng quản lý tài khoản và phân quyền

### 2.1 Quản lý tài khoản

#### 2.1.1 Tra cứu tài khoản

##### 2.1.1.1 Xem danh sách tài khoản (phân trang, lọc) (`GET /api/accounts`)

##### 2.1.1.2 Xem chi tiết tài khoản theo ID (`GET /api/accounts/{id}`)

##### 2.1.1.3 Xem danh sách tài khoản theo vai trò (`GET /api/accounts/by-role/{roleId}`)

#### 2.1.2 Quản lý trạng thái tài khoản

##### 2.1.2.1 Khóa tài khoản (`POST /api/accounts/{id}/lock`)

##### 2.1.2.2 Mở khóa tài khoản (`POST /api/accounts/{id}/unlock`)

### 2.2 Quản lý vai trò

#### 2.2.1 Tạo vai trò

##### 2.2.1.1 Tạo vai trò mới (`POST /api/roles`)

#### 2.2.2 Tra cứu vai trò

##### 2.2.2.1 Xem danh sách vai trò (`GET /api/roles`)

##### 2.2.2.2 Xem chi tiết vai trò (`GET /api/roles/{id}`)

#### 2.2.3 Cập nhật vai trò

##### 2.2.3.1 Cập nhật thông tin vai trò (`PUT /api/roles/{id}`)

#### 2.2.4 Xóa vai trò

##### 2.2.4.1 Xóa vai trò (`DELETE /api/roles/{id}`)

## 3. Khối chức năng quản lý khách hàng và loyalty

### 3.1 Quản lý hồ sơ khách hàng

#### 3.1.1 Tra cứu khách hàng

##### 3.1.1.1 Xem danh sách khách hàng (`GET /api/customers`)

##### 3.1.1.2 Xem chi tiết khách hàng theo ID (`GET /api/customers/{id}`)

##### 3.1.1.3 Xem thông tin khách hàng theo userId (`GET /api/customers/by-user/{userId}`)

#### 3.1.2 Cập nhật hồ sơ cá nhân

##### 3.1.2.1 Cập nhật thông tin cá nhân của người dùng đăng nhập (`PUT /api/customers/me`)

### 3.2 Loyalty khách hàng

#### 3.2.1 Tra cứu loyalty

##### 3.2.1.1 Xem tổng quan điểm/rank loyalty của tôi (`GET /api/customers/me/loyalty`)

#### 3.2.2 Đồng bộ dữ liệu loyalty

##### 3.2.2.1 Backfill dữ liệu loyalty (`POST /api/customers/loyalty/backfill`)

## 4. Khối chức năng quản lý danh mục và nhà cung cấp

### 4.1 Quản lý danh mục

#### 4.1.1 Tạo danh mục

##### 4.1.1.1 Tạo danh mục mới (`POST /api/categories`)

#### 4.1.2 Tra cứu danh mục

##### 4.1.2.1 Xem toàn bộ danh mục (`GET /api/categories/all`)

##### 4.1.2.2 Xem danh mục có phân trang (`GET /api/categories`)

##### 4.1.2.3 Xem chi tiết danh mục (`GET /api/categories/{id}`)

#### 4.1.3 Cập nhật danh mục

##### 4.1.3.1 Cập nhật danh mục (`PUT /api/categories/{id}`)

#### 4.1.4 Xóa danh mục

##### 4.1.4.1 Xóa danh mục (`DELETE /api/categories/{id}`)

### 4.2 Quản lý nhà cung cấp

#### 4.2.1 Tạo nhà cung cấp

##### 4.2.1.1 Tạo nhà cung cấp mới (`POST /api/providers`)

#### 4.2.2 Tra cứu nhà cung cấp

##### 4.2.2.1 Xem danh sách nhà cung cấp (`GET /api/providers`)

##### 4.2.2.2 Xem chi tiết nhà cung cấp (`GET /api/providers/{id}`)

#### 4.2.3 Cập nhật nhà cung cấp

##### 4.2.3.1 Cập nhật nhà cung cấp (`PUT /api/providers/{id}`)

#### 4.2.4 Xóa nhà cung cấp

##### 4.2.4.1 Xóa nhà cung cấp (`DELETE /api/providers/{id}`)

## 5. Khối chức năng quản lý sản phẩm và biến thể

### 5.1 Quản lý sản phẩm

#### 5.1.1 Tạo sản phẩm

##### 5.1.1.1 Tạo sản phẩm mới (`POST /api/products`)

#### 5.1.2 Tra cứu sản phẩm

##### 5.1.2.1 Xem danh sách sản phẩm (`GET /api/products`)

##### 5.1.2.2 Xem chi tiết sản phẩm (`GET /api/products/{id}`)

#### 5.1.3 Cập nhật sản phẩm

##### 5.1.3.1 Cập nhật sản phẩm (`PUT /api/products/{id}`)

#### 5.1.4 Xóa sản phẩm

##### 5.1.4.1 Xóa mềm sản phẩm (`DELETE /api/products/{id}`)

##### 5.1.4.2 Xóa vĩnh viễn sản phẩm (`DELETE /api/products/{id}/permanent`)

### 5.2 Quản lý biến thể sản phẩm

#### 5.2.1 Tạo biến thể

##### 5.2.1.1 Tạo biến thể mới (`POST /api/product-variants`)

#### 5.2.2 Tra cứu biến thể

##### 5.2.2.1 Xem danh sách biến thể (`GET /api/product-variants`)

##### 5.2.2.2 Xem chi tiết biến thể (`GET /api/product-variants/{id}`)

#### 5.2.3 Cập nhật biến thể

##### 5.2.3.1 Cập nhật biến thể (`PUT /api/product-variants/{id}`)

#### 5.2.4 Xóa biến thể

##### 5.2.4.1 Xóa biến thể (`DELETE /api/product-variants/{id}`)

### 5.3 Quản lý giá biến thể

#### 5.3.1 Tạo giá biến thể

##### 5.3.1.1 Tạo cấu hình giá biến thể (`POST /api/variant-prices`)

#### 5.3.2 Tra cứu giá biến thể

##### 5.3.2.1 Xem giá theo ID (`GET /api/variant-prices/{id}`)

##### 5.3.2.2 Tính giá theo quy tắc (`GET /api/variant-prices/{id}/calculate`)

##### 5.3.2.3 Xem toàn bộ giá theo variant (`GET /api/variant-prices`)

#### 5.3.3 Cập nhật giá biến thể

##### 5.3.3.1 Cập nhật giá biến thể (`PUT /api/variant-prices`)

#### 5.3.4 Xóa giá biến thể

##### 5.3.4.1 Xóa giá biến thể (`DELETE /api/variant-prices/{id}`)

### 5.4 Quản lý giá trị tùy chọn

#### 5.4.1 Tra cứu giá trị tùy chọn

##### 5.4.1.1 Xem danh sách giá trị tùy chọn (`GET /api/optional-values`)

##### 5.4.1.2 Xem giá trị tùy chọn theo ID (`GET /api/optional-values/{id}`)

##### 5.4.1.3 Xem giá trị tùy chọn theo loại tùy chọn (`GET /api/optional-values/by-option-type/{optionTypeId}`)

#### 5.4.2 Tạo giá trị tùy chọn

##### 5.4.2.1 Tạo giá trị tùy chọn mới (`POST /api/optional-values`)

#### 5.4.3 Cập nhật giá trị tùy chọn

##### 5.4.3.1 Cập nhật giá trị tùy chọn (`PUT /api/optional-values/{id}`)

#### 5.4.4 Xóa giá trị tùy chọn

##### 5.4.4.1 Xóa giá trị tùy chọn (`DELETE /api/optional-values/{id}`)

### 5.5 Quản lý liên kết giá trị tùy chọn cho biến thể

#### 5.5.1 Tra cứu liên kết

##### 5.5.1.1 Xem theo variant (`GET /api/variant-option-values/by-variant/{variantId}`)

##### 5.5.1.2 Xem theo khóa tổng hợp (`GET /api/variant-option-values/by-key`)

#### 5.5.2 Tạo liên kết

##### 5.5.2.1 Tạo liên kết option value cho variant (`POST /api/variant-option-values`)

#### 5.5.3 Cập nhật liên kết

##### 5.5.3.1 Cập nhật liên kết theo ID (`PUT /api/variant-option-values/{id}`)

#### 5.5.4 Xóa liên kết

##### 5.5.4.1 Xóa liên kết theo ID (`DELETE /api/variant-option-values/{id}`)

##### 5.5.4.2 Xóa liên kết theo khóa tổng hợp (`DELETE /api/variant-option-values/by-key`)

### 5.6 Quản lý hình ảnh biến thể

#### 5.6.1 Tạo hình ảnh

##### 5.6.1.1 Tạo hình ảnh biến thể (`POST /api/variant-images`)

##### 5.6.1.2 Tạo hình ảnh chia sẻ (`POST /api/variant-images/shared`)

#### 5.6.2 Tra cứu hình ảnh

##### 5.6.2.1 Xem hình ảnh theo ID (`GET /api/variant-images/{id}`)

##### 5.6.2.2 Xem hình ảnh theo variant (`GET /api/variant-images/by-variant/{variantId}`)

##### 5.6.2.3 Xem hình chia sẻ theo option value (`GET /api/variant-images/shared/by-option-value`)

#### 5.6.3 Cập nhật hình ảnh

##### 5.6.3.1 Cập nhật hình ảnh (`PUT /api/variant-images/{id}`)

#### 5.6.4 Xóa hình ảnh

##### 5.6.4.1 Xóa hình ảnh (`DELETE /api/variant-images/{id}`)

##### 5.6.4.2 Xóa hình ảnh chia sẻ (`DELETE /api/variant-images/shared/{id}`)

## 6. Khối chức năng quản lý giỏ hàng

### 6.1 Thao tác giỏ hàng

#### 6.1.1 Thêm vào giỏ

##### 6.1.1.1 Thêm sản phẩm vào giỏ (`POST /api/cart/AddToCart`)

#### 6.1.2 Tra cứu giỏ hàng

##### 6.1.2.1 Xem giỏ hàng hiện tại (`GET /api/cart`)

#### 6.1.3 Cập nhật giỏ hàng

##### 6.1.3.1 Cập nhật số lượng item (`PATCH /api/cart/UpdateQuantityCart/{itemId}`)

##### 6.1.3.2 Bật/tắt trạng thái chọn mua (`PATCH /api/cart/ToggleItemSelected/{itemId}`)

#### 6.1.4 Xóa khỏi giỏ hàng

##### 6.1.4.1 Xóa item khỏi giỏ (`DELETE /api/cart/DeleteItemCart/{itemId}`)

## 7. Khối chức năng quản lý đơn hàng

### 7.1 Tạo và tra cứu đơn hàng

#### 7.1.1 Tạo đơn hàng

##### 7.1.1.1 Checkout COD (`POST /api/orders/checkout`)

#### 7.1.2 Tra cứu đơn hàng

##### 7.1.2.1 Xem danh sách đơn hàng (`GET /api/orders`)

##### 7.1.2.2 Xem đơn hàng của tôi (`GET /api/orders/my`)

##### 7.1.2.3 Xem chi tiết đơn hàng (`GET /api/orders/{id}`)

### 7.2 Vận hành trạng thái đơn hàng

#### 7.2.1 Cập nhật trạng thái

##### 7.2.1.1 Cập nhật trạng thái đơn (`PUT /api/orders/{id}/status`)

##### 7.2.1.2 Bắt đầu giao hàng (`PUT /api/orders/{id}/start-delivery`)

##### 7.2.1.3 Hoàn tất giao hàng (`PUT /api/orders/{id}/complete-delivery`)

##### 7.2.1.4 Hủy đơn (`PUT /api/orders/{id}/cancel`)

### 7.3 Command thao tác đơn hàng

#### 7.3.1 Thực thi command

##### 7.3.1.1 Thêm item vào đơn qua command (`POST /api/orders/{id}/commands/add-item`)

#### 7.3.2 Hoàn tác command

##### 7.3.2.1 Undo command gần nhất (`POST /api/orders/{id}/commands/undo`)

## 8. Khối chức năng quản lý thanh toán

### 8.1 Cổng thanh toán

#### 8.1.1 Tra cứu cổng thanh toán

##### 8.1.1.1 Xem danh sách nhà cung cấp cổng thanh toán (`GET /api/payment-gateway/providers`)

#### 8.1.2 Khởi tạo thanh toán

##### 8.1.2.1 Khởi tạo phiên thanh toán (`POST /api/payment-gateway/init`)

#### 8.1.3 Xử lý callback thanh toán

##### 8.1.3.1 Xử lý callback VNPAY (`GET /api/payment-gateway/vnpay-callback`)

## 9. Khối chức năng quản lý thông báo và theo dõi sản phẩm

### 9.1 Quản lý thông báo

#### 9.1.1 Tra cứu thông báo

##### 9.1.1.1 Lấy thông báo của người dùng hiện tại (`GET /api/notifications`)

#### 9.1.2 Cập nhật trạng thái thông báo

##### 9.1.2.1 Đánh dấu đã đọc thông báo (`PUT /api/notifications/{id}/read`)

### 9.2 Theo dõi sản phẩm

#### 9.2.1 Đăng ký theo dõi

##### 9.2.1.1 Đăng ký theo dõi sản phẩm (`POST /api/product-subscriptions`)

#### 9.2.2 Tra cứu theo dõi

##### 9.2.2.1 Lấy danh sách sản phẩm đang theo dõi (`GET /api/product-subscriptions`)

#### 9.2.3 Hủy theo dõi

##### 9.2.3.1 Hủy theo dõi sản phẩm (`DELETE /api/product-subscriptions/{productId}`)

## 10. Khối chức năng báo cáo thống kê

### 10.1 Thống kê doanh thu

#### 10.1.1 Tra cứu thống kê

##### 10.1.1.1 Lấy dữ liệu thống kê doanh thu theo điều kiện thời gian (`GET /api/statistics/revenue`)

## 11. Chức năng giao diện đang được khai báo route

### 11.1 Public routes

#### 11.1.1 Đăng nhập

##### 11.1.1.1 Trang đăng nhập (`/`, `/login`)

#### 11.1.2 Mua sắm công khai

##### 11.1.2.1 Trang khám phá sản phẩm (`/browse`)

##### 11.1.2.2 Trang tìm kiếm sản phẩm (`/search`)

### 11.2 Customer routes (yêu cầu đăng nhập)

#### 11.2.1 Mua sắm

##### 11.2.1.1 Trang chủ khách hàng (`/home`)

##### 11.2.1.2 Trang chi tiết sản phẩm (`/productdetail`)

##### 11.2.1.3 Trang giỏ hàng (`/cart`)

##### 11.2.1.4 Trang xác nhận thanh toán (`/checkout/confirm`)

##### 11.2.1.5 Trang kết quả thanh toán thành công (`/checkout/success`)

##### 11.2.1.6 Trang kết quả thanh toán thất bại (`/checkout/failure`)

#### 11.2.2 Tài khoản khách hàng

##### 11.2.2.1 Trang đơn hàng của tôi (`/order`)

##### 11.2.2.2 Trang thông tin cá nhân (`/customer-info`)

### 11.3 Admin routes (yêu cầu quyền Admin)

#### 11.3.1 Quản trị tổng quan

##### 11.3.1.1 Dashboard quản trị (`/admin-dashboard`)

#### 11.3.2 Quản trị sản phẩm

##### 11.3.2.1 Quản lý biến thể (`/product-variants`)

##### 11.3.2.2 Chi tiết sản phẩm admin (`/products/:productId/details`)

##### 11.3.2.3 Quản lý ảnh biến thể (`/variants/:variantId/images`)

##### 11.3.2.4 Quản lý giá biến thể (`/variants/:variantId/price-manager`)

##### 11.3.2.5 Quản lý option value của variant (`/variants/:variantId/option-values`)

#### 11.3.3 Quản trị khách hàng

##### 11.3.3.1 Quản lý khách hàng (`/admin/customers`)

### 11.4 Error routes

#### 11.4.1 Điều hướng lỗi

##### 11.4.1.1 Unauthorized (`/unauthorized`)

##### 11.4.1.2 Forbidden (`/forbidden`)

##### 11.4.1.3 Server error (`/server-error`)

##### 11.4.1.4 Not found (`*`)

---

Nguồn tổng hợp:

- `README.md`
- `UrbanStep/Controllers/*.cs`
- `UrbanStep-Client/src/App.jsx`
