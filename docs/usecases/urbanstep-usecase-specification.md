# Đặc Tả Use Case Nghiệp Vụ UrbanStep

Tài liệu này tổng hợp toàn bộ use case nghiệp vụ theo từng package của hệ thống UrbanStep Sale Shoes.

Nguồn tổng hợp:
- chuc-nang-nghiep-vu-usecase.md
- WBS_Fucntion.md

## Package: Quản Lý Đăng Nhập

Mục đích nghiệp vụ: Cho phép người dùng vào hệ thống bằng tài khoản mạng xã hội và thoát khỏi phiên làm việc.

### Actor: Anonymous

### UC001 - Đăng nhập bằng Google.

- Tên: Đăng nhập bằng Google.
- Mã: UC001
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Đăng nhập bằng Google." trong package "Quản Lý Đăng Nhập", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Đăng nhập bằng Google." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Hệ thống tiếp nhận yêu cầu đăng nhập từ giao diện.
- Bước 2: Người dùng chọn nhà cung cấp đăng nhập và cấp quyền xác thực nếu được yêu cầu.
- Bước 3: Frontend gửi token hoặc dữ liệu xác thực lên backend.
- Bước 4: Backend xác thực với nhà cung cấp, tạo access token/refresh token và gán cookie phiên.
- Bước 5: Hệ thống trả thông tin tài khoản đăng nhập thành công và chuyển người dùng vào hệ thống.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC002 - Đăng nhập bằng Facebook.

- Tên: Đăng nhập bằng Facebook.
- Mã: UC002
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Đăng nhập bằng Facebook." trong package "Quản Lý Đăng Nhập", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Đăng nhập bằng Facebook." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Hệ thống tiếp nhận yêu cầu đăng nhập từ giao diện.
- Bước 2: Người dùng chọn nhà cung cấp đăng nhập và cấp quyền xác thực nếu được yêu cầu.
- Bước 3: Frontend gửi token hoặc dữ liệu xác thực lên backend.
- Bước 4: Backend xác thực với nhà cung cấp, tạo access token/refresh token và gán cookie phiên.
- Bước 5: Hệ thống trả thông tin tài khoản đăng nhập thành công và chuyển người dùng vào hệ thống.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Customer

### UC003 - Đăng xuất.

- Tên: Đăng xuất.
- Mã: UC003
- Mô tả: Cho phép Customer kết thúc phiên đăng nhập hiện tại bằng cách vô hiệu hóa refresh token trên hệ thống và xóa thông tin xác thực phía trình duyệt.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer nhấn nút hoặc chọn menu "Đăng xuất" trên giao diện.
- Tiền điều kiện: Người dùng đang đăng nhập trên frontend; trình duyệt có thể đang lưu cookie refresh_token.
- Hậu điều kiện: Phiên đăng nhập hiện tại trên frontend được xóa; cookie refresh_token bị xóa khỏi trình duyệt; refresh token trong DB được đánh dấu vô hiệu nếu tìm thấy.
- Tình huống lỗi:
- Không có cookie refresh_token trong request.
- Refresh token không tồn tại trong cơ sở dữ liệu.
- Lỗi khi gọi API logout từ frontend hoặc lỗi truy cập DB khi vô hiệu hóa token.
- Trạng thái hệ thống khi lỗi: Nếu lỗi xảy ra ở backend, frontend vẫn chủ động xóa auth state cục bộ và điều hướng về trang đăng nhập; trạng thái token trong DB có thể chưa thay đổi.
- Luồng chính:
- Bước 1: Customer chọn chức năng "Đăng xuất" trên giao diện.
- Bước 2: Frontend gọi API POST /api/auth/logout mà không cần nhập thêm dữ liệu.
- Bước 3: Backend đọc cookie refresh_token từ request hiện tại.
- Bước 4: Nếu cookie tồn tại, hệ thống băm token, tìm refresh token trong DB và đánh dấu Invalidated = true khi tìm thấy.
- Bước 5: Backend xóa cookie refresh_token khỏi response và trả về thông báo đăng xuất thành công.
- Bước 6: Frontend luôn xóa auth state cục bộ và điều hướng người dùng về trang /login.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước 3: nếu request không có cookie refresh_token, backend bỏ qua bước vô hiệu hóa token, vẫn xóa cookie phía response và trả thành công.
- Luồng thay thế 2: Tại bước 4: nếu refresh token không tìm thấy trong DB, backend chỉ ghi log, vẫn xóa cookie và trả thành công.
- Luồng thay thế 3: Tại bước 2 hoặc bước 4: nếu gọi API hoặc xử lý backend thất bại, frontend vẫn xóa auth state cục bộ và điều hướng về trang đăng nhập trong khối finally.

### Actor: Admin

### UC004 - Đăng xuất.

- Tên: Đăng xuất.
- Mã: UC004
- Mô tả: Cho phép Admin kết thúc phiên đăng nhập hiện tại bằng cách vô hiệu hóa refresh token trên hệ thống và xóa thông tin xác thực phía trình duyệt.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin nhấn nút hoặc chọn menu "Đăng xuất" trên giao diện.
- Tiền điều kiện: Người dùng đang đăng nhập trên frontend; trình duyệt có thể đang lưu cookie refresh_token.
- Hậu điều kiện: Phiên đăng nhập hiện tại trên frontend được xóa; cookie refresh_token bị xóa khỏi trình duyệt; refresh token trong DB được đánh dấu vô hiệu nếu tìm thấy.
- Tình huống lỗi:
- Không có cookie refresh_token trong request.
- Refresh token không tồn tại trong cơ sở dữ liệu.
- Lỗi khi gọi API logout từ frontend hoặc lỗi truy cập DB khi vô hiệu hóa token.
- Trạng thái hệ thống khi lỗi: Nếu lỗi xảy ra ở backend, frontend vẫn chủ động xóa auth state cục bộ và điều hướng về trang đăng nhập; trạng thái token trong DB có thể chưa thay đổi.
- Luồng chính:
- Bước 1: Admin chọn chức năng "Đăng xuất" trên giao diện.
- Bước 2: Frontend gọi API POST /api/auth/logout mà không cần nhập thêm dữ liệu.
- Bước 3: Backend đọc cookie refresh_token từ request hiện tại.
- Bước 4: Nếu cookie tồn tại, hệ thống băm token, tìm refresh token trong DB và đánh dấu Invalidated = true khi tìm thấy.
- Bước 5: Backend xóa cookie refresh_token khỏi response và trả về thông báo đăng xuất thành công.
- Bước 6: Frontend luôn xóa auth state cục bộ và điều hướng người dùng về trang /login.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước 3: nếu request không có cookie refresh_token, backend bỏ qua bước vô hiệu hóa token, vẫn xóa cookie phía response và trả thành công.
- Luồng thay thế 2: Tại bước 4: nếu refresh token không tìm thấy trong DB, backend chỉ ghi log, vẫn xóa cookie và trả thành công.
- Luồng thay thế 3: Tại bước 2 hoặc bước 4: nếu gọi API hoặc xử lý backend thất bại, frontend vẫn xóa auth state cục bộ và điều hướng về trang đăng nhập trong khối finally.

