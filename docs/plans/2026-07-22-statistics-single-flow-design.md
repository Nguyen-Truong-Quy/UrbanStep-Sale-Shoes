# Statistics Single Flow Design

**Date:** 2026-07-22

## Goal

Simplify the admin revenue statistics screen so it has one clear interaction flow:
- filter by date range
- view revenue by day
- automatically select a meaningful day
- inspect the orders for that selected day
- jump to order details when needed

## Approved Direction

Use a single `Revenue By Day` block as the primary selector.

- Keep the top summary cards.
- Keep one `Revenue By Day` section only.
- Remove the duplicate day summary table below it.
- After `Apply Filter`, auto-select the first day in range that has at least one delivered order.
- Clicking a day row updates the order list below.
- The lower table becomes `Đơn hàng trong ngày` and shows the orders for the selected day.
- Each order row gets a `Xem chi tiết` action that opens the existing order detail flow in admin.

## Data Rule To Verify

The backend revenue statistics currently count only orders with `OrderStatus = DaGiaoThanhCong`.

Before changing UI behavior, verify whether the user's "3 orders" expectation is caused by:
- orders not yet delivered successfully
- orders outside the selected date range
- orders not grouped into the same day

The patch should not change revenue business logic unless the investigation proves the current query is wrong.

## Success Criteria

- The screen no longer shows duplicated day-level information.
- Applying a filter immediately shows the most relevant day's order list without requiring an extra click.
- Admin can inspect the orders for the selected day and open order details directly.
- If only one delivered order exists in the selected range, the UI clearly reflects that rather than looking broken.
