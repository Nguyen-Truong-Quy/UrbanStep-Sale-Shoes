# Observer Notification - Technical Change Log

## 1) Muc tieu thay doi
Tai lieu nay mo ta cac thay doi cho Observer-like Notification trong UrbanStep theo huong Clean Architecture.
Muc tieu:
- Theo doi duoc thay doi trang thai don hang va restock san pham.
- Tao notification in-app cho dung nguoi dung.
- Co API de subscribe/unsubscribe va doc notification.
- Tai lieu hoa de nguoi moi co the doc nhanh va tiep quan de dang.

## 2) Kien truc tong quan
Mo hinh duoc ap dung:
- Domain: `Notification`, `ProductSubscription`.
- Application Event Contracts: `IAppEvent`, `IAppEventHandler<TEvent>`, `IAppEventDispatcher`.
- Events:
  - `OrderStatusChangedEvent`
  - `ProductRestockedEvent`
- Handlers:
  - `OrderStatusChangedNotificationHandler`
  - `ProductRestockedNotificationHandler`
- Infrastructure:
  - `AppEventDispatcher` (in-process)
  - EF configurations + migration
- API layer:
  - `ProductSubscriptionsController`
  - `NotificationsController`

## 3) Luong xu ly chinh
### 3.1 Order status change
1. `UpdateOrderStatusUc`/`CancelOrderUC` cap nhat trang thai don.
2. Neu status thay doi thuc su -> publish `OrderStatusChangedEvent`.
3. `OrderStatusChangedNotificationHandler` map `Customer -> Account`.
4. Tao 1 `Notification` cho account lien quan.
5. SaveChanges commit cung transaction use case.

### 3.2 Product restock
1. `UpdateProductVariant_UC` cap nhat quantity variant.
2. Neu `newQty > oldQty` -> publish `ProductRestockedEvent`.
3. `ProductRestockedNotificationHandler` lay danh sach account da subscribe theo `ProductId`.
4. Tao notification cho tung account subscribe.
5. SaveChanges commit.

## 4) API moi
- `POST /api/product-subscriptions`
- `GET /api/product-subscriptions`
- `DELETE /api/product-subscriptions/{productId}`
- `GET /api/notifications`
- `PUT /api/notifications/{id}/read`

## 5) Danh sach thay doi theo tang
### 5.1 Domain
- `UrbanStep.Domain/Entity/ENotification/Notification.cs`
- `UrbanStep.Domain/Entity/ENotification/ProductSubscription.cs`

### 5.2 Application
- Contracts:
  - `UrbanStep.Application/Abstractions/Events/IAppEvent.cs`
  - `UrbanStep.Application/Abstractions/Events/IAppEventHandler.cs`
  - `UrbanStep.Application/Abstractions/Events/IAppEventDispatcher.cs`
- Events:
  - `UrbanStep.Application/Events/OrderStatusChangedEvent.cs`
  - `UrbanStep.Application/Events/ProductRestockedEvent.cs`
- Handlers:
  - `UrbanStep.Application/Usecase/Notification_UC/EventHandlers/OrderStatusChangedNotificationHandler.cs`
  - `UrbanStep.Application/Usecase/Notification_UC/EventHandlers/ProductRestockedNotificationHandler.cs`
- Use cases Notification:
  - `CreateProductSubscription_UC.cs`
  - `GetMyProductSubscriptions_UC.cs`
  - `UnsubscribeProduct_UC.cs`
  - `GetMyNotifications_UC.cs`
  - `MarkNotificationAsRead_UC.cs`
- Use cases duoc hook event:
  - `UrbanStep.Application/Usecase/Order_UC/UpdateOrderStatusUc.cs`
  - `UrbanStep.Application/Usecase/Order_UC/CancelOrderUC.cs`
  - `UrbanStep.Application/Usecase/Variant_UC/UpdateProductVariant_UC.cs`
- DTOs:
  - `UrbanStep.Application/UseCaseDTO/NotificationDTO/CreateProductSubscriptionRequest.cs`
  - `UrbanStep.Application/UseCaseDTO/NotificationDTO/ProductSubscriptionItemResponse.cs`
  - `UrbanStep.Application/UseCaseDTO/NotificationDTO/GetNotificationsQuery.cs`
  - `UrbanStep.Application/UseCaseDTO/NotificationDTO/NotificationItemResponse.cs`