## Package: Quản Lý Tài Khoản

Mục đích nghiệp vụ: Quản lý thông tin tài khoản đăng nhập, vai trò và trạng thái hoạt động của tài khoản.

### Actor: Customer

### UC005 - Xem thông tin tài khoản của mình.

- Tên: Xem thông tin tài khoản của mình.
- Mã: UC005
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem thông tin tài khoản của mình." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem thông tin tài khoản của mình." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC006 - Xem danh sách tài khoản.

- Tên: Xem danh sách tài khoản.
- Mã: UC006
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC007 - Tìm kiếm tài khoản.

- Tên: Tìm kiếm tài khoản.
- Mã: UC007
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tìm kiếm tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tìm kiếm tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC008 - Lọc tài khoản theo vai trò.

- Tên: Lọc tài khoản theo vai trò.
- Mã: UC008
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Lọc tài khoản theo vai trò." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Lọc tài khoản theo vai trò." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC009 - Xem chi tiết tài khoản.

- Tên: Xem chi tiết tài khoản.
- Mã: UC009
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem chi tiết tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem chi tiết tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC010 - Tạo tài khoản.

- Tên: Tạo tài khoản.
- Mã: UC010
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC011 - Sửa tài khoản.

- Tên: Sửa tài khoản.
- Mã: UC011
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC012 - Xóa tài khoản.

- Tên: Xóa tài khoản.
- Mã: UC012
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC013 - Khóa tài khoản.

- Tên: Khóa tài khoản.
- Mã: UC013
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Khóa tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Khóa tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC014 - Mở khóa tài khoản.

- Tên: Mở khóa tài khoản.
- Mã: UC014
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Mở khóa tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Mở khóa tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC015 - Xem thông tin khóa tài khoản.

- Tên: Xem thông tin khóa tài khoản.
- Mã: UC015
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem thông tin khóa tài khoản." trong package "Quản Lý Tài Khoản", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem thông tin khóa tài khoản." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

## Package: Quản Lý Hồ Sơ Khách Hàng

Mục đích nghiệp vụ: Quản lý thông tin cá nhân, địa chỉ liên hệ và thông tin thành viên của khách hàng.

### Actor: Customer

### UC016 - Xem hồ sơ cá nhân.

- Tên: Xem hồ sơ cá nhân.
- Mã: UC016
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem hồ sơ cá nhân." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem hồ sơ cá nhân." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC017 - Cập nhật thông tin cá nhân.

- Tên: Cập nhật thông tin cá nhân.
- Mã: UC017
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Cập nhật thông tin cá nhân." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Cập nhật thông tin cá nhân." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC018 - Xem điểm thành viên.

- Tên: Xem điểm thành viên.
- Mã: UC018
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem điểm thành viên." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem điểm thành viên." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC019 - Xem hạng thành viên.

- Tên: Xem hạng thành viên.
- Mã: UC019
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem hạng thành viên." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem hạng thành viên." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC020 - Xem danh sách khách hàng.

- Tên: Xem danh sách khách hàng.
- Mã: UC020
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách khách hàng." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách khách hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC021 - Tạo hồ sơ khách hàng.

- Tên: Tạo hồ sơ khách hàng.
- Mã: UC021
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo hồ sơ khách hàng." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo hồ sơ khách hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC022 - Xem chi tiết hồ sơ khách hàng.

- Tên: Xem chi tiết hồ sơ khách hàng.
- Mã: UC022
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem chi tiết hồ sơ khách hàng." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem chi tiết hồ sơ khách hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC023 - Sửa hồ sơ khách hàng.

- Tên: Sửa hồ sơ khách hàng.
- Mã: UC023
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa hồ sơ khách hàng." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa hồ sơ khách hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC024 - Xóa hồ sơ khách hàng.

- Tên: Xóa hồ sơ khách hàng.
- Mã: UC024
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa hồ sơ khách hàng." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa hồ sơ khách hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC025 - Đối soát điểm thành viên.

- Tên: Đối soát điểm thành viên.
- Mã: UC025
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Đối soát điểm thành viên." trong package "Quản Lý Hồ Sơ Khách Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Đối soát điểm thành viên." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Danh Mục

Mục đích nghiệp vụ: Phân loại sản phẩm để người mua dễ tìm kiếm và Admin dễ quản lý danh mục hàng hóa.

### Actor: Anonymous

### UC026 - Xem danh sách danh mục.

- Tên: Xem danh sách danh mục.
- Mã: UC026
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem danh sách danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem danh sách danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC027 - Lọc sản phẩm theo danh mục.

- Tên: Lọc sản phẩm theo danh mục.
- Mã: UC027
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Lọc sản phẩm theo danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Lọc sản phẩm theo danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Customer

### UC028 - Xem danh sách danh mục.

- Tên: Xem danh sách danh mục.
- Mã: UC028
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem danh sách danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem danh sách danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC029 - Lọc sản phẩm theo danh mục.

