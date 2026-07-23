# Statistics Single Flow Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Simplify the admin statistics screen to one day-selection flow and add direct order-detail access.

**Architecture:** Keep the existing revenue statistics API and use the day rows inside `Revenue By Day` as the sole date selector. Remove the duplicate day summary table and wire the selected day's orders to the existing admin order detail flow.

**Tech Stack:** React, Vite, existing admin hooks/APIs, .NET backend revenue statistics API

---

### Task 1: Verify revenue data assumptions

**Files:**
- Inspect: `UrbanStep.Application/Usecase/Statistics_UC/Queries/GetRevenueStatisticsUc.cs`
- Inspect: `UrbanStep-Client/src/hooks/useRevenueStatistics.helpers.js`

**Step 1: Confirm the backend includes only delivered orders**

Run an inspection and confirm the query uses `OrderStatus.DaGiaoThanhCong`.

**Step 2: Preserve current business rule unless a bug is found**

Do not broaden revenue counting to other statuses during this patch.

### Task 2: Simplify the statistics page

**Files:**
- Modify: `UrbanStep-Client/src/pages/Admin/Statistics/RevenueStatisticsPage.jsx`
- Modify: `UrbanStep-Client/src/hooks/useRevenueStatistics.helpers.js`

**Step 1: Keep one day selector**

Use `Revenue By Day` as the only date-selection UI after filtering.

**Step 2: Remove duplicate day summary table**

Delete the middle `DATE / REVENUE / ORDERS` table.

**Step 3: Keep automatic meaningful selection**

After filter apply, auto-select the first day with delivered orders, else fall back to range start.

**Step 4: Add order detail action**

For each order row in the selected-day order list, add a `Xem chi tiết` action tied to the existing admin order detail flow.

### Task 3: Verify behavior

**Files:**
- Test: `UrbanStep-Client/src/hooks/useRevenueStatistics.helpers.test.js`

**Step 1: Run the helper tests**

Run: `node --test src/hooks/useRevenueStatistics.helpers.test.js`

**Step 2: Run a production frontend build**

Run: `npx vite build --minify esbuild`

**Step 3: Report the likely reason for lower order counts**

Explain whether the current range appears to contain only one delivered order under the existing revenue rule.
