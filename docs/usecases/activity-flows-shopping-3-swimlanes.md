# Luồng Activity Use Case Mua Sắm UrbanStep

Tài liệu này mô tả luồng để vẽ activity diagram cho 7 use case phía khách hàng, dùng 3 swimlane cố định:
- Actor
- Application
- Database

## 1. Tìm kiếm sản phẩm

### Mục tiêu
Khách hàng nhập từ khóa và xem danh sách sản phẩm phù hợp.

### Swimlane
- Actor: nhập từ khóa, gửi yêu cầu tìm kiếm.
- Application: đọc từ khóa trên URL, lọc danh sách sản phẩm đang có trên app, sắp xếp và phân trang.
- Database: cung cấp dữ liệu sản phẩm nền ban đầu khi app tải danh mục.

### Luồng chính
1. Actor mở trang tìm kiếm sản phẩm.
2. Application kiểm tra tham số `q` trên URL.
3. Decision 1: Có từ khóa hay không?
4. Nếu có, Actor nhập hoặc chỉnh sửa từ khóa rồi nhấn `Tìm kiếm`.
5. Application cập nhật lại tham số `q` trên URL.
6. Application lấy danh sách sản phẩm hiển thị đã được nạp trước đó từ bộ nhớ app.
7. Application chuẩn hóa từ khóa và nội dung sản phẩm.
8. Application lọc các sản phẩm có tên, tùy chọn hoặc mô tả chứa từ khóa.
9. Application sắp xếp kết quả theo tiêu chí đang chọn.
10. Application phân trang danh sách kết quả.
11. Decision 2: Có sản phẩm phù hợp hay không?
12. Application hiển thị danh sách sản phẩm tìm thấy cho Actor.

### Nhánh decision để vẽ
- Decision 1: Có từ khóa?
- 1.1 Có: tiếp tục bước lọc dữ liệu.
- 1.2 Không: Application hiển thị thông báo `Nhập từ khóa để bắt đầu tìm kiếm sản phẩm`.
- Decision 2: Có kết quả?
- 2.1 Có: hiển thị danh sách sản phẩm và số trang.
- 2.2 Không: hiển thị thông báo `Không tìm thấy sản phẩm phù hợp`.

## 2. Lọc sản phẩm

### Mục tiêu
Khách hàng thu hẹp danh sách sản phẩm theo giá, danh mục và nhà cung cấp.

### Swimlane
- Actor: chọn bộ lọc giá, danh mục, nhà cung cấp.
- Application: áp dụng điều kiện lọc trên danh sách sản phẩm tìm được.
- Database: cung cấp danh sách sản phẩm, danh mục và nhà cung cấp khi trang được tải.

### Luồng chính
1. Actor đang ở trang danh sách hoặc trang kết quả tìm kiếm.
2. Application hiển thị bộ lọc giá, danh mục và nhà cung cấp.
3. Actor chọn hoặc bỏ chọn các điều kiện lọc.
4. Application nhận bộ giá trị lọc mới.
5. Application chuẩn hóa khoảng giá tối thiểu và tối đa.
6. Application duyệt danh sách sản phẩm hiện có.
7. Application kiểm tra từng sản phẩm có thỏa điều kiện giá, danh mục và nhà cung cấp hay không.
8. Application giữ lại các sản phẩm hợp lệ.
9. Decision 1: Có điều kiện lọc nào được chọn hay không?
10. Application cập nhật số lượng kết quả và danh sách sau lọc.
11. Decision 2: Danh sách sau lọc có rỗng hay không?
12. Application hiển thị danh sách đã lọc cho Actor.

### Nhánh decision để vẽ
- Decision 1: Có chọn bộ lọc?
- 1.1 Có: Application áp dụng điều kiện lọc tương ứng.
- 1.2 Không: Application giữ nguyên toàn bộ danh sách hiện tại.
- Decision 2: Có sản phẩm sau lọc?
- 2.1 Có: hiển thị danh sách và số lượng kết quả.
- 2.2 Không: hiển thị trạng thái không có sản phẩm phù hợp.

## 3. Xem chi tiết sản phẩm

### Mục tiêu
Khách hàng mở trang chi tiết để xem thông tin, ảnh, biến thể và giá của sản phẩm.

### Swimlane
- Actor: chọn một sản phẩm từ danh sách.
- Application: lấy `productId`, tải dữ liệu sản phẩm, biến thể, ảnh và giá.
- Database: trả về dữ liệu sản phẩm, biến thể, liên kết option, ảnh và bảng giá.