- Tên: Lọc sản phẩm theo danh mục.
- Mã: UC029
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Lọc sản phẩm theo danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Lọc sản phẩm theo danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC030 - Xem danh sách danh mục.

- Tên: Xem danh sách danh mục.
- Mã: UC030
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC031 - Tìm kiếm danh mục.

- Tên: Tìm kiếm danh mục.
- Mã: UC031
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tìm kiếm danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tìm kiếm danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC032 - Xem chi tiết danh mục.

- Tên: Xem chi tiết danh mục.
- Mã: UC032
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem chi tiết danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem chi tiết danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC033 - Tạo danh mục.

- Tên: Tạo danh mục.
- Mã: UC033
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC034 - Sửa danh mục.

- Tên: Sửa danh mục.
- Mã: UC034
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC035 - Xóa danh mục.

- Tên: Xóa danh mục.
- Mã: UC035
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa danh mục." trong package "Quản Lý Danh Mục", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa danh mục." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Nhà Cung Cấp

Mục đích nghiệp vụ: Quản lý thương hiệu/nhà cung cấp của sản phẩm và hỗ trợ người mua lọc sản phẩm theo nguồn cung.

### Actor: Anonymous

### UC036 - Xem danh sách nhà cung cấp.

- Tên: Xem danh sách nhà cung cấp.
- Mã: UC036
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem danh sách nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem danh sách nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC037 - Lọc sản phẩm theo nhà cung cấp.

- Tên: Lọc sản phẩm theo nhà cung cấp.
- Mã: UC037
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Lọc sản phẩm theo nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Lọc sản phẩm theo nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Customer

### UC038 - Xem danh sách nhà cung cấp.

- Tên: Xem danh sách nhà cung cấp.
- Mã: UC038
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem danh sách nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem danh sách nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC039 - Lọc sản phẩm theo nhà cung cấp.

- Tên: Lọc sản phẩm theo nhà cung cấp.
- Mã: UC039
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Lọc sản phẩm theo nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Lọc sản phẩm theo nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC040 - Xem danh sách nhà cung cấp.

- Tên: Xem danh sách nhà cung cấp.
- Mã: UC040
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC041 - Tạo nhà cung cấp.

- Tên: Tạo nhà cung cấp.
- Mã: UC041
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC042 - Sửa nhà cung cấp.

- Tên: Sửa nhà cung cấp.
- Mã: UC042
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC043 - Xóa nhà cung cấp.

- Tên: Xóa nhà cung cấp.
- Mã: UC043
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa nhà cung cấp." trong package "Quản Lý Nhà Cung Cấp", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa nhà cung cấp." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Sản Phẩm

Mục đích nghiệp vụ: Quản lý vòng đời sản phẩm và cho phép người mua tra cứu, xem thông tin sản phẩm.

### Actor: Anonymous

### UC044 - Xem trang chủ.

- Tên: Xem trang chủ.
- Mã: UC044
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem trang chủ." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem trang chủ." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC045 - Xem sản phẩm mới.

- Tên: Xem sản phẩm mới.
- Mã: UC045
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem sản phẩm mới." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem sản phẩm mới." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC046 - Xem sản phẩm bán chạy.

- Tên: Xem sản phẩm bán chạy.
- Mã: UC046
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem sản phẩm bán chạy." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem sản phẩm bán chạy." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC047 - Tìm kiếm sản phẩm.

- Tên: Tìm kiếm sản phẩm.
- Mã: UC047
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Tìm kiếm sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Tìm kiếm sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC048 - Lọc sản phẩm.

- Tên: Lọc sản phẩm.
- Mã: UC048
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Lọc sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Lọc sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC049 - Xem chi tiết sản phẩm.

- Tên: Xem chi tiết sản phẩm.
- Mã: UC049
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem chi tiết sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem chi tiết sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Customer

### UC050 - Xem trang chủ.

- Tên: Xem trang chủ.
- Mã: UC050
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem trang chủ." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem trang chủ." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC051 - Xem sản phẩm mới.

- Tên: Xem sản phẩm mới.
- Mã: UC051
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem sản phẩm mới." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem sản phẩm mới." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC052 - Xem sản phẩm bán chạy.

- Tên: Xem sản phẩm bán chạy.
- Mã: UC052
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem sản phẩm bán chạy." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem sản phẩm bán chạy." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC053 - Tìm kiếm sản phẩm.

- Tên: Tìm kiếm sản phẩm.
- Mã: UC053
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Tìm kiếm sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Tìm kiếm sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC054 - Lọc sản phẩm.

- Tên: Lọc sản phẩm.
- Mã: UC054
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Lọc sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Lọc sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC055 - Xem chi tiết sản phẩm.

- Tên: Xem chi tiết sản phẩm.
- Mã: UC055
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem chi tiết sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem chi tiết sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC056 - Xem danh sách sản phẩm.

- Tên: Xem danh sách sản phẩm.
- Mã: UC056
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC057 - Tìm kiếm sản phẩm.

- Tên: Tìm kiếm sản phẩm.
- Mã: UC057
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tìm kiếm sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tìm kiếm sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC058 - Lọc sản phẩm theo trạng thái.

- Tên: Lọc sản phẩm theo trạng thái.
- Mã: UC058
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Lọc sản phẩm theo trạng thái." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Lọc sản phẩm theo trạng thái." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC059 - Tạo sản phẩm.

- Tên: Tạo sản phẩm.
- Mã: UC059
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC060 - Xem chi tiết sản phẩm.

- Tên: Xem chi tiết sản phẩm.
- Mã: UC060
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem chi tiết sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem chi tiết sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC061 - Sửa sản phẩm.

- Tên: Sửa sản phẩm.
- Mã: UC061
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC062 - Xóa mềm sản phẩm.

- Tên: Xóa mềm sản phẩm.
- Mã: UC062
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa mềm sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa mềm sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC063 - Xem danh sách sản phẩm đã xóa.