### 5.3 Infrastructure
- Dispatcher:
  - `UrbanStep.Infrastructure/Events/AppEventDispatcher.cs`
- EF Config:
  - `UrbanStep.Infrastructure/Persistence/Configuration/NotificationConfiguration.cs`
  - `UrbanStep.Infrastructure/Persistence/Configuration/ProductSubscriptionConfiguration.cs`
- DbContext:
  - `UrbanStep.Infrastructure/Persistence/AppDbContext.cs`
- DI:
  - `UrbanStep.Infrastructure/DependencyInjection.cs`

### 5.4 API/Web
- `UrbanStep/Controllers/ProductSubscriptionsController.cs`
- `UrbanStep/Controllers/NotificationsController.cs`

## 6) Bang if moi va y nghia nghiep vu
| File | Dieu kien `if` | Y nghia |
|---|---|---|
| `UpdateOrderStatusUc.cs` | `if (oldStatus != next)` | Chi publish event khi trang thai thay doi thuc su |
| `CancelOrderUC.cs` | `if (oldStatus != next)` | Tranh publish event trung lap |
| `UpdateProductVariant_UC.cs` | `if (entity.Quantity > oldQty)` | Chi coi la restock khi ton kho tang |
| `CreateProductSubscription_UC.cs` | `if (input.ProductId <= 0)` | Validate product id |
| `CreateProductSubscription_UC.cs` | `if (!productExists)` | Chan subscribe san pham khong ton tai |
| `CreateProductSubscription_UC.cs` | `if (alreadySubscribed)` | Chan subscribe trung |
| `UnsubscribeProduct_UC.cs` | `if (productId <= 0)` | Validate product id |
| `UnsubscribeProduct_UC.cs` | `if (entity is null)` | Khong co subscription de xoa |
| `MarkNotificationAsRead_UC.cs` | `if (notificationId <= 0)` | Validate notification id |
| `MarkNotificationAsRead_UC.cs` | `if (entity is null)` | Khong tim thay notification cua account |
| `MarkNotificationAsRead_UC.cs` | `if (!entity.IsRead)` | Chi update khi chua doc |
| `OrderStatusChangedNotificationHandler.cs` | `if (!accountId.HasValue || accountId.Value <= 0)` | Khong tao notification neu map account that bai |
| `ProductRestockedNotificationHandler.cs` | `if (accountIds.Count == 0)` | Khong tao notification neu khong ai subscribe |

## 7) Migration va DB impact
Migration:
- `UrbanStep.Infrastructure/Persistence/Migrations/20260311035957_AddNotificationAndProductSubscriptionObserver.cs`

Thay doi schema:
- Tao bang `Notification`
  - PK: `IDNotification`
  - FK: `IDAccount -> Account(IDAccount)`
  - Index: `(IDAccount, IsRead, CreatedAt)`
- Tao bang `ProductSubscription`
  - PK: `IDProductSubscription`
  - FK: `IDAccount -> Account(IDAccount)`
  - FK: `IDProduct -> Product(ProductID)`
  - Unique index: `(IDAccount, IDProduct)`

## 8) Cach verify
- Build:
  - `dotnet build UrbanStep.sln`
- Kiem tra static:
  - `IAppEvent.cs` chi con marker interface + XML comment ngan, khong con changelog bi dan nham.
- Kiem tra API:
  - Thu `POST/GET/DELETE /api/product-subscriptions`
  - Thu `GET /api/notifications`
  - Thu `PUT /api/notifications/{id}/read`

## 9) Observer scope va pham vi ngoai scope
Observer scope bao gom cac file/lop lien quan den:
- Event contracts, events, handlers
- Notification + ProductSubscription
- Use cases hook event
- APIs subscriptions/notifications
- Migration DB cho 2 bang moi

Nhung file modified khac trong working tree (auth/product/frontend...) khong duoc coi la pham vi Observer docs nay.