### Luồng chính
1. Actor nhấn vào một sản phẩm.
2. Application điều hướng đến trang chi tiết với tham số `id`.
3. Decision 1: `productId` có hợp lệ hay không?
4. Application tìm sản phẩm tương ứng trong danh sách sản phẩm đã nạp.
5. Application gửi yêu cầu lấy danh sách biến thể của sản phẩm.
6. Database trả về các biến thể của sản phẩm.
7. Application chọn biến thể đầu tiên đang hoạt động làm biến thể mặc định.
8. Application gửi yêu cầu lấy ảnh của biến thể, các option value của biến thể và bảng giá của biến thể.
9. Database trả về dữ liệu ảnh, option value và bảng giá.
10. Application xác định ảnh đang hiển thị, giá hiện hành và tồn kho của biến thể mặc định.
11. Decision 2: Có tải được dữ liệu chi tiết hay không?
12. Application hiển thị đầy đủ thông tin chi tiết cho Actor.

### Nhánh decision để vẽ
- Decision 1: `productId` hợp lệ?
- 1.1 Có: tiếp tục tải dữ liệu chi tiết.
- 1.2 Không: Application hiển thị trạng thái `Không tìm thấy sản phẩm`.
- Decision 2: Tải dữ liệu thành công?
- 2.1 Có: hiển thị trang chi tiết.
- 2.2 Không: Application hiển thị lỗi tải danh sách biến thể hoặc dữ liệu ảnh/giá/tùy chọn.

## 4. Chọn biến thể

### Mục tiêu
Khách hàng đổi sang một biến thể khác của cùng sản phẩm để xem tồn kho, ảnh và tùy chọn đi kèm.

### Swimlane
- Actor: chọn một biến thể trong danh sách biến thể.
- Application: cập nhật biến thể đang active và tải lại dữ liệu liên quan.
- Database: trả về ảnh, option value và giá của biến thể được chọn.

### Luồng chính
1. Actor đang ở trang chi tiết sản phẩm.
2. Actor nhấn chọn một biến thể.
3. Application cập nhật `activeVariant`.
4. Decision 1: Biến thể được chọn có hợp lệ hay không?
5. Application gửi yêu cầu lấy ảnh theo biến thể.
6. Application gửi yêu cầu lấy bảng giá theo biến thể.
7. Application đối chiếu danh sách option value gắn với biến thể.
8. Database trả về ảnh, giá và liên kết option value của biến thể.
9. Application chọn ảnh mặc định đầu tiên của biến thể.
10. Application cập nhật tồn kho và trạng thái có thể mua.
11. Decision 2: Biến thể còn hàng hay không?
12. Application hiển thị biến thể mới cho Actor.

### Nhánh decision để vẽ
- Decision 1: Biến thể hợp lệ?
- 1.1 Có: tiếp tục tải dữ liệu của biến thể.
- 1.2 Không: Application giữ nguyên biến thể trước đó hoặc báo không tải được dữ liệu.
- Decision 2: Còn hàng?
- 2.1 Có: cho phép chọn số lượng và thêm vào giỏ.
- 2.2 Không: hiển thị `Hết hàng`, khóa thao tác mua.

## 5. Xem giá biến thể

### Mục tiêu
Khách hàng xem giá hiện hành của biến thể, gồm giá gốc, giá giảm và giá theo hạng thành viên nếu có.

### Swimlane
- Actor: mở trang chi tiết hoặc đổi biến thể/tùy chọn.
- Application: xác định dòng giá hiệu lực, tính giá cuối cùng và cập nhật giao diện.
- Database: trả về bảng giá của biến thể và giá đã tính theo hạng khách hàng.

### Luồng chính
1. Actor mở chi tiết sản phẩm hoặc chọn một biến thể khác.
2. Application gửi yêu cầu lấy danh sách giá của biến thể.
3. Database trả về các dòng giá của biến thể.
4. Application chọn dòng giá đang còn hiệu lực theo thời gian.
5. Decision 1: Có dòng giá hiệu lực hay không?
6. Application gửi yêu cầu tính giá theo hạng khách hàng hoặc hạng mặc định.
7. Database trả về giá đã tính, hạng áp dụng và tỷ lệ giảm.
8. Application cộng thêm giá của option value đang chọn nếu có.
9. Decision 2: Có giảm giá hoặc ưu đãi hạng hay không?
10. Application cập nhật `finalPrice`, `oldPrice` và số tiền tiết kiệm.
11. Application hiển thị giá biến thể cho Actor.