- Tên: Xem danh sách sản phẩm đã xóa.
- Mã: UC063
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách sản phẩm đã xóa." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách sản phẩm đã xóa." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC064 - Khôi phục sản phẩm.

- Tên: Khôi phục sản phẩm.
- Mã: UC064
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Khôi phục sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Khôi phục sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC065 - Xóa vĩnh viễn sản phẩm.

- Tên: Xóa vĩnh viễn sản phẩm.
- Mã: UC065
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa vĩnh viễn sản phẩm." trong package "Quản Lý Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa vĩnh viễn sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Mô Tả Sản Phẩm

Mục đích nghiệp vụ: Quản lý phần mô tả/tổng quan giúp người mua hiểu rõ thông tin sản phẩm.

### Actor: Anonymous

### UC066 - Xem mô tả sản phẩm.

- Tên: Xem mô tả sản phẩm.
- Mã: UC066
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem mô tả sản phẩm." trong package "Quản Lý Mô Tả Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem mô tả sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Customer

### UC067 - Xem mô tả sản phẩm.

- Tên: Xem mô tả sản phẩm.
- Mã: UC067
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem mô tả sản phẩm." trong package "Quản Lý Mô Tả Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem mô tả sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC068 - Xem mô tả sản phẩm.

- Tên: Xem mô tả sản phẩm.
- Mã: UC068
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem mô tả sản phẩm." trong package "Quản Lý Mô Tả Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem mô tả sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC069 - Tạo mô tả sản phẩm.

- Tên: Tạo mô tả sản phẩm.
- Mã: UC069
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo mô tả sản phẩm." trong package "Quản Lý Mô Tả Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo mô tả sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC070 - Sửa mô tả sản phẩm.

- Tên: Sửa mô tả sản phẩm.
- Mã: UC070
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa mô tả sản phẩm." trong package "Quản Lý Mô Tả Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa mô tả sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC071 - Xóa mô tả sản phẩm.

- Tên: Xóa mô tả sản phẩm.
- Mã: UC071
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa mô tả sản phẩm." trong package "Quản Lý Mô Tả Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa mô tả sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Biến Thể Sản Phẩm

Mục đích nghiệp vụ: Quản lý các phiên bản cụ thể của sản phẩm như size, màu, SKU, trạng thái và tồn kho.

### Actor: Anonymous

### UC072 - Xem biến thể sản phẩm.

- Tên: Xem biến thể sản phẩm.
- Mã: UC072
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC073 - Chọn biến thể sản phẩm.

- Tên: Chọn biến thể sản phẩm.
- Mã: UC073
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Chọn biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Chọn biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Customer

### UC074 - Xem biến thể sản phẩm.

- Tên: Xem biến thể sản phẩm.
- Mã: UC074
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC075 - Chọn biến thể sản phẩm.

- Tên: Chọn biến thể sản phẩm.
- Mã: UC075
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Chọn biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Chọn biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Admin

### UC076 - Xem danh sách biến thể sản phẩm.

- Tên: Xem danh sách biến thể sản phẩm.
- Mã: UC076
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC077 - Tạo biến thể sản phẩm.

- Tên: Tạo biến thể sản phẩm.
- Mã: UC077
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC078 - Cập nhật thông tin biến thể sản phẩm.

- Tên: Cập nhật thông tin biến thể sản phẩm.
- Mã: UC078
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Cập nhật thông tin biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Cập nhật thông tin biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC079 - Xóa biến thể sản phẩm.

- Tên: Xóa biến thể sản phẩm.
- Mã: UC079
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa biến thể sản phẩm." trong package "Quản Lý Biến Thể Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa biến thể sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Ảnh Biến Thể

Mục đích nghiệp vụ: Quản lý hình ảnh hiển thị theo từng biến thể hoặc theo tùy chọn sản phẩm.

### Actor: Anonymous

### UC080 - Xem ảnh biến thể.

- Tên: Xem ảnh biến thể.
- Mã: UC080
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem ảnh biến thể." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem ảnh biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Customer

### UC081 - Xem ảnh biến thể.

- Tên: Xem ảnh biến thể.
- Mã: UC081
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem ảnh biến thể." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem ảnh biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC082 - Xem danh sách ảnh biến thể.

- Tên: Xem danh sách ảnh biến thể.
- Mã: UC082
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách ảnh biến thể." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách ảnh biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC083 - Tạo ảnh biến thể.

- Tên: Tạo ảnh biến thể.
- Mã: UC083
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo ảnh biến thể." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo ảnh biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC084 - Sửa ảnh biến thể.

- Tên: Sửa ảnh biến thể.
- Mã: UC084
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa ảnh biến thể." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa ảnh biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC085 - Xóa ảnh biến thể.

- Tên: Xóa ảnh biến thể.
- Mã: UC085
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa ảnh biến thể." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa ảnh biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC086 - Xem ảnh dùng chung theo tùy chọn.

- Tên: Xem ảnh dùng chung theo tùy chọn.
- Mã: UC086
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem ảnh dùng chung theo tùy chọn." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem ảnh dùng chung theo tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC087 - Tạo ảnh dùng chung theo tùy chọn.

- Tên: Tạo ảnh dùng chung theo tùy chọn.
- Mã: UC087
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo ảnh dùng chung theo tùy chọn." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo ảnh dùng chung theo tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC088 - Xóa ảnh dùng chung theo tùy chọn.

- Tên: Xóa ảnh dùng chung theo tùy chọn.
- Mã: UC088
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa ảnh dùng chung theo tùy chọn." trong package "Quản Lý Ảnh Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa ảnh dùng chung theo tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Giá Biến Thể

Mục đích nghiệp vụ: Quản lý giá bán, giá khuyến mãi và giá theo tùy chọn của từng biến thể sản phẩm.

### Actor: Anonymous

### UC089 - Xem giá biến thể.

- Tên: Xem giá biến thể.
- Mã: UC089
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC090 - Xem giá theo tùy chọn.

- Tên: Xem giá theo tùy chọn.
- Mã: UC090
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem giá theo tùy chọn." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem giá theo tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Customer

### UC091 - Xem giá biến thể.

