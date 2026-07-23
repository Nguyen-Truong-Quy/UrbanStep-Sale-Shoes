import test from "node:test";
import assert from "node:assert/strict";

import {
  getSelectedOptionalValueId,
  pickActivePriceRowForSelection,
} from "./useProductDetail.pricing.js";

test("prefers group 1 option as the selected optional value", () => {
  const selected = getSelectedOptionalValueId({ 1: 2, 2: 1 });
  assert.equal(selected, 2);
});

test("falls back to the first selected option when group 1 is not present", () => {
  const selected = getSelectedOptionalValueId({ 2: 7, 3: 9 });
  assert.equal(selected, 7);
});

test("picks the active exact-match price row for the selected optional value", () => {
  const now = new Date("2026-07-21T07:00:00.000Z");
  const rows = [
    { id: 10, optionalValueId: null, price: 1000000, discountPrice: 0, status: 0, validFrom: "2026-07-21T06:00:00.000Z", validTo: "2026-07-30T06:00:00.000Z" },
    { id: 11, optionalValueId: 2, price: 2000000, discountPrice: 0, status: 0, validFrom: "2026-07-21T06:30:00.000Z", validTo: "2026-07-30T06:30:00.000Z" },
  ];

  const result = pickActivePriceRowForSelection(rows, 2, now);

  assert.equal(result?.id, 11);
});

test("falls back to the base variant price when the selected option has no own price row", () => {
  const now = new Date("2026-07-21T07:00:00.000Z");
  const rows = [
    { id: 10, optionalValueId: null, price: 1000000, discountPrice: 0, status: 0, validFrom: "2026-07-21T06:00:00.000Z", validTo: "2026-07-30T06:00:00.000Z" },
  ];

  const result = pickActivePriceRowForSelection(rows, 2, now);

  assert.equal(result?.id, 10);
});