### Nhánh decision để vẽ
- Decision 1: Có giá hiệu lực?
- 1.1 Có: tiếp tục tính giá cuối cùng.
- 1.2 Không: Application dùng giá gần nhất hoặc hiển thị giá mặc định 0.
- Decision 2: Có ưu đãi?
- 2.1 Có: hiển thị giá cũ, giá mới và mức tiết kiệm.
- 2.2 Không: chỉ hiển thị giá hiện tại.

## 6. Thêm sản phẩm vào giỏ hàng

### Mục tiêu
Khách hàng thêm biến thể sản phẩm đang xem vào giỏ hàng.

### Swimlane
- Actor: chọn biến thể, số lượng, tùy chọn rồi nhấn `Thêm vào giỏ hàng`.
- Application: kiểm tra đăng nhập, gửi yêu cầu thêm giỏ hàng và xử lý phản hồi.
- Database: kiểm tra tồn kho, tạo hoặc cập nhật cart item, tính lại tổng giỏ hàng.

### Luồng chính
1. Actor chọn biến thể, tùy chọn và số lượng mong muốn.
2. Actor nhấn `Thêm vào giỏ hàng`.
3. Decision 1: Actor đã đăng nhập hay chưa?
4. Application lấy `variantId`, `quantity` và `optionalValueId` đang chọn.
5. Application gửi yêu cầu `AddToCart` lên backend.
6. Database kiểm tra biến thể có tồn tại hay không.
7. Decision 2: Biến thể có hợp lệ hay không?
8. Database kiểm tra số lượng tồn kho của biến thể.
9. Decision 3: Số lượng yêu cầu có hợp lệ và đủ tồn kho hay không?
10. Database tìm giỏ hàng mở hiện tại của khách hàng.
11. Decision 4: Cart item đã tồn tại hay chưa?
12. Database tạo cart item mới hoặc cộng dồn số lượng vào item hiện có.
13. Database tính lại tổng tiền giỏ hàng và lưu thay đổi.
14. Application nhận kết quả thành công.
15. Application hiển thị thông báo đã thêm sản phẩm vào giỏ hàng.

### Nhánh decision để vẽ
- Decision 1: Đã đăng nhập?
- 1.1 Có: tiếp tục gửi yêu cầu thêm giỏ hàng.
- 1.2 Chưa: Application chuyển Actor sang trang đăng nhập.
- Decision 2: Biến thể hợp lệ?
- 2.1 Có: tiếp tục kiểm tra tồn kho.
- 2.2 Không: trả lỗi `Không tìm thấy biến thể`.
- Decision 3: Đủ tồn kho?
- 3.1 Có: tiếp tục tạo hoặc cập nhật cart item.
- 3.2 Không: trả lỗi `Sản phẩm đã hết hàng` hoặc `Số lượng vượt tồn kho`.
- Decision 4: Cart item đã tồn tại?
- 4.1 Chưa: tạo cart item mới.
- 4.2 Rồi: cộng dồn số lượng và cập nhật lại đơn giá, ảnh, tùy chọn.

## 7. Cập nhật số lượng sản phẩm trong giỏ hàng

### Mục tiêu
Khách hàng thay đổi số lượng của một sản phẩm đã có trong giỏ hàng.

### Swimlane
- Actor: tăng, giảm hoặc nhập lại số lượng sản phẩm trong giỏ.
- Application: gửi số lượng mới lên backend và cập nhật giao diện.
- Database: kiểm tra cart item, kiểm tra tồn kho, lưu số lượng mới và tính lại tổng giỏ hàng.

### Luồng chính
1. Actor mở trang giỏ hàng.
2. Actor tăng, giảm hoặc nhập số lượng mới cho một cart item.
3. Application nhận `itemId` và `quantity` mới.
4. Decision 1: Số lượng mới có lớn hơn 0 hay không?
5. Application gửi yêu cầu `UpdateQuantityCart` lên backend.
6. Database kiểm tra cart item có thuộc giỏ hàng đang mở của chính khách hàng hay không.
7. Decision 2: Cart item có tồn tại hợp lệ hay không?
8. Database lấy thông tin biến thể tương ứng của cart item.
9. Decision 3: Số lượng mới có vượt tồn kho hay không?
10. Database cập nhật số lượng cart item.
11. Database tính lại tổng tiền giỏ hàng.
12. Database lưu thay đổi.
13. Application nhận kết quả thành công và cập nhật lại giao diện giỏ hàng.