- Tên: Xem giá biến thể.
- Mã: UC091
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC092 - Xem giá theo tùy chọn.

- Tên: Xem giá theo tùy chọn.
- Mã: UC092
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem giá theo tùy chọn." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem giá theo tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC093 - Xem danh sách giá biến thể.

- Tên: Xem danh sách giá biến thể.
- Mã: UC093
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC094 - Xem chi tiết giá biến thể.

- Tên: Xem chi tiết giá biến thể.
- Mã: UC094
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem chi tiết giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem chi tiết giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC095 - Tạo giá biến thể.

- Tên: Tạo giá biến thể.
- Mã: UC095
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC096 - Sửa giá biến thể.

- Tên: Sửa giá biến thể.
- Mã: UC096
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC097 - Xóa giá biến thể.

- Tên: Xóa giá biến thể.
- Mã: UC097
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC098 - Tính giá biến thể.

- Tên: Tính giá biến thể.
- Mã: UC098
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tính giá biến thể." trong package "Quản Lý Giá Biến Thể", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tính giá biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Tùy Chọn Sản Phẩm

Mục đích nghiệp vụ: Quản lý các tùy chọn như size, màu hoặc thuộc tính khác để gán cho biến thể sản phẩm.

### Actor: Anonymous

### UC099 - Xem tùy chọn sản phẩm.

- Tên: Xem tùy chọn sản phẩm.
- Mã: UC099
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Xem tùy chọn sản phẩm." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Xem tùy chọn sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC100 - Chọn tùy chọn sản phẩm.

- Tên: Chọn tùy chọn sản phẩm.
- Mã: UC100
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Chọn tùy chọn sản phẩm." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Chọn tùy chọn sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Customer

### UC101 - Xem tùy chọn sản phẩm.

- Tên: Xem tùy chọn sản phẩm.
- Mã: UC101
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem tùy chọn sản phẩm." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem tùy chọn sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC102 - Chọn tùy chọn sản phẩm.

- Tên: Chọn tùy chọn sản phẩm.
- Mã: UC102
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Chọn tùy chọn sản phẩm." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Chọn tùy chọn sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Admin

### UC103 - Xem danh sách loại tùy chọn.

- Tên: Xem danh sách loại tùy chọn.
- Mã: UC103
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách loại tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách loại tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC104 - Tạo loại tùy chọn.

- Tên: Tạo loại tùy chọn.
- Mã: UC104
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo loại tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo loại tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC105 - Sửa loại tùy chọn.

- Tên: Sửa loại tùy chọn.
- Mã: UC105
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa loại tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa loại tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC106 - Xóa loại tùy chọn.

- Tên: Xóa loại tùy chọn.
- Mã: UC106
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa loại tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa loại tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC107 - Xem danh sách giá trị tùy chọn.

- Tên: Xem danh sách giá trị tùy chọn.
- Mã: UC107
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách giá trị tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách giá trị tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC108 - Tạo giá trị tùy chọn.

- Tên: Tạo giá trị tùy chọn.
- Mã: UC108
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Tạo giá trị tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Tạo giá trị tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC109 - Sửa giá trị tùy chọn.

- Tên: Sửa giá trị tùy chọn.
- Mã: UC109
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Sửa giá trị tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Sửa giá trị tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC110 - Xóa giá trị tùy chọn.

- Tên: Xóa giá trị tùy chọn.
- Mã: UC110
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xóa giá trị tùy chọn." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xóa giá trị tùy chọn." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC111 - Gán giá trị tùy chọn cho biến thể.

- Tên: Gán giá trị tùy chọn cho biến thể.
- Mã: UC111
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Gán giá trị tùy chọn cho biến thể." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Gán giá trị tùy chọn cho biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC112 - Bỏ gán giá trị tùy chọn khỏi biến thể.

- Tên: Bỏ gán giá trị tùy chọn khỏi biến thể.
- Mã: UC112
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Bỏ gán giá trị tùy chọn khỏi biến thể." trong package "Quản Lý Tùy Chọn Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Bỏ gán giá trị tùy chọn khỏi biến thể." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Giỏ Hàng

Mục đích nghiệp vụ: Cho phép khách hàng lưu sản phẩm muốn mua, điều chỉnh số lượng và chọn sản phẩm để thanh toán.

### Actor: Customer

### UC113 - Xem giỏ hàng.

- Tên: Xem giỏ hàng.
- Mã: UC113
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem giỏ hàng." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem giỏ hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC114 - Xem số lượng sản phẩm trong giỏ hàng.

- Tên: Xem số lượng sản phẩm trong giỏ hàng.
- Mã: UC114
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem số lượng sản phẩm trong giỏ hàng." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem số lượng sản phẩm trong giỏ hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC115 - Thêm sản phẩm vào giỏ hàng.

- Tên: Thêm sản phẩm vào giỏ hàng.
- Mã: UC115
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Thêm sản phẩm vào giỏ hàng." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Thêm sản phẩm vào giỏ hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Sản phẩm hoặc biến thể không tồn tại, ngừng kinh doang hoặc không đủ tồn kho.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC116 - Cập nhật số lượng sản phẩm trong giỏ hàng.

- Tên: Cập nhật số lượng sản phẩm trong giỏ hàng.
- Mã: UC116
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Cập nhật số lượng sản phẩm trong giỏ hàng." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Cập nhật số lượng sản phẩm trong giỏ hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Sản phẩm hoặc biến thể không tồn tại, ngừng kinh doang hoặc không đủ tồn kho.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC117 - Xóa sản phẩm khỏi giỏ hàng.

- Tên: Xóa sản phẩm khỏi giỏ hàng.
- Mã: UC117
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xóa sản phẩm khỏi giỏ hàng." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xóa sản phẩm khỏi giỏ hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC118 - Chọn sản phẩm để thanh toán.

- Tên: Chọn sản phẩm để thanh toán.
- Mã: UC118
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Chọn sản phẩm để thanh toán." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Chọn sản phẩm để thanh toán." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC119 - Bỏ chọn sản phẩm thanh toán.

