# Pattern FE Hien Tai

## 1. Routing pattern

- `App.jsx` giu vai tro route registry trung tam.
- Dung `PersistLogin` lam wrapper route can refresh token.
- Chuyen trang co animation thong qua `AnimatePresence`.

## 2. API + Hook pattern

- Pattern chinh:
  1. `api/*.js` dong goi request CRUD theo resource.
  2. `hooks/use*.js` goi API, quan ly loading/error/state.
  3. `pages/*` goi hook, render UI va xu ly interaction.
- Hook thuong co `refresh/fetch` + `create/update/delete`.

## 3. Auth/session pattern

- Context auth: `Context/AuthProvider.jsx`.
- Refresh token: `useRefreshToken` + `PersistLogin`.
- Login social: `useLogin` + `api/auth.js`.

## 4. UI composition pattern

- Layout page: page-level component trong `pages/*`.
- Reusable UI primitives: `components/ui/*` + `lib/utils.cn`.
- Admin page thuong ket hop MUI icon + component shadcn/ui + Tailwind utility classes.

## 5. Data normalization pattern

- Vi API response field khong dong nhat, page/hook tu viet mapper helper:
  - vi du: `getProductId`, `getProviderId`, `normalizeStatus`.
- Pattern nay can tiep tuc giu neu backend chua chuan hoa DTO.

## 6. Cac debt/pattern can luu y

- API layer chua thong nhat (axios instance vs axios direct vs URL hard-code).
- Style chua thong nhat 100% (Tailwind + MUI + CSS file).
- Khi them feature moi, uu tien follow pattern hook-first + api-module.