### Nhánh decision để vẽ
- Decision 1: Số lượng hợp lệ?
- 1.1 Có: tiếp tục gọi backend cập nhật giỏ hàng.
- 1.2 Không: Application báo `Số lượng phải lớn hơn 0`.
- Decision 2: Cart item hợp lệ?
- 2.1 Có: tiếp tục kiểm tra tồn kho.
- 2.2 Không: trả lỗi `Không tìm thấy sản phẩm trong giỏ`.
- Decision 3: Vượt tồn kho?
- 3.1 Không: lưu số lượng mới và tính lại tổng giỏ hàng.
- 3.2 Có: trả lỗi `Số lượng sản phẩm không đủ`.

## 8. Chọn sản phẩm để thanh toán

### Mục tiêu
Khách hàng đánh dấu những sản phẩm trong giỏ hàng sẽ được dùng để thanh toán.

### Swimlane
- Actor: tick hoặc bỏ tick từng sản phẩm, hoặc chọn tất cả trong giỏ hàng.
- Application: đổi trạng thái `isSelected` trên giao diện, gọi API toggle và cập nhật tóm tắt đơn hàng.
- Database: đổi cờ `IsSelected` của cart item và tính lại tổng giỏ hàng theo các item đang được chọn.

### Luồng chính
1. Actor mở trang giỏ hàng.
2. Application tải danh sách cart item và trạng thái `isSelected` hiện tại.
3. Actor tick chọn hoặc bỏ chọn một sản phẩm.
4. Application cập nhật tạm thời trạng thái `isSelected` trên giao diện.
5. Application gửi yêu cầu `ToggleItemSelected` cho cart item tương ứng.
6. Database kiểm tra cart item có thuộc giỏ hàng đang mở của chính khách hàng hay không.
7. Decision 1: Cart item có hợp lệ hay không?
8. Database đảo giá trị `IsSelected` của cart item.
9. Database tính lại `Subtotal`, `GrandTotal` và các số liệu của giỏ hàng theo item đang được chọn.
10. Database lưu thay đổi.
11. Application nhận kết quả và làm mới phần tóm tắt thanh toán.

### Nhánh decision để vẽ
- Decision 1: Cart item hợp lệ?
- 1.1 Có: đổi trạng thái chọn và tính lại tổng giỏ hàng.
- 1.2 Không: trả lỗi `Cart item not found`, Application tải lại giỏ hàng.

## 9. Đi đến trang checkout

### Mục tiêu
Khách hàng chuyển từ giỏ hàng sang trang xác nhận thanh toán với các sản phẩm đã chọn.

### Swimlane
- Actor: nhấn nút `Tiến hành thanh toán`.
- Application: kiểm tra số lượng item đã chọn và điều hướng sang trang checkout.
- Database: không phát sinh truy vấn mới bắt buộc ở thời điểm điều hướng, dùng dữ liệu giỏ hàng đã có.

### Luồng chính
1. Actor mở trang giỏ hàng.
2. Application hiển thị danh sách sản phẩm và phần tóm tắt đơn hàng.
3. Actor nhấn nút `Tiến hành thanh toán`.
4. Decision 1: Có ít nhất một sản phẩm đang được chọn hay không?
5. Application điều hướng đến trang `/checkout/confirm`.
6. Application tải lại danh sách `selectedItems` từ hook giỏ hàng tại trang checkout.
7. Decision 2: Sau khi vào trang checkout, số sản phẩm được chọn còn lớn hơn 0 hay không?
8. Application hiển thị màn hình xác nhận thanh toán.

### Nhánh decision để vẽ
- Decision 1: Có sản phẩm được chọn?
- 1.1 Có: cho phép điều hướng sang checkout.
- 1.2 Không: Application báo `Vui lòng chọn ít nhất 1 sản phẩm để thanh toán`.
- Decision 2: `selectedCount > 0` sau khi vào checkout?
- 2.1 Có: giữ người dùng ở trang checkout.
- 2.2 Không: Application tự điều hướng ngược về trang giỏ hàng.

## 10. Tạo đơn hàng

### Mục tiêu
Khách hàng xác nhận đặt hàng để hệ thống tạo đơn mới từ các sản phẩm đã chọn trong giỏ hàng.

### Swimlane
- Actor: kiểm tra thông tin giao hàng, chọn phương thức thanh toán, xác nhận đặt hàng.
- Application: kiểm tra dữ liệu khách hàng, gọi API checkout và điều hướng sang trang thành công hoặc thất bại.
- Database: tạo order, tạo order detail, trừ tồn kho, xóa cart item đã checkout và cập nhật lại giỏ hàng.