- Tên: Bỏ chọn sản phẩm thanh toán.
- Mã: UC119
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Bỏ chọn sản phẩm thanh toán." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Bỏ chọn sản phẩm thanh toán." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC120 - Đi đến trang checkout.

- Tên: Đi đến trang checkout.
- Mã: UC120
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Đi đến trang checkout." trong package "Quản Lý Giỏ Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Đi đến trang checkout." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn sản phẩm hoặc đơn hàng cần thanh toán và mở màn hình checkout.
- Bước 2: Người dùng chọn phương thức thanh toán hoặc xác nhận thông tin thanh toán.
- Bước 3: Frontend gửi yêu cầu checkout hoặc khởi tạo thanh toán lên backend.
- Bước 4: Backend kiểm tra đơn hàng, tổng tiền, phương thức thanh toán và tạo giao dịch tương ứng.
- Bước 5: Hệ thống trả kết quả thanh toán, đường dẫn thanh toán hoặc trạng thái đơn hàng sau checkout.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Đơn Hàng

Mục đích nghiệp vụ: Quản lý quá trình đặt hàng, xem lịch sử đơn hàng và xử lý trạng thái đơn hàng.

### Actor: Customer

### UC121 - Tạo đơn hàng.

- Tên: Tạo đơn hàng.
- Mã: UC121
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Tạo đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Tạo đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Sản phẩm hoặc biến thể không tồn tại, ngừng kinh doang hoặc không đủ tồn kho.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC122 - Xem lịch sử đơn hàng của mình.

- Tên: Xem lịch sử đơn hàng của mình.
- Mã: UC122
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem lịch sử đơn hàng của mình." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem lịch sử đơn hàng của mình." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC123 - Xem chi tiết đơn hàng của mình.

- Tên: Xem chi tiết đơn hàng của mình.
- Mã: UC123
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem chi tiết đơn hàng của mình." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem chi tiết đơn hàng của mình." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC124 - Xem danh sách sản phẩm trong đơn hàng.

- Tên: Xem danh sách sản phẩm trong đơn hàng.
- Mã: UC124
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem danh sách sản phẩm trong đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem danh sách sản phẩm trong đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC125 - Xem tổng tiền đơn hàng.

- Tên: Xem tổng tiền đơn hàng.
- Mã: UC125
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem tổng tiền đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem tổng tiền đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC126 - Xem trạng thái đơn hàng.

- Tên: Xem trạng thái đơn hàng.
- Mã: UC126
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem trạng thái đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem trạng thái đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC127 - Hủy đơn hàng.

- Tên: Hủy đơn hàng.
- Mã: UC127
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Hủy đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Hủy đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Admin

### UC128 - Xem danh sách đơn hàng.

- Tên: Xem danh sách đơn hàng.
- Mã: UC128
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC129 - Lọc đơn hàng theo trạng thái.

- Tên: Lọc đơn hàng theo trạng thái.
- Mã: UC129
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Lọc đơn hàng theo trạng thái." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Lọc đơn hàng theo trạng thái." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC130 - Lọc đơn hàng theo ngày.

- Tên: Lọc đơn hàng theo ngày.
- Mã: UC130
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Lọc đơn hàng theo ngày." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Lọc đơn hàng theo ngày." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC131 - Lọc đơn hàng theo khách hàng.

- Tên: Lọc đơn hàng theo khách hàng.
- Mã: UC131
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Lọc đơn hàng theo khách hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Lọc đơn hàng theo khách hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC132 - Xem chi tiết đơn hàng.

- Tên: Xem chi tiết đơn hàng.
- Mã: UC132
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem chi tiết đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem chi tiết đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC133 - Xem danh sách sản phẩm trong đơn hàng.

- Tên: Xem danh sách sản phẩm trong đơn hàng.
- Mã: UC133
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem danh sách sản phẩm trong đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem danh sách sản phẩm trong đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC134 - Xem tổng tiền đơn hàng.

- Tên: Xem tổng tiền đơn hàng.
- Mã: UC134
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem tổng tiền đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem tổng tiền đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC135 - Xem trạng thái đơn hàng.

- Tên: Xem trạng thái đơn hàng.
- Mã: UC135
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem trạng thái đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem trạng thái đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC136 - Thêm sản phẩm vào đơn hàng.

- Tên: Thêm sản phẩm vào đơn hàng.
- Mã: UC136
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Thêm sản phẩm vào đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Thêm sản phẩm vào đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Sản phẩm hoặc biến thể không tồn tại, ngừng kinh doang hoặc không đủ tồn kho.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC137 - Hoàn tác thao tác đơn hàng.

- Tên: Hoàn tác thao tác đơn hàng.
- Mã: UC137
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Hoàn tác thao tác đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Hoàn tác thao tác đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống hoàn tất xử lý use case và phản hồi kết quả cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn đơn hàng hoặc thao tác vận hành cần thực hiện.
- Bước 2: Người dùng nhập dữ liệu bổ sung nếu có hoặc xác nhận thao tác trên đơn hàng.
- Bước 3: Frontend gửi yêu cầu thao tác đơn hàng lên backend.
- Bước 4: Backend kiểm tra trạng thái đơn hiện tại, điều kiện nghiệp vụ và thực hiện cập nhật tương ứng.
- Bước 5: Hệ thống trả kết quả thành công cùng trạng thái đơn hàng mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC138 - Cập nhật trạng thái đơn hàng.

- Tên: Cập nhật trạng thái đơn hàng.
- Mã: UC138
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Cập nhật trạng thái đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Cập nhật trạng thái đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC139 - Chuyển đơn hàng sang đang giao.

- Tên: Chuyển đơn hàng sang đang giao.
- Mã: UC139
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Chuyển đơn hàng sang đang giao." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Chuyển đơn hàng sang đang giao." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC140 - Hoàn tất giao hàng.

- Tên: Hoàn tất giao hàng.
- Mã: UC140
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Hoàn tất giao hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Hoàn tất giao hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC141 - Hủy đơn hàng.

