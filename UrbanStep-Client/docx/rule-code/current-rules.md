# Rule Code (Current FE)

## 1. Quy tac folder
- API request dat trong `src/api/<resource>.js`.
- Logic tai su dung dat trong `src/hooks/use<Resource>.js`.
- UI page dat trong `src/pages/<Area>/<Feature>.jsx`.
- UI component dung chung dat trong `src/components` hoac `src/components/ui`.

## 2. Quy tac dat ten
- Hook: `useXxx` (vd: `useProducts`, `useVariantPrices`).
- API module: danh tu so nhieu hoac ten resource (`products.js`, `variantImages.js`).
- Component/page: PascalCase.
- Bien helper nho: camelCase.

## 3. Quy tac data va error
- Hook quan ly state co ban: `loading`, `error`, `data(list/item)`.
- API error uu tien doc `err?.response?.data?.message`, fallback `err.message`.
- Khi backend field khong dong nhat, viet helper normalize trong page/hook (vd: `getProductId`, `normalizeStatus`).

## 4. Quy tac import
- Uu tien alias `@/` (da cau hinh trong `vite.config.js` + `jsconfig.json`) cho import tu `src`.
- Import relative van dang ton tai nhieu; khi tao code moi nen uu tien 1 kieu nhat quan (de xuat: alias `@/`).

## 5. Rule de agent follow khi tao code moi
- Khong hard-code host API moi trong file feature.
- Uu tien tai su dung `config/axios` cho endpoint can auth/cookie.
- Moi hook moi can co return object ro rang: state + actions.
- Tranh logic business nang trong page component, tach sang hook.
