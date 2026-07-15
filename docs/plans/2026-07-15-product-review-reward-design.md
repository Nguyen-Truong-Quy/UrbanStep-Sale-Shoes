# Product Review Reward Design

**Context**

UrbanStep da co loyalty point, voucher doi diem, va luong don hang giao thanh cong. Muc tieu patch nay la them review san pham de customer co the demo sau mua hang, dong thoi thuong them `AvailablePoint` de khuyen khich doi voucher.

**Quyet dinh nghiep vu**

- Customer chi duoc danh gia san pham thuoc don hang `DaGiaoThanhCong`.
- Review gan voi tung san pham trong tung don hang, khong phai review chung cho ca don.
- Moi `san pham trong 1 don` chi duoc danh gia 1 lan.
- Moi review hop le duoc cong co dinh `+20 AvailablePoint`.
- Khong cong `MemberPoint`, de tranh farm hang thanh vien bang review.
- Co luu `PointTransaction` rieng cho thuong review.

**Pham vi patch**

- Backend:
  - Them bang review san pham.
  - Them API tao review va xem review theo san pham.
  - Cong `AvailablePoint` khi tao review hop le.
- Frontend:
  - Them nut `Danh gia` trong chi tiet don hang customer.
  - Hien thi danh sach review o trang chi tiet san pham.
- Khong lam:
  - Upload anh review.
  - Admin moderation phuc tap.
  - Like/dislike review.

**Thiet ke du lieu**

- `ProductReview`
  - `ProductReviewId`
  - `OrderId`
  - `ProductId`
  - `ProductVariantId`
  - `CustomerId`
  - `Rating`
  - `Comment`
  - `RewardPoint`
  - `CreatedAtUtc`
- Rang buoc unique:
  - `OrderId + ProductVariantId + CustomerId`

**Luong nghiep vu**

1. Customer vao `Don hang cua toi`.
2. Mo chi tiet don `DaGiaoThanhCong`.
3. O moi san pham chua review, bam `Danh gia`.
4. Nhap so sao va noi dung.
5. Backend validate:
   - dung customer so huu don
   - don da giao thanh cong
   - san pham co trong don
   - chua review truoc do
6. Luu review.
7. Cong `+20 AvailablePoint`.
8. Tao `PointTransaction` note `Reward from product review`.
9. Frontend hien `Da danh gia`.

**Frontend**

- `MyOrders`:
  - trong modal chi tiet don, moi item du dieu kien co nut `Danh gia`.
  - modal nho de nhap sao + comment.
- `ProductDetail`:
  - them section review ben duoi thong tin san pham.

**Kiem thu**

- Don chua giao thanh cong khong duoc review.
- Review hop le cong 20 `AvailablePoint`.
- Review trung san pham trong cung don bi chan.
- Product detail hien review da luu.
