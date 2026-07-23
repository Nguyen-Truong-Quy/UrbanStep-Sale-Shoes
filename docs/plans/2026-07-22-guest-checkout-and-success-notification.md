# Guest Checkout And Success Notification Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Allow guest COD checkout with minimal backend reuse and improve the success notification after order creation.

**Architecture:** Extend the existing checkout request body with guest shipping fields, remove mandatory auth from checkout, and let the backend resolve or create an internal customer for anonymous orders before reusing the current order creation flow. Update checkout UI so logged-in and guest users share one screen with conditional behavior.

**Tech Stack:** ASP.NET Core, Entity Framework Core, React, existing cart/checkout hooks and success page

---

### Task 1: Extend checkout request for guest shipping data

**Files:**
- Modify: `UrbanStep.Application/UseCaseDTO/OrderDTO/CheckoutCod/CheckoutCodBodyDTO.cs`
- Modify: `UrbanStep-Client/src/api/Order/customerCheckout.js`
- Modify: `UrbanStep-Client/src/hooks/useCart.js`

**Step 1: Add guest fields to checkout DTO**

Include:
- `GuestName`
- `GuestPhone`
- `GuestEmail`
- `GuestAddress`
- `GuestAddressLine2`

**Step 2: Pass the extended body from frontend checkout**

Make the checkout API accept the guest fields without breaking the current logged-in flow.

### Task 2: Allow anonymous checkout on the API

**Files:**
- Modify: `UrbanStep/Controllers/OrdersController.cs`

**Step 1: Remove mandatory authorization from checkout endpoint**

Allow `POST /api/orders/checkout` to be called by guests while keeping other order endpoints unchanged.

### Task 3: Resolve or create customer for guest checkout

**Files:**
- Modify: `UrbanStep.Application/Usecase/Order_UC/CheckoutCodUc.cs`
- Inspect/Modify if needed: account/customer creation helpers already used in auth/account flows

**Step 1: Split authenticated vs guest checkout path**

If `_currentUser.UserId` is available, keep current logic.

**Step 2: Validate guest shipping info**

Require at minimum:
- name
- phone
- address

**Step 3: Find an existing customer**

Look up by phone and optionally by email.

**Step 4: Create minimal internal records when not found**

Create the smallest safe internal account/customer record needed for the current order model.

**Step 5: Reuse order creation logic**

Continue creating order details, reducing stock, and handling voucher/payment rules as today.

### Task 4: Update checkout UI for guest users

**Files:**
- Modify: `UrbanStep-Client/src/pages/Customer/Order/CheckoutConfirm.jsx`
- Modify if needed: `UrbanStep-Client/src/pages/Customer/Cart/Cart.jsx`

**Step 1: Stop forcing logged-out users back into customer-only assumptions**

Let the form work even when no access token exists.

**Step 2: Keep authenticated prefill**

If logged in, continue preloading customer info as before.

**Step 3: Allow guest manual entry**

Show and validate guest fields directly in checkout.

**Step 4: Hide or degrade voucher/customer-only features cleanly for guests**

Do not let missing auth break the screen.

### Task 5: Improve success notification

**Files:**
- Modify: `UrbanStep-Client/src/pages/Customer/Order/CheckoutSuccess.jsx`
- Modify if needed: shared notification components already used in customer pages

**Step 1: Show clear success confirmation**

Display:
- success title
- order id
- short follow-up message

**Step 2: Keep the page useful for both guest and logged-in users**

Do not require account-specific APIs just to see success state.

### Task 6: Verify the patch

**Files:**
- Test manually in checkout and success flow

**Step 1: Build backend**

Run: `dotnet build UrbanStep/UrbanStep.csproj`

**Step 2: Build frontend**

Run: `npx vite build --minify esbuild`

**Step 3: Manual flow checks**

Verify:
- logged-in COD checkout still works
- guest COD checkout works
- success page shows order confirmation
- admin can still see/manage the resulting order
