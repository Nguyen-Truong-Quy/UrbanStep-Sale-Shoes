# Voucher Loyalty Design

**Context**

UrbanStep da co loyalty point de xep hang khach hang (`MemberPoint`) va social/local auth. Muc tieu patch nay la them co che doi diem lay ma khuyen mai ma khong pha vo logic xep hang hien tai, checkout, hay giao dien dang co.

**Quyet dinh nghiep vu**

- Tach 2 loai diem:
  - `MemberPoint`: diem tich luy tron doi de xep hang.
  - `AvailablePoint`: diem kha dung de doi voucher.
- Don giao thanh cong se cong ca `MemberPoint` va `AvailablePoint`.
- Doi voucher chi tru `AvailablePoint`, khong tru `MemberPoint`, nen hang thanh vien van duoc giu nguyen.
- Voucher doi tu diem la voucher cua rieng tung khach hang (`CustomerVoucher`), khong ap truc tiep bang campaign chung.
- Khi checkout, user co the chon mot voucher da doi de ap vao don.
- Neu don bi huy hoac giao that bai sau khi da ap voucher, voucher duoc tra ve trang thai `Unused` de dung lai.

**Pham vi patch**

- Backend:
  - Them bang campaign voucher, voucher cua khach hang, lich su bien dong diem.
  - Them `AvailablePoint` vao `Customer`.
  - Them flow redeem voucher, xem voucher cua toi, ap voucher khi checkout.
  - Cap nhat huy don/giao that bai de rollback voucher.
- Frontend:
  - Them tab admin quan ly voucher campaign.
  - Them trang khach hang xem diem kha dung va danh sach voucher da doi.
  - Them chon voucher trong checkout.
- Khong lam:
  - Coin/vi tien rieng.
  - Voucher stack nhieu ma.
  - Flash sale phuc tap.
  - He thong email/thong bao moi.

**Thiet ke du lieu**

- `Customer.AvailablePoint`: so diem co the tieu.
- `VoucherCampaign`:
  - thong tin campaign, loai giam gia, gia tri, diem doi, so luong, thoi gian, rank toi thieu, active.
- `CustomerVoucher`:
  - voucher da doi cua mot customer, ma voucher, trang thai, ngay het han, order da dung.
- `PointTransaction`:
  - ghi nhan cong diem tu don hang va tru diem khi doi voucher.
- `Order.CustomerVoucherId`:
  - lien ket den voucher da ap cho don de rollback an toan.

**Luong nghiep vu**

1. Admin tao campaign voucher.
2. Customer vao trang uu dai, xem `AvailablePoint` va danh sach campaign co the doi.
3. Customer redeem:
   - he thong check rank, diem kha dung, thoi gian, so luong campaign;
   - tru `AvailablePoint`;
   - tao `CustomerVoucher` ma code rieng;
   - tao `PointTransaction`.
4. Customer checkout:
   - chon 1 `CustomerVoucher` trang thai `Unused`;
   - backend validate ownership, minimum order, hieu luc;
   - tinh `DiscountTotal`;
   - danh dau voucher `Used` va gan vao order.
5. Don giao thanh cong:
   - cong `MemberPoint`;
   - cong `AvailablePoint`;
   - cap nhat rank.
6. Don huy hoac giao that bai:
   - rollback ton kho theo logic hien tai;
   - neu order dang giu voucher `Used` cua chinh no thi tra ve `Unused`.

**Rang buoc va bao ve**

- Khong cho checkout bang voucher khong thuoc user dang dang nhap.
- Khong cho dung voucher da het han / da dung / khong dat minimum order.
- Khong rollback voucher 2 lan: chi restore khi `CustomerVoucher.OrderId == order.OrderID` va `Status == Used`.
- Khong cho admin sua truc tiep voucher cua tung khach hang.

**Frontend giu toi da UI hien tai**

- Admin them 1 tab voucher campaign trong dashboard co san.
- Customer them 1 trang "Uu dai cua toi" va block chon voucher trong trang xac nhan dat hang.
- Trang loyalty hien thi them `AvailablePoint`.

**Kiem thu can co**

- Redeem voucher thanh cong / that bai do thieu diem.
- Checkout co voucher hop le / khong hop le.
- Huy don rollback kho va voucher.
- Giao that bai rollback kho va voucher.
- Giao thanh cong cong rank point va available point.
