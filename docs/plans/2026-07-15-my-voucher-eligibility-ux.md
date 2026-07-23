# My Voucher Eligibility UX Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Hiển thị campaign voucher còn hiệu lực trên trang `My Voucher` ngay cả khi khách hàng chưa đủ điểm, đồng thời khóa nút đổi và báo rõ trạng thái thiếu điểm.

**Architecture:** Giữ nguyên luồng đổi voucher hiện có. Backend chỉ nới điều kiện trả campaign ở endpoint `redeemable`; frontend dùng `availablePoint` đã có trong loyalty summary để quyết định enable/disable nút đổi và hiển thị thông báo.

**Tech Stack:** ASP.NET Core, React, Vite

---

### Task 1: Nới filter campaign ở backend

**Files:**
- Modify: `UrbanStep.Application/Usecase/Voucher_UC/GetRedeemableVoucherCampaigns_UC.cs`

**Step 1: Remove available-point filter**

Xóa điều kiện `customer.AvailablePoint >= x.PointCost`, giữ lại các điều kiện:
- `IsActive`
- trong thời gian hiệu lực
- còn số lượng
- đúng hạng thành viên nếu có

**Step 2: Keep redeem validation unchanged**

Không sửa flow `RedeemVoucher_UC`, để backend vẫn chặn đổi voucher khi thiếu điểm.

### Task 2: Cập nhật UX trang My Voucher

**Files:**
- Modify: `UrbanStep-Client/src/pages/Customer/Promotion/MyPromotions.jsx`

**Step 1: Add point-gap calculation**

Tính:
- `availablePoint`
- `isEligible = availablePoint >= campaign.pointCost`
- `missingPoint = max(campaign.pointCost - availablePoint, 0)`

**Step 2: Update campaign card UI**

Hiển thị tất cả campaign backend trả về và:
- nếu đủ điểm: nút `Đổi ngay`
- nếu thiếu điểm: nút disabled với nhãn `Thiếu X điểm`
- thêm dòng trạng thái ngắn để user hiểu vì sao chưa đổi được

### Task 3: Verify build

**Files:**
- No code changes

**Step 1: Build frontend**

Run: `npx.cmd vite build --minify esbuild`

**Step 2: Build backend**

Run: `dotnet build UrbanStep/UrbanStep.csproj`
