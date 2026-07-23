# Public Order List By Phone Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Cho phép khách vãng lai nhập số điện thoại để xem danh sách các đơn hàng tương ứng và chọn từng đơn để xem chi tiết.

**Architecture:** Giữ endpoint `/api/orders/track` hiện tại cho tra cứu 1 đơn. Thêm endpoint public mới `/api/orders/track/list` trả danh sách đơn theo số điện thoại, gồm cả chi tiết sản phẩm để FE có thể chọn xem ngay.

**Tech Stack:** ASP.NET Core, EF Core, React, Vite, Axios.

---

### Task 1: Backend Public List Query

**Files:**
- Modify: `UrbanStep.Application/Usecase/Order_UC/Querry/TrackPublicOrderUc.cs`
- Modify: `UrbanStep/Controllers/OrdersController.cs`

**Steps:**
1. Add `ExecuteListAsync(phone)` in `TrackPublicOrderUc`.
2. Normalize phone exactly like existing lookup.
3. Query orders where customer phone matches, include `Customer` and `Details`.
4. Order by active delivery states first, then newest order time.
5. Add controller action `GET /api/orders/track/list?phone=...`.

### Task 2: Frontend Track Order List

**Files:**
- Modify: `UrbanStep-Client/src/api/Auth/orders.js`
- Modify: `UrbanStep-Client/src/pages/Customer/Order/TrackOrder.jsx`

**Steps:**
1. Add API function for `/orders/track/list`.
2. If form has phone but no order ID, call list endpoint.
3. Render list cards/table with order ID, time, total, status, payment, and `Xem chi tiết`.
4. If form has order ID, keep current single detail behavior.
5. Preserve existing layout and item detail component.

### Task 3: Verification

**Steps:**
1. Run `npm.cmd run build` in `UrbanStep-Client`.
2. Run `dotnet build UrbanStep/UrbanStep.csproj -o .verify-build/public-order-list`.
3. Manual test: `/track-order?phone=<phone>` should show list; clicking a row shows details.
