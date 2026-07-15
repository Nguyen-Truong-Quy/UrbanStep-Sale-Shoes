# Product Review Reward Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Add customer product reviews for delivered orders and reward a fixed 20 available points for each valid first review.

**Architecture:** Reuse the existing order ownership and loyalty plumbing instead of creating a new review subsystem. Store reviews in EF Core, validate against delivered order items, and append point rewards through the same `AvailablePoint` and `PointTransaction` mechanisms already used by vouchers.

**Tech Stack:** ASP.NET Core, EF Core, React, Vite, current order/customer pages

---

### Task 1: Add review persistence model

**Files:**
- Create: `UrbanStep.Domain/Entity/EReview/ProductReview.cs`
- Modify: `UrbanStep.Infrastructure/Persistence/AppDbContext.cs`
- Create: `UrbanStep.Infrastructure/Persistence/Configuration/ProductReviewConfiguration.cs`
- Modify: `UrbanStep.Infrastructure/Persistence/Migrations/*`

**Step 1:** Add `ProductReview` entity with order, product, variant, customer, rating, comment, reward point, and created time.

**Step 2:** Add EF configuration with unique index on `OrderId + ProductVariantId + CustomerId`.

**Step 3:** Generate migration for the new review table.

### Task 2: Add review APIs and reward logic

**Files:**
- Create: `UrbanStep.Application/UseCaseDTO/Review_DTO/*.cs`
- Create: `UrbanStep.Application/Usecase/Review_UC/*.cs`
- Modify: `UrbanStep.Infrastructure/DependencyInjection.cs`
- Create: `UrbanStep/Controllers/ProductReviewsController.cs`

**Step 1:** Add DTOs for create review and list product reviews.

**Step 2:** Implement create-review use case with validation:
- customer owns the order
- order is `DaGiaoThanhCong`
- product item exists in order
- review does not already exist

**Step 3:** Reward exactly `20 AvailablePoint` and write a `PointTransaction`.

**Step 4:** Implement query by product for product detail display.

### Task 3: Add customer review entry in order detail

**Files:**
- Modify: `UrbanStep-Client/src/pages/Customer/Order/MyOrders.jsx`
- Create or modify: `UrbanStep-Client/src/api/Review/reviews.js`

**Step 1:** Add review button only for delivered order items not yet reviewed.

**Step 2:** Add lightweight modal/form for star rating and comment.

**Step 3:** Refresh loyalty summary and order detail after successful review.

### Task 4: Show reviews on product detail

**Files:**
- Modify: `UrbanStep-Client/src/pages/Customer/Product/ProductDetail.jsx`
- Modify or create: `UrbanStep-Client/src/hooks/useProductDetail.js`
- Create or modify: `UrbanStep-Client/src/api/Review/reviews.js`

**Step 1:** Fetch reviews by product id.

**Step 2:** Render compact review section under product information.

### Task 5: Verify

**Files:**
- Verify only

**Step 1:** Add or update tests for reward and duplicate-review prevention.

**Step 2:** Run `dotnet test UrbanStep.Application.Tests/UrbanStep.Application.Tests.csproj`.

**Step 3:** Run `dotnet build UrbanStep/UrbanStep.csproj`.

**Step 4:** Run `npx.cmd vite build --minify esbuild` in `UrbanStep-Client`.
