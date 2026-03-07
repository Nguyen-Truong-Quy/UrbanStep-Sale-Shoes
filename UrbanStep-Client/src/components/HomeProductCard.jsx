import React from "react";
import { Link } from "react-router-dom";
import { Button } from "@/components/ui/button";

const money = (value) =>
  new Intl.NumberFormat("vi-VN", {
    style: "currency",
    currency: "VND",
    maximumFractionDigits: 0,
  }).format(Math.max(0, Number(value) || 0));

export default function HomeProductCard({ product }) {
  if (!product) return null;

  const original = Number(product.originalPrice) || 0;
  const sale = Number(product.salePrice) || 0;
  const hasDiscount = original > sale;
  const discountPercent = hasDiscount && original > 0 ? Math.round(((original - sale) / original) * 100) : 0;

  return (
    <article className="group relative overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm transition-all duration-200 ease-out hover:-translate-y-1 hover:border-slate-300 hover:shadow-lg hover:shadow-slate-200/70">
      <div className="pointer-events-none absolute inset-x-0 top-0 h-20 bg-gradient-to-b from-slate-50 to-transparent" />

      <div className="relative p-6 pb-4">
        {hasDiscount && (
          <span className="absolute left-4 top-4 rounded-full border border-rose-200 bg-rose-50 px-2 py-1 text-xs font-semibold text-rose-700">
            -{discountPercent}%
          </span>
        )}

        <Link
          to={`/productdetail?id=${product.id}`}
          className="block overflow-hidden rounded-xl border border-slate-100 bg-slate-50/80"
        >
          <div className="aspect-square p-4">
            <img
              src={product.image || "https://via.placeholder.com/640x640?text=No+Image"}
              alt={product.displayName || "Product"}
              className="h-full w-full object-contain transition-transform duration-200 ease-out group-hover:scale-[1.02]"
              onError={(event) => {
                event.currentTarget.src = "https://via.placeholder.com/640x640?text=No+Image";
              }}
            />
          </div>
        </Link>
      </div>

      <div className="flex flex-1 flex-col border-t border-slate-100 px-6 pb-6 pt-5">
        <Link
          to={`/productdetail?id=${product.id}`}
          className="min-h-14 text-xl font-semibold leading-7 text-slate-900 transition-colors duration-200 hover:text-blue-700"
        >
          {product.displayName}
        </Link>

        <div className="mt-4 flex flex-col gap-1.5">
          {hasDiscount && <span className="text-sm font-medium text-slate-400 line-through">{money(original)}</span>}
          <span className="text-2xl font-bold leading-8 text-rose-600">{money(sale)}</span>
        </div>

        <Button
          asChild
          variant="outline"
          className="mt-6 h-11 w-full rounded-xl text-base font-semibold transition-all duration-200 ease-out hover:border-blue-300 hover:bg-blue-50 active:translate-y-px"
        >
          <Link to={`/productdetail?id=${product.id}`}>Xem chi tiet</Link>
        </Button>
      </div>
    </article>
  );
}
