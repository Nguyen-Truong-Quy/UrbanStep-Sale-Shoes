# FE Source Overview

## Tong quan src
- Root: `UrbanStep-Client/src`
- So luong file theo nhom:
  - `api`: 14
  - `hooks`: 17
  - `pages`: 18 (Admin: 14, Auth: 1, Customer: 3)
  - `components`: 9
  - `config`: 3
  - `Context`: 1
  - `styles`: 3
  - `assets`: 5

## Entry va routing
- Entry: `src/main.jsx` -> render `App`.
- Router: `src/App.jsx` dung `BrowserRouter`, `Routes`, `AnimatePresence`.
- Guard session: `components/PersistLogin.jsx` + `hooks/useRefreshToken.js`.
- Route chinh:
  - Public: `/`, `/login`, `/browse`, `/productdetail`
  - Protected (qua `PersistLogin`): `/home`, `/cart`, `/admin-dashboard`, cac route admin product/variant/customer.

## Cau truc chuc nang
- `pages/Admin/*`: trang quan tri account, product, order, provider-category, dashboard.
- `pages/Customer/*`: home, cart, product detail.
- `pages/Auth/*`: login.
- `hooks/*`: business logic theo resource (`useProducts`, `useProductVariants`, `useOrders`...).
- `api/*`: request layer theo resource (`products`, `variantImages`, `accounts`...).

## Stack giao dien
- React 19 + Vite + React Router.
- Tailwind + tailwindcss-animate + class-variance-authority.
- MUI dang duoc dung song song o nhieu trang admin/customer.
- `components/ui/*` theo huong shadcn-like (`button`, `card`, `badge`, `checkbox`, `separator`).

## Luu y ky thuat trong codebase hien tai
- Dang ton tai nhieu cach goi API:
  - `config/axios` (co `baseURL` va `withCredentials`)
  - `axios` truc tiep tu package
  - URL hard-code `http://localhost:5000/...`
- Co su khong dong nhat naming field tu backend (`id`, `productID`, `ProductID`, ...), nen nhieu trang co ham normalize.
- Style dang hybrid: Tailwind utility + MUI + mot so file CSS truyen thong trong `src/styles`.