- Tên: Hủy đơn hàng.
- Mã: UC141
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Hủy đơn hàng." trong package "Quản Lý Đơn Hàng", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Hủy đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Thanh Toán

Mục đích nghiệp vụ: Cho phép khách hàng chọn phương thức thanh toán và cho phép Admin kiểm tra thông tin thanh toán của đơn hàng.

### Actor: Customer

### UC142 - Chọn phương thức thanh toán.

- Tên: Chọn phương thức thanh toán.
- Mã: UC142
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Chọn phương thức thanh toán." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Chọn phương thức thanh toán." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC143 - Thanh toán COD.

- Tên: Thanh toán COD.
- Mã: UC143
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Thanh toán COD." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Thanh toán COD." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Phiên thanh toán không hợp lệ, đã hết hạn hoặc phản hồi cổng thanh toán không đúng.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn sản phẩm hoặc đơn hàng cần thanh toán và mở màn hình checkout.
- Bước 2: Người dùng chọn phương thức thanh toán hoặc xác nhận thông tin thanh toán.
- Bước 3: Frontend gửi yêu cầu checkout hoặc khởi tạo thanh toán lên backend.
- Bước 4: Backend kiểm tra đơn hàng, tổng tiền, phương thức thanh toán và tạo giao dịch tương ứng.
- Bước 5: Hệ thống trả kết quả thanh toán, đường dẫn thanh toán hoặc trạng thái đơn hàng sau checkout.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC144 - Khởi tạo thanh toán VNPAY.

- Tên: Khởi tạo thanh toán VNPAY.
- Mã: UC144
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Khởi tạo thanh toán VNPAY." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Khởi tạo thanh toán VNPAY." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Phiên thanh toán không hợp lệ, đã hết hạn hoặc phản hồi cổng thanh toán không đúng.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC145 - Xem kết quả thanh toán thành công.

- Tên: Xem kết quả thanh toán thành công.
- Mã: UC145
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem kết quả thanh toán thành công." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem kết quả thanh toán thành công." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Phiên thanh toán không hợp lệ, đã hết hạn hoặc phản hồi cổng thanh toán không đúng.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC146 - Xem kết quả thanh toán thất bại.

- Tên: Xem kết quả thanh toán thất bại.
- Mã: UC146
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem kết quả thanh toán thất bại." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem kết quả thanh toán thất bại." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Phiên thanh toán không hợp lệ, đã hết hạn hoặc phản hồi cổng thanh toán không đúng.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### Actor: Admin

### UC147 - Xem thông tin thanh toán.

- Tên: Xem thông tin thanh toán.
- Mã: UC147
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem thông tin thanh toán." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem thông tin thanh toán." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC148 - Xem phương thức thanh toán của đơn hàng.

- Tên: Xem phương thức thanh toán của đơn hàng.
- Mã: UC148
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem phương thức thanh toán của đơn hàng." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem phương thức thanh toán của đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC149 - Xem kết quả thanh toán của đơn hàng.

- Tên: Xem kết quả thanh toán của đơn hàng.
- Mã: UC149
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem kết quả thanh toán của đơn hàng." trong package "Quản Lý Thanh Toán", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem kết quả thanh toán của đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Phiên thanh toán không hợp lệ, đã hết hạn hoặc phản hồi cổng thanh toán không đúng.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

## Package: Quản Lý Theo Dõi Sản Phẩm

Mục đích nghiệp vụ: Cho phép khách hàng theo dõi sản phẩm quan tâm.

### Actor: Customer

### UC150 - Đăng ký theo dõi sản phẩm.

- Tên: Đăng ký theo dõi sản phẩm.
- Mã: UC150
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Đăng ký theo dõi sản phẩm." trong package "Quản Lý Theo Dõi Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Đăng ký theo dõi sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### UC151 - Xem sản phẩm đang theo dõi.

- Tên: Xem sản phẩm đang theo dõi.
- Mã: UC151
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem sản phẩm đang theo dõi." trong package "Quản Lý Theo Dõi Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem sản phẩm đang theo dõi." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC152 - Hủy theo dõi sản phẩm.

- Tên: Hủy theo dõi sản phẩm.
- Mã: UC152
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Hủy theo dõi sản phẩm." trong package "Quản Lý Theo Dõi Sản Phẩm", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Hủy theo dõi sản phẩm." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống ghi nhận thao tác loại bỏ hoặc kết thúc phiên làm việc theo đúng yêu cầu.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Đối tượng nghiệp vụ không tồn tại, đang bị ràng buộc hoặc không ở trạng thái cho phép thao tác.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần xóa hoặc hủy.
- Bước 2: Người dùng xác nhận thao tác xóa hoặc hủy trên giao diện.
- Bước 3: Frontend gửi yêu cầu xóa hoặc hủy lên backend.
- Bước 4: Backend kiểm tra ràng buộc dữ liệu, thực hiện xóa hoặc chuyển trạng thái hủy phù hợp.
- Bước 5: Hệ thống trả kết quả thành công và cập nhật lại danh sách hoặc trạng thái bản ghi.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Thông Báo

Mục đích nghiệp vụ: Cho phép khách hàng xem và quản lý trạng thái đọc của thông báo.

### Actor: Customer

### UC153 - Xem thông báo.

- Tên: Xem thông báo.
- Mã: UC153
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Xem thông báo." trong package "Quản Lý Thông Báo", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Xem thông báo." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC154 - Đánh dấu thông báo đã đọc.

- Tên: Đánh dấu thông báo đã đọc.
- Mã: UC154
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Đánh dấu thông báo đã đọc." trong package "Quản Lý Thông Báo", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Đánh dấu thông báo đã đọc." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu hiện có được cập nhật thành công và lưu vết trạng thái mới trong hệ thống.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng chọn bản ghi cần chỉnh sửa hoặc thao tác trạng thái.
- Bước 2: Người dùng thay đổi thông tin cần cập nhật hoặc xác nhận thao tác trạng thái.
- Bước 3: Frontend gửi yêu cầu cập nhật lên backend.
- Bước 4: Backend kiểm tra trạng thái hiện tại, validate dữ liệu và lưu thay đổi.
- Bước 5: Hệ thống trả kết quả cập nhật thành công và hiển thị trạng thái mới.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

