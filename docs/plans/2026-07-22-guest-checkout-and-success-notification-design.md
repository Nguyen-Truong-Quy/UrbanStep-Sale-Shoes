# Guest Checkout And Success Notification Design

**Date:** July 22, 2026

## Goal

Enable `khách vãng lai` to place a COD order without logging in, while keeping the current order architecture mostly intact. Also improve the post-checkout success notification so the result is obvious in demos and grading.

## Approved Direction

Use a minimal patch that reuses the existing customer/order model instead of introducing a fully anonymous order model.

- Guest users can open checkout and submit COD orders without an account.
- The backend accepts guest shipping info from checkout.
- If the guest is not authenticated, the backend looks up an internal customer by phone or email.
- If no matching customer exists, the backend creates a minimal internal account/customer record and then creates the order using the existing flow.
- Logged-in customers continue using the current checkout path.
- VNPAY is out of scope for this patch.

## Guest Checkout Behavior

### Frontend

- `/checkout/confirm` must be usable without login.
- The checkout form must support guest input directly.
- Required fields:
  - full name
  - phone
  - shipping address line 1
- Optional fields:
  - email
  - address line 2
  - order note
- Voucher loading remains authenticated-only. If the user is not logged in, voucher UI can be hidden or disabled cleanly.

### Backend

- `POST /api/orders/checkout` must allow anonymous access.
- If the request is authenticated:
  - keep the existing customer lookup flow
- If the request is anonymous:
  - validate guest shipping fields
  - try to find a customer by phone first, then email if provided
  - if not found, create a minimal internal account/customer
  - continue using the existing cart/order creation flow

## Internal Data Strategy

This is intentionally not a “pure anonymous order” design.

The project already expects an internal `Customer` and `Order.IDCustomer` relationship. Creating a lightweight internal customer for a guest order is the lowest-risk patch because it:

- avoids rewriting order relationships
- keeps order management, statistics, and tracking compatible
- still satisfies the business requirement that a guest can place an order

This means “guest” is a user experience concept, while internally the system still persists a customer row.

## Cart Constraint

Because the current cart flow is user-bound, this patch should stay minimal:

- if the current client cart flow truly requires authentication end-to-end, the frontend should allow guest checkout only once the selected items can be submitted through the existing checkout request
- do not build a second guest cart architecture in this patch

The implementation should prefer reusing current selected cart items and checkout request shape with the smallest necessary extension.

## Success Notification

Improve the checkout success experience so the result is clear even for guest orders.

- `checkout/success` should display:
  - success state
  - order id
  - short confirmation text
  - next-step guidance such as waiting for store confirmation
- A clear success banner/message is enough for `B12`.
- Email sending is optional in this patch and should only be reused if the current infrastructure already supports it cleanly.

## Success Criteria

- Guest users can place a COD order without login.
- The backend stores the order successfully using existing order management structures.
- Logged-in checkout behavior does not regress.
- Success page clearly confirms order creation.
- The patch stays minimal and does not attempt to complete VNPAY or redesign cart architecture.
