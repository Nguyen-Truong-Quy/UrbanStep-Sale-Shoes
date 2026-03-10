# UI Guideline (Theo codebase hien tai)

## 1. UI stack dang dung
- Tailwind utility la nen chinh.
- MUI components/icons duoc dung nhieu o trang Admin.
- `components/ui/*` cung cap primitive theo huong shadcn-like.
- Co mot so legacy CSS file trong `src/styles`.

## 2. Quy tac giu nhat quan
- Feature moi uu tien Tailwind + `components/ui/*`.
- Neu page da dung MUI nhieu thi tiep tuc MUI trong page do de tranh vo style.
- Han che them CSS file moi neu co the dung utility class.

## 3. Token va utility
- Theme token nam trong `src/index.css` (`--background`, `--primary`, ...).
- Tailwind config da map token va bo sung animation plugin.
- Ham gop class dung `cn()` tu `src/lib/utils.js`.

## 4. Motion
- Trang login va route da dung `framer-motion`.
- Animation nen nhe, uu tien transition 180-300ms cho interactive UI.

## 5. Responsive
- Uu tien grid/flex utility (`grid-cols-*`, `md:*`, `lg:*`).
- Kiem tra toi thieu 2 moc: mobile (<768) va desktop (>=1024).

## 6. A11y toi thieu
- Input phai co label/placeholder ro rang.
- Button icon-only can co tooltip/aria-label.
- Mau text va nen dam bao de doc (tranh contrast thap).
