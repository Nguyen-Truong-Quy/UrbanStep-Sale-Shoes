# Variant Price Preview Context Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Đảm bảo trang `VariantPriceManager` luôn preview đúng bản ghi giá của `optionalValue` đang mở, không giữ nhầm preview của option khác.

**Architecture:** Tách logic chọn bản ghi preview thành helper thuần để test bằng `node:test`. Component `VariantPriceManager` sẽ sync `createdPriceId`, `calculatedData`, và rank preview theo `priceHistory` đã lọc bởi `optionalValueId`.

**Tech Stack:** React, node:test, Vite

---

### Task 1: Thêm helper chọn record preview

**Files:**
- Create: `UrbanStep-Client/src/pages/Admin/Product/Price/variantPricePreview.js`
- Create: `UrbanStep-Client/src/pages/Admin/Product/Price/variantPricePreview.test.js`

### Task 2: Đồng bộ preview trong VariantPriceManager

**Files:**
- Modify: `UrbanStep-Client/src/pages/Admin/Product/Price/VariantPriceManager.jsx`

### Task 3: Verify

**Files:**
- No code changes

Run:
- `node --test src/pages/Admin/Product/Price/variantPricePreview.test.js src/pages/Admin/Product/Price/variantPriceForm.test.js`
- `npx.cmd vite build --minify esbuild`
