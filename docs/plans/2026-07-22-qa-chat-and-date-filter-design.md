# Q&A Chat And Date Filter Design

**Scope**
- Convert product Q&A from `1 question + 1 answer` into a real threaded chat.
- Keep one thread per `customer + product`.
- Fix dashboard date filtering so `From` and `To` behave inclusively across the full day.

**Current State**
- Product Q&A currently stores `Question` and `Answer` on a single `ProductQuestion` row.
- This prevents multiple back-and-forth messages.
- Admin/customer UIs render card-based Q&A, not a conversation.
- Order/statistics date filtering is likely comparing against raw `DateTime` values and dropping records on the `To` date after `00:00:00`.

**Chosen Approach**
- Replace the old question/answer model with:
  - `ProductQuestionThread`
  - `ProductQuestionMessage`
- Enforce exactly one active thread per `ProductId + CustomerId`.
- Customer and admin both append messages to the same thread.
- Keep HTTP polling/refetch only. No websocket/signalr work in this patch.
- Normalize date filter ranges on the backend to:
  - `fromDate = From.Date`
  - `toDateExclusive = To.Date.AddDays(1)`
  - query by `>= fromDate` and `< toDateExclusive`

**Why This Approach**
- It solves the real business gap instead of only reskinning the UI.
- It keeps the patch moderate: no live chat infra, only data model + API + UI rendering changes.
- The date fix is low risk and reusable across order/statistics filtering.

**Backend Design**
- New entities:
  - `ProductQuestionThread`
    - `ProductQuestionThreadId`
    - `ProductId`
    - `CustomerId`
    - `CreatedAtUtc`
    - `LastMessageAtUtc`
    - `Status`
  - `ProductQuestionMessage`
    - `ProductQuestionMessageId`
    - `ProductQuestionThreadId`
    - `SenderType` (`Customer`, `Admin`)
    - `Content`
    - `CreatedAtUtc`
    - `Status`
- Migration:
  - Add new tables.
  - Drop old `ProductQuestion` table.
  - Update snapshot.
- Use cases:
  - get/create thread by `productId + current customer`
  - append customer message
  - list product threads/messages for customer product detail
  - list admin threads
  - append admin reply

**Frontend Design**
- Customer product detail:
  - replace current Q&A cards with a vertical message timeline
  - show sender labels/styles for customer vs shop
  - send box appends a new customer message into the existing thread
- Admin dashboard `questions` tab:
  - left column: thread list
  - right column: active conversation
  - reply box appends admin message
- No major layout rewrite outside the Q&A screen areas.

**Date Filter Fix**
- Apply the same full-day inclusive rule to:
  - admin order list query
  - revenue statistics query
- Avoid depending on local `23:59:59.999` literals; use exclusive upper bound.

**Verification**
- Backend:
  - tests for one-thread-per-customer-product behavior
  - tests for message append and retrieval order
  - tests for inclusive date filtering
- Frontend:
  - build verification
  - manual test:
    - customer sends multiple messages
    - admin replies multiple times
    - customer sees full conversation
    - dashboard filters include records on the `To` date

