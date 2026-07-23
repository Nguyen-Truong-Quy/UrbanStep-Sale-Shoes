# Q&A Chat And Date Filter Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Convert product Q&A into a real threaded customer/admin chat and fix inclusive date filtering in dashboard order/statistics flows.

**Architecture:** Replace the old single-row question/answer model with thread/message tables and expose append/list APIs around one thread per customer/product. Normalize `From`/`To` filtering on the backend using inclusive lower bound and exclusive next-day upper bound.

**Tech Stack:** ASP.NET Core, EF Core migrations, React, Vite, existing repository/use-case architecture.

---

### Task 1: Document And Scope Control

**Files:**
- Create: `docs/plans/2026-07-22-qa-chat-and-date-filter-design.md`
- Create: `docs/plans/2026-07-22-qa-chat-and-date-filter.md`

**Step 1: Save the approved design**

Write the design decisions, constraints, and verification scope into the design doc.

**Step 2: Save the implementation plan**

Write this task list so the work stays bounded to chat + date filtering.

**Step 3: Verify docs exist**

Run: `Get-ChildItem docs/plans | Select-String "qa-chat-and-date-filter"`
Expected: both new plan files are listed

### Task 2: Add Failing Backend Tests For Chat

**Files:**
- Create: `UrbanStep.Application.Tests/ProductQuestionChatTests.cs`

**Step 1: Write failing tests**

Cover:
- creating first customer message creates a thread
- second customer message for same product/customer reuses the thread
- admin reply appends a second sender type message
- messages are returned in created-time order

**Step 2: Run tests to verify failure**

Run: `dotnet test UrbanStep.Application.Tests/UrbanStep.Application.Tests.csproj --filter ProductQuestionChatTests`
Expected: FAIL because new entities/use cases do not exist yet

### Task 3: Implement Backend Chat Model

**Files:**
- Delete/replace usage of: `UrbanStep.Domain/Entity/EQuestion/ProductQuestion.cs`
- Create: `UrbanStep.Domain/Entity/EQuestion/ProductQuestionThread.cs`
- Create: `UrbanStep.Domain/Entity/EQuestion/ProductQuestionMessage.cs`
- Modify: `UrbanStep.Infrastructure/Persistence/AppDbContext.cs`
- Modify: `UrbanStep.Infrastructure/DependencyInjection.cs`
- Modify: `UrbanStep.Application/UseCaseDTO/Question_DTO/ProductQuestionDtos.cs`
- Create: `UrbanStep.Application/Usecase/Question_UC/GetOrCreateProductQuestionThread_UC.cs`
- Create: `UrbanStep.Application/Usecase/Question_UC/AppendCustomerProductQuestionMessage_UC.cs`
- Create: `UrbanStep.Application/Usecase/Question_UC/AppendAdminProductQuestionMessage_UC.cs`
- Create: `UrbanStep.Application/Usecase/Question_UC/GetProductQuestionThreadByProduct_UC.cs`
- Create: `UrbanStep.Application/Usecase/Question_UC/GetAdminProductQuestionThreads_UC.cs`
- Modify: `UrbanStep/Controllers/ProductQuestionsController.cs`

**Step 1: Implement minimal entities and DTOs**

Add thread/message entities and response DTO shape:
- thread summary
- message item
- thread detail

**Step 2: Implement use cases**

Keep one thread per `ProductId + CustomerId`, append messages, and return ordered conversation data.

**Step 3: Update controller**

Expose:
- customer list/detail by product
- customer append message
- admin thread list
- admin append reply

**Step 4: Run tests**

Run: `dotnet test UrbanStep.Application.Tests/UrbanStep.Application.Tests.csproj --filter ProductQuestionChatTests`
Expected: PASS

### Task 4: Add Migration For Chat Tables

**Files:**
- Create: `UrbanStep.Infrastructure/Persistence/Migrations/<timestamp>_RefactorProductQuestionToChat.cs`
- Modify: `UrbanStep.Infrastructure/Persistence/Migrations/AppDbContextModelSnapshot.cs`

**Step 1: Generate migration**

Run: `dotnet ef migrations add RefactorProductQuestionToChat -p UrbanStep.Infrastructure -s UrbanStep -o Persistence/Migrations`
Expected: new migration files created

**Step 2: Inspect migration**

Confirm it creates thread/message tables and removes the old single-row table.

### Task 5: Add Failing Backend Tests For Inclusive Date Filter

**Files:**
- Create: `UrbanStep.Application.Tests/OrderDateFilterTests.cs`
- Modify: `UrbanStep.Application.Tests/RevenueStatisticsTests.cs` if reuse is simpler

**Step 1: Write failing tests**

Cover records on the `To` date at non-midnight times:
- order list should include orders on `To` date at 15:00
- revenue stats should include delivered orders on `To` date at 18:00

**Step 2: Run tests**

Run: `dotnet test UrbanStep.Application.Tests/UrbanStep.Application.Tests.csproj --filter "OrderDateFilterTests|RevenueStatisticsTests"`
Expected: FAIL for the inclusive-end-date case before implementation

### Task 6: Implement Inclusive Date Filter Fix

**Files:**
- Modify: `UrbanStep.Application/Usecase/Order_UC/Querry/GetOrdersUc.cs`
- Modify: `UrbanStep.Application/Usecase/Statistics_UC/Queries/GetRevenueStatisticsUc.cs`

**Step 1: Normalize query bounds**

Use:
- `fromDate = query.From?.Date`
- `toDateExclusive = query.To?.Date.AddDays(1)`
- `OrderTime >= fromDate`
- `OrderTime < toDateExclusive`

**Step 2: Run tests**

Run: `dotnet test UrbanStep.Application.Tests/UrbanStep.Application.Tests.csproj --filter "OrderDateFilterTests|RevenueStatisticsTests"`
Expected: PASS

### Task 7: Update Customer Chat UI

**Files:**
- Modify: `UrbanStep-Client/src/api/Product/productQuestions.js`
- Modify: `UrbanStep-Client/src/pages/Customer/Product/ProductDetail.jsx`

**Step 1: Update API client**

Match the new thread/message endpoints.

**Step 2: Replace card-style Q&A with message timeline**

Render bubbles by sender and append new customer messages via the send box.

**Step 3: Verify frontend build**

Run: `npx.cmd vite build --minify esbuild`
Expected: PASS

### Task 8: Update Admin Chat UI

**Files:**
- Modify: `UrbanStep-Client/src/pages/Admin/Question/ProductQuestionsPage.jsx`
- Modify if needed: `UrbanStep-Client/src/pages/Admin/Dashbroad/AdminDashboard.jsx`

**Step 1: Build thread list + active conversation layout**

Left side shows threads, right side shows messages and reply box.

**Step 2: Hide invalid empty states cleanly**

Show placeholders when no thread is selected or no data exists.

**Step 3: Verify frontend build**

Run: `npx.cmd vite build --minify esbuild`
Expected: PASS

### Task 9: Run End-To-End Verification

**Files:**
- No code changes unless bug fixes are found

**Step 1: Backend build**

Run: `dotnet build UrbanStep/UrbanStep.csproj`
Expected: PASS

**Step 2: Apply migration**

Run: `dotnet ef database update -p UrbanStep.Infrastructure -s UrbanStep`
Expected: PASS

**Step 3: Manual checks**

Verify:
- customer sends message 1
- admin replies
- customer sends message 2 in same thread
- admin sees one thread with full history
- statistics/order filters include records on the selected `To` date