## Package: Quản Lý Thống Kê

Mục đích nghiệp vụ: Cho phép Admin xem số liệu doanh thu và tình hình đơn hàng.

### Actor: Admin

### UC155 - Xem thống kê doanh thu.

- Tên: Xem thống kê doanh thu.
- Mã: UC155
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem thống kê doanh thu." trong package "Quản Lý Thống Kê", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem thống kê doanh thu." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC156 - Lọc thống kê theo thời gian.

- Tên: Lọc thống kê theo thời gian.
- Mã: UC156
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Lọc thống kê theo thời gian." trong package "Quản Lý Thống Kê", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Lọc thống kê theo thời gian." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC157 - Xem tổng doanh thu.

- Tên: Xem tổng doanh thu.
- Mã: UC157
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem tổng doanh thu." trong package "Quản Lý Thống Kê", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem tổng doanh thu." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC158 - Xem số lượng đơn hàng.

- Tên: Xem số lượng đơn hàng.
- Mã: UC158
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem số lượng đơn hàng." trong package "Quản Lý Thống Kê", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem số lượng đơn hàng." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

### UC159 - Xem biểu đồ doanh thu.

- Tên: Xem biểu đồ doanh thu.
- Mã: UC159
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Xem biểu đồ doanh thu." trong package "Quản Lý Thống Kê", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Xem biểu đồ doanh thu." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Hệ thống trả về đúng thõng tin theo yêu cầu; không làm thay đổi dữ liệu nghiệp vụ.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không thay đổi dữ liệu; hệ thống giữ nguyên trạng thái trước khi yêu cầu được gời.
- Luồng chính:
- Bước 1: Người dùng mở chức năng và nhập tiêu chí tra cứu hoặc chọn bộ lọc cần áp dụng.
- Bước 2: Frontend gửi yêu cầu lấy dữ liệu lên backend theo tiêu chí hiện tại.
- Bước 3: Backend kiểm tra điều kiện truy cập, truy vấn dữ liệu phù hợp và đóng gói kết quả.
- Bước 4: Hệ thống trả danh sách hoặc thông tin chi tiết để hiển thị lên giao diện.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước 4: nếu không có dữ liệu phù hợp, hệ thống hiển thị danh sách rỗng hoặc thông báo không tìm thấy kết quả.

## Package: Hỗ Trợ AI

Mục đích nghiệp vụ: Cho phép người dùng gửi câu hỏi đến trợ lý AI.

### Actor: Anonymous

### UC160 - Gửi câu hỏi AI.

- Tên: Gửi câu hỏi AI.
- Mã: UC160
- Mô tả: Cho phép Anonymous thực hiện nghiệp vụ "Gửi câu hỏi AI." trong package "Hỗ Trợ AI", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Anonymous
- Sự kiện kích hoạt: Anonymous chọn chức năng "Gửi câu hỏi AI." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Người dùng chưa đăng nhập, hệ thống đang hoạt động bình thường.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Customer

### UC161 - Gửi câu hỏi AI.

- Tên: Gửi câu hỏi AI.
- Mã: UC161
- Mô tả: Cho phép Customer thực hiện nghiệp vụ "Gửi câu hỏi AI." trong package "Hỗ Trợ AI", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Customer
- Sự kiện kích hoạt: Customer chọn chức năng "Gửi câu hỏi AI." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Khách hàng đã đăng nhập và có quyền sử dụng chức năng tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

### Actor: Admin

### UC162 - Gửi câu hỏi AI.

- Tên: Gửi câu hỏi AI.
- Mã: UC162
- Mô tả: Cho phép Admin thực hiện nghiệp vụ "Gửi câu hỏi AI." trong package "Hỗ Trợ AI", bảo đảm đúng vai trò và phản hồi đầy đủ kết quả xử lý.
- Tác nhân: Admin
- Sự kiện kích hoạt: Admin chọn chức năng "Gửi câu hỏi AI." từ giao diện hoặc điều hướng nghiệp vụ liên quan.
- Tiền điều kiện: Quản trị viên đã đăng nhập và có quyền truy cập package nghiệp vụ tương ứng.
- Hậu điều kiện: Dữ liệu mới được ghi nhận thành công và hiển thị trạng thái cập nhật cho người dùng.
- Tình huống lỗi:
- Người dùng không có quyền hoặc phiên làm việc không hợp lệ.
- Dữ liệu đầu vào không hợp lệ hoặc bản ghi mục tiêu không tồn tại.
- Có lỗi hạ tầng khi truy cập cơ sở dữ liệu hoặc dịch vụ liên quan.
- Trạng thái hệ thống khi lỗi: Không ghi nhận thay đổi nghiệp vụ; mọi cập nhật dở dang phải được rollback hoặc bị từ chối.
- Luồng chính:
- Bước 1: Người dùng mở form chức năng tạo mới.
- Bước 2: Người dùng nhập thông tin cần tạo và xác nhận lưu.
- Bước 3: Frontend gửi dữ liệu tạo mới lên backend.
- Bước 4: Backend kiểm tra hợp lệ nghiệp vụ, tạo bản ghi mới và lưu xuống cơ sở dữ liệu.
- Bước 5: Hệ thống trả kết quả tạo thành công và hiển thị dữ liệu vừa tạo hoặc danh sách đã cập nhật.
- Luồng thay thế:
- Luồng thay thế 1: Tại bước xử lý backend: nếu dữ liệu không hợp lệ hoặc trạng thái hiện tại không cho phép thao tác, hệ thống từ chối yêu cầu và trả thông báo lỗi.
- Luồng thay thế 2: Tại bước xử lý backend: nếu có lỗi hạ tầng hoặc lỗi cơ sở dữ liệu, hệ thống không ghi nhận thay đổi và trả thông báo thất bại.

