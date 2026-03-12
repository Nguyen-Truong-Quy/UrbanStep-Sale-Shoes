# Order Command Pattern - Technical Change Log

## 1) Muc tieu thay doi
Tai lieu nay mo ta cac thay doi backend de chuyen mau Java Command Pattern sang C# theo Clean Architecture cho nghiep vu Order item-level.
Pham vi v1:
- Add item vao order bang command.
- Undo command theo co che LIFO.
- Khong mo rong sang frontend.

## 2) Mapping Java -> C#
- `Command.java` -> `IOrderCommand`
- `AddToCartCommand.java` -> `AddOrderItemCommand`
- `CommandManager.java` -> `OrderCommandInvoker`

## 3) Thay doi theo layer
### 3.1 Domain
- Chuan hoa rule nghiep vu tren `Order`:
  - `AddItem(OrderDetail item)`
  - `RemoveItem(int productVariantId)`
  - `RecalculateTotalsFromDetails()`
- Bo sung validate cho `OrderDetail`:
  - quantity > 0
  - unitPrice >= 0
  - discount >= 0
- Bo sung helper thay doi so luong:
  - `IncreaseQuantity(int quantity)`
  - `SetQuantity(int quantity)`

### 3.2 Application
- Them module `Usecase/Order_UC/CommandPattern`:
  - `IOrderCommand`
  - `IOrderCommandContext`
  - `OrderCommandContext`
  - `ICommandHistory`
  - `AddOrderItemCommand`
  - `OrderCommandInvoker`
- Them DTO API:
  - `UseCaseDTO/OrderDTO/Commands/AddOrderItemCommandBody.cs`

### 3.3 Infrastructure
- Them `InMemoryCommandHistory` (thread-safe) de luu lich su command trong RAM.
- Dang ky DI:
  - `ICommandHistory` -> `InMemoryCommandHistory` (Singleton)
  - `IOrderCommandContext` -> `OrderCommandContext` (Scoped)
  - `OrderCommandInvoker` (Scoped)

### 3.4 API
- Cap nhat `OrdersController`:
  - `POST /api/orders/{id}/commands/add-item`
  - `POST /api/orders/{id}/commands/undo`
- Ca 2 endpoint command deu co `[Authorize]`.
- Undo khi khong co lich su tra ve `400 BadRequest` voi message ro rang.

## 4) Public API moi
- `POST /api/orders/{id}/commands/add-item`
  - Body: `AddOrderItemCommandBody`
- `POST /api/orders/{id}/commands/undo`
  - Khong can body

## 5) Co che history va undo
- Key history: `user:{userId}:order:{orderId}`
- Scope history:
  - Theo user + theo order
  - LIFO (command moi nhat undo truoc)
- Luu y: history in-memory nen khong ton tai qua restart app.

## 6) Test coverage va ket qua
Da them test project `UrbanStep.Application.Tests` va 5 test case:
1. Execute add item thanh cong.
2. Undo sau add rollback dung.
3. Undo khi history rong nem `InvalidOperationException`.
4. Undo nhieu command theo thu tu LIFO.
5. Chan quantity <= 0.

Ket qua:
- `dotnet test e:\UrbanStep\UrbanStep.sln --no-restore`
- Passed: 5, Failed: 0.

## 7) Gioi han hien tai (v1)
- Chi xu ly command item-level cho Order (add/undo).
- Undo hien tai khong persist DB, chi in-memory.
- Chua mo rong cho command status-level (confirm/cancel/deliver).

## 8) How to verify
- Build/Test:
  - `dotnet build e:\UrbanStep\UrbanStep.sln`
  - `dotnet test e:\UrbanStep\UrbanStep.sln`
- API check:
  - Goi `POST /api/orders/{id}/commands/add-item` voi JWT hop le.
  - Goi `POST /api/orders/{id}/commands/undo` de rollback item vua add.
- Kiem tra docs scope:
  - Tai lieu nay chi mo ta backend Order Command, khong bao gom frontend checkout pages.

## 9) Luong Command hien tai
### 9.1 Luong `POST /api/orders/{id}/commands/add-item`
1. Request vao `OrdersController.AddItemCommand(...)`.
2. Controller map body thanh `AddOrderItemCommand`.
3. Controller goi `_commandInvoker.ExecuteAsync(orderId, command)`.
4. `OrderCommandInvoker` goi `command.ExecuteAsync(context)`.
5. `AddOrderItemCommand` load `Order` + `Details` tu DB:
   - Neu order khong ton tai -> `KeyNotFoundException`.
   - Neu order inactive -> `InvalidOperationException`.
6. Xu ly domain:
   - Chua co item cung `ProductVariantId` -> tao `OrderDetail` + `Order.AddItem(...)`.
   - Da co item -> tang quantity (`IncreaseQuantity`) + `RecalculateTotalsFromDetails()`.
7. Luu DB bang `SaveChangesAsync`.
8. Invoker push command vao `InMemoryCommandHistory` theo key:
   - `user:{userId}:order:{orderId}`.

### 9.2 Luong `POST /api/orders/{id}/commands/undo`
1. Request vao `OrdersController.UndoCommand(...)`.
2. Controller goi `_commandInvoker.UndoAsync(orderId)`.
3. `OrderCommandInvoker` pop command moi nhat tu history theo key:
   - `user:{userId}:order:{orderId}`.
4. Neu khong co command de undo -> throw `InvalidOperationException` voi message:
   - `No command to undo for this order.`
5. Invoker goi `command.UndoAsync(context)`.
6. `AddOrderItemCommand.UndoAsync(...)`:
   - Neu execute truoc do tao item moi -> `Order.RemoveItem(productVariantId)`.
   - Neu execute truoc do tang quantity -> restore lai quantity cu + recalculate totals.
7. Luu DB bang `SaveChangesAsync`.

### 9.3 Error behavior
- `No command to undo for this order.` duoc `OrdersController` map thanh `400 BadRequest`.
- `Order not found` hoac `Order inactive` se di theo exception flow hien tai (global exception handler cua API).
