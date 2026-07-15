# Voucher Loyalty Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Add a minimal loyalty voucher redemption flow that keeps lifetime rank points separate from spendable points, supports admin-managed voucher campaigns, and applies customer vouchers during checkout with safe rollback on cancel or failed delivery.

**Architecture:** Extend the current customer loyalty and order flows instead of introducing a new promotion subsystem. Persist voucher campaigns, customer-owned vouchers, and point transactions in the existing EF Core model, then thread voucher selection through checkout and order status transitions. Keep frontend changes contained to the current admin dashboard, checkout screen, and customer loyalty area.

**Tech Stack:** ASP.NET Core, EF Core, React, Vite, existing use-case classes and controllers

---

### Task 1: Complete domain and persistence model

**Files:**
- Modify: `UrbanStep.Domain/Entity/ECustomer/Customer.cs`
- Modify: `UrbanStep.Domain/Entity/E_Order/Order.cs`
- Create: `UrbanStep.Domain/Entity/EVoucher/VoucherCampaign.cs`
- Modify: `UrbanStep.Infrastructure/Persistence/AppDbContext.cs`
- Create: `UrbanStep.Infrastructure/Persistence/Configuration/VoucherCampaignConfiguration.cs`
- Create: `UrbanStep.Infrastructure/Persistence/Configuration/CustomerVoucherConfiguration.cs`
- Create: `UrbanStep.Infrastructure/Persistence/Configuration/PointTransactionConfiguration.cs`
- Modify: `UrbanStep.Infrastructure/Persistence/Configuration/OrderConfiguration.cs`
- Modify: `UrbanStep.Infrastructure/Persistence/Configuration/CustomerConfiguration.cs`

**Step 1:** Add `AvailablePoint` to `Customer` and voucher entities with enums for discount type, voucher status, and point transaction type.

**Step 2:** Link `Order` to optional `CustomerVoucherId` and keep payment/order status fields intact.

**Step 3:** Register new `DbSet`s and EF Core relationships, indexes, precision, and delete behaviors.

**Step 4:** Run backend build to catch model/configuration errors early.

### Task 2: Add migration and expose loyalty balance

**Files:**
- Modify: `UrbanStep.Application/DTOs/OutputDTO/CustomerDTO/LoyaltySummaryOutputDTO.cs`
- Modify: `UrbanStep.Application/Usecase/Customer_UC/Loyalty/GetMyLoyaltySummary_UC.cs`
- Create: `UrbanStep.Infrastructure/Persistence/Migrations/*AddVoucherLoyaltyRedeem*.cs`

**Step 1:** Extend loyalty summary DTO with `AvailablePoint`.

**Step 2:** Return both lifetime and spendable point balances from the use case.

**Step 3:** Generate EF migration for `AvailablePoint`, voucher tables, and `Order.CustomerVoucherId`.

### Task 3: Add admin voucher campaign APIs

**Files:**
- Create: `UrbanStep.Application/DTOs/InputDTO/VoucherDTO/*.cs`
- Create: `UrbanStep.Application/DTOs/OutputDTO/VoucherDTO/*.cs`
- Create: `UrbanStep.Application/Usecase/Voucher_UC/Admin/*.cs`
- Create: `UrbanStep/Controllers/VoucherCampaignsController.cs`
- Modify: `UrbanStep.Infrastructure/DependencyInjection.cs`

**Step 1:** Add request/response DTOs for create, update, list, and detail.

**Step 2:** Implement use cases for listing, creating, and updating voucher campaigns with validation on dates, quantities, rank, and discount values.

**Step 3:** Expose admin-only controller endpoints and wire dependencies.

### Task 4: Add customer redeem and my-voucher APIs

**Files:**
- Create: `UrbanStep.Application/Usecase/Voucher_UC/Customer/*.cs`
- Create: `UrbanStep/Controllers/CustomerVouchersController.cs`
- Modify: `UrbanStep.Infrastructure/DependencyInjection.cs`

**Step 1:** Implement redeemable campaign query using `AvailablePoint`, rank, active flag, and stock.

**Step 2:** Implement redeem voucher flow that decrements point balance, increments redeemed quantity, creates `CustomerVoucher`, and writes `PointTransaction`.

**Step 3:** Implement my vouchers list API for current customer.

### Task 5: Thread voucher usage into checkout and order transitions

**Files:**
- Modify: `UrbanStep.Application/DTOs/InputDTO/OrderDTO/CheckoutCodBodyDTO.cs`
- Modify: `UrbanStep/Controllers/OrdersController.cs`
- Modify: `UrbanStep.Application/Usecase/Order_UC/CheckoutCodUc.cs`
- Modify: `UrbanStep.Application/Usecase/Order_UC/CancelOrderUC.cs`
- Modify: `UrbanStep.Application/Usecase/Order_UC/UpdateOrderStatus_UC.cs`
- Modify: `UrbanStep.Application/Usecase/Customer_UC/Loyalty/CustomerLoyaltyPolicy.cs` (only if helper reuse is needed)

**Step 1:** Accept optional `CustomerVoucherId` from checkout request and validate ownership, status, expiry, and minimum order.

**Step 2:** Compute order discount from the selected voucher and mark the voucher `Used` only after the order is created.

**Step 3:** On successful delivery, add earned points to both `MemberPoint` and `AvailablePoint`, then update rank.

**Step 4:** On cancel or failed delivery, restore stock per current logic and restore the voucher exactly once.

### Task 6: Add minimal admin frontend for voucher campaigns

**Files:**
- Modify: `UrbanStep-Client/src/pages/Admin/components/Sidebar.jsx`
- Modify: `UrbanStep-Client/src/pages/Admin/AdminDashboard.jsx`
- Create: `UrbanStep-Client/src/api/Promotion/vouchers.js`
- Create: `UrbanStep-Client/src/pages/Admin/Promotion/VoucherCampaignPage.jsx`

**Step 1:** Add voucher campaign tab to the existing admin dashboard switch.

**Step 2:** Add API helpers for list/create/update campaign calls.

**Step 3:** Build a minimal CRUD page matching current dashboard style.

### Task 7: Add customer voucher and checkout UI

**Files:**
- Modify: `UrbanStep-Client/src/api/Customer/customerApi.js`
- Modify: `UrbanStep-Client/src/api/Customer/useMyOrders.js`
- Modify: `UrbanStep-Client/src/hooks/useCart.js`
- Modify: `UrbanStep-Client/src/pages/Customer/MyOrders/MyOrders.jsx`
- Modify: `UrbanStep-Client/src/pages/Customer/Checkout/CheckoutConfirm.jsx`
- Modify: `UrbanStep-Client/src/App.jsx`
- Create: `UrbanStep-Client/src/pages/Customer/Promotion/MyPromotions.jsx`

**Step 1:** Show `AvailablePoint` in loyalty-related UI.

**Step 2:** Add customer API helpers for redeemable campaigns, redeem action, and my vouchers.

**Step 3:** Add a simple promotions page to redeem vouchers and review redeemed vouchers.

**Step 4:** Add voucher selector to checkout and send `customerVoucherId` in the existing checkout call.

### Task 8: Verify end-to-end

**Files:**
- Verify only

**Step 1:** Run backend build.

**Step 2:** Run frontend build.

**Step 3:** If possible, sanity-check redeem, checkout, cancel, and failed-delivery code paths by reviewing data flow and any available manual test hooks.

**Step 4:** Summarize changed files and note any remaining manual migration or seed step.