### Luồng chính
1. Actor mở trang checkout.
2. Application tải thông tin khách hàng hiện tại và danh sách sản phẩm đã chọn.
3. Decision 1: Thông tin giao hàng có đầy đủ và hợp lệ hay không?
4. Actor chọn phương thức thanh toán và nhập ghi chú nếu cần.
5. Actor nhấn nút xác nhận thanh toán.
6. Application lưu lại thông tin giao hàng mới nhất của khách hàng.
7. Application gửi yêu cầu `checkout` kèm `paymentCode` và `orderNote`.
8. Database mở transaction xử lý checkout.
9. Database lấy giỏ hàng đang mở và lọc các cart item có `IsSelected = true`.
10. Decision 2: Có sản phẩm được chọn để thanh toán hay không?
11. Database kiểm tra thông tin khách hàng và phương thức thanh toán.
12. Decision 3: Dữ liệu khách hàng và phương thức thanh toán có hợp lệ hay không?
13. Database kiểm tra các biến thể sản phẩm trong giỏ hàng.
14. Decision 4: Tất cả biến thể còn đủ tồn kho hay không?
15. Database tạo bản ghi đơn hàng và các dòng chi tiết đơn hàng.
16. Database trừ tồn kho theo số lượng đã đặt.
17. Database xóa các cart item đã checkout khỏi giỏ hàng.
18. Database cập nhật lại tổng tiền cho phần giỏ hàng còn lại.
19. Database lưu thay đổi và commit transaction.
20. Decision 5: Phương thức thanh toán có cần chuyển hướng sang cổng thanh toán hay không?
21. Application nhận kết quả checkout.
22. Application điều hướng đến trang thành công hoặc chuyển sang cổng thanh toán.

### Nhánh decision để vẽ
- Decision 1: Thông tin giao hàng hợp lệ?
- 1.1 Có: cho phép xác nhận đặt hàng.
- 1.2 Không: khóa nút đặt hàng hoặc báo người dùng cập nhật lại họ tên, số điện thoại, địa chỉ.
- Decision 2: Có sản phẩm được chọn?
- 2.1 Có: tiếp tục tạo đơn hàng.
- 2.2 Không: trả lỗi `Khong co san pham duoc chon de thanh toan`.
- Decision 3: Khách hàng và phương thức thanh toán hợp lệ?
- 3.1 Có: tiếp tục kiểm tra tồn kho.
- 3.2 Không: trả lỗi không tìm thấy khách hàng hoặc phương thức thanh toán không khả dụng.
- Decision 4: Đủ tồn kho?
- 4.1 Có: tạo đơn, trừ kho, xóa item khỏi giỏ.
- 4.2 Không: rollback transaction và trả lỗi biến thể không đủ số lượng.
- Decision 5: Cần redirect thanh toán?
- 5.1 Có: Application chuyển sang URL cổng thanh toán, ví dụ VNPAY.
- 5.2 Không: Application chuyển sang trang `checkout/success`.

## 11. Xem trạng thái đơn hàng

### Mục tiêu
Khách hàng theo dõi danh sách đơn hàng của mình và xem trạng thái hiện tại của từng đơn.

### Swimlane
- Actor: mở màn hình `Đơn hàng của tôi` và chọn xem chi tiết một đơn hàng.
- Application: tải danh sách đơn hàng, ánh xạ mã trạng thái sang nhãn hiển thị và mở popup chi tiết.
- Database: trả về danh sách đơn hàng của khách hàng và chi tiết đơn hàng được chọn.

### Luồng chính
1. Actor truy cập màn hình `Đơn hàng của tôi`.
2. Application gửi yêu cầu lấy danh sách đơn hàng của khách hàng hiện tại.
3. Database truy vấn các đơn hàng thuộc khách hàng đang đăng nhập.
4. Database trả về danh sách đơn hàng.
5. Application ánh xạ `orderStatus` sang nhãn hiển thị như `Chờ xác nhận`, `Đang đóng gói`, `Đang giao`, `Đã giao thành công`, `Đã hủy`.
6. Application hiển thị bảng danh sách đơn hàng cho Actor.
7. Actor nhấn `Xem chi tiết` tại một đơn hàng.
8. Application gửi yêu cầu lấy chi tiết đơn hàng theo `orderId`.
9. Database kiểm tra đơn hàng có thuộc khách hàng hiện tại hay không và trả về dữ liệu chi tiết.
10. Decision 1: Có tải được chi tiết đơn hàng hay không?
11. Application hiển thị popup chi tiết đơn hàng và trạng thái hiện tại.

### Nhánh decision để vẽ
- Decision 1: Tải được chi tiết đơn hàng?
- 1.1 Có: hiển thị danh sách sản phẩm, tổng tiền và trạng thái đơn.
- 1.2 Không: Application hiển thị lỗi `Không thể xem chi tiết đơn hàng`.
