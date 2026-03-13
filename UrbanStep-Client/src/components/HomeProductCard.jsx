﻿import React from "react";
import { Link } from "react-router-dom";

const MILLION = 1_000_000;
const BILLION = 1_000_000_000;

const formatCompactNumber = (value, maxFractionDigits = 2) =>
  Number(value)
    .toFixed(maxFractionDigits)
    .replace(/\.?0+$/, "");

const formatPrice = (value) => {
  const safeValue = Math.max(0, Number(value) || 0);

  if (safeValue < MILLION) {
    return `${new Intl.NumberFormat("vi-VN", { maximumFractionDigits: 0 }).format(safeValue)} đ`;
  }

  if (safeValue < BILLION) {
    return `${formatCompactNumber(safeValue / MILLION)} Triệu`;
  }

  return `${formatCompactNumber(safeValue / BILLION)} Tỷ`;
};

export default function HomeProductCard({ product }) {
  if (!product) return null;

  const tags = Array.isArray(product.tags) ? product.tags.filter(Boolean).slice(0, 2) : [];
  const description = String(product.description || "").trim() || "No product description available.";
  const title = String(product.displayName || "San pham").replace(/\s+/g, " ").trim();
  const originalPrice = Math.max(0, Number(product.originalPrice ?? product.price ?? 0) || 0);
  const salePrice = Math.max(0, Number(product.salePrice ?? product.price ?? originalPrice) || 0);
  const hasDiscount = originalPrice > salePrice;
  const discountPercent = hasDiscount ? Math.round(((originalPrice - salePrice) / originalPrice) * 100) : 0;
  const imageSrc = product.image || "https://via.placeholder.com/400x300?text=No+Image";

  return (
    <article className="group relative flex w-full flex-col overflow-hidden rounded-[24px] border border-white/70 bg-white shadow-[0_18px_36px_-18px_rgba(75,70,105,0.42),0_8px_16px_-12px_rgba(75,70,105,0.28)] transition-all duration-300 ease-out hover:-translate-y-1 hover:shadow-[0_24px_42px_-18px_rgba(75,70,105,0.5),0_12px_22px_-12px_rgba(75,70,105,0.35)]">
      <div className="relative flex h-[260px] w-full items-center justify-center overflow-hidden rounded-t-[24px] bg-gradient-to-br from-[#7B73A6] to-[#4D4669]">
        <button
          type="button"
          className="absolute right-4 top-4 z-20 flex h-10 w-10 items-center justify-center rounded-full border border-white/40 bg-[#786fb2]/80 text-white shadow-lg shadow-black/20 backdrop-blur-md transition-all duration-200 hover:bg-[#877cc5] active:scale-95"
          aria-label="Add to favorites"
        >
          <svg
            xmlns="http://www.w3.org/2000/svg"
            fill="none"
            viewBox="0 0 24 24"
            strokeWidth={2.25}
            stroke="currentColor"
            className="w-5 h-5"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              d="M21 8.25c0-2.485-2.099-4.5-4.688-4.5-1.935 0-3.597 1.126-4.312 2.733-.715-1.607-2.377-2.733-4.313-2.733C5.1 3.75 3 5.765 3 8.25c0 7.22 9 12 9 12s9-4.78 9-12z"
            />
          </svg>
        </button>

        <Link
          to={`/productdetail?id=${product.id}`}
          className="relative z-10 w-[85%] pb-4 transition-all duration-500 ease-out group-hover:-translate-y-3 group-hover:-rotate-6 group-hover:scale-110"
        >
          <img
            src={imageSrc}
            alt={product.displayName || "Product"}
            className="object-contain w-full h-full drop-shadow-2xl"
            onError={(event) => {
              event.currentTarget.src = "https://via.placeholder.com/400x300?text=No+Image";
            }}
          />
        </Link>
      </div>

      <div className="relative z-20 -mt-5 flex flex-1 flex-col rounded-[24px] bg-white p-5">
        <Link
          to={`/productdetail?id=${product.id}`}
          className="line-clamp-2 text-[1.2rem] font-extrabold leading-[1.25] tracking-tight text-zinc-900 transition-colors hover:text-[#5A517B]"
        >
          {title}
        </Link>

        <div className="mt-2 flex flex-wrap gap-1.5">
          {tags.map((tag) => (
            <span
              key={tag}
              className="rounded border border-zinc-200 px-2 py-0.5 text-[10px] font-bold uppercase tracking-wider text-zinc-500"
            >
              {tag}
            </span>
          ))}
        </div>

        <p className="mt-3 line-clamp-3 text-[13px] leading-relaxed text-zinc-500">{description}</p>

        <div className="mt-auto grid grid-cols-[minmax(0,1fr)_auto] items-end gap-2.5 pt-5">
          <div className="flex min-w-0 flex-col">
            <span className="mb-0.5 text-[10px] font-bold uppercase tracking-widest text-zinc-400">Price</span>
            <div className="flex h-6 items-center gap-1.5">
              {hasDiscount ? (
                <>
                  <span className="text-[12px] font-semibold leading-none text-zinc-400 line-through">
                    {formatPrice(originalPrice)}
                  </span>
                  <span className="rounded-md bg-rose-50 px-1.5 py-0.5 text-[10px] font-bold text-rose-600">
                    -{discountPercent}%
                  </span>
                </>
              ) : (
                <>
                  <span className="text-[12px] font-semibold leading-none text-zinc-400 line-through">
                    <span aria-hidden="true" className="invisible">
                      {formatPrice(originalPrice)}
                    </span>
                  </span>
                  <span aria-hidden="true" className="invisible rounded-md bg-rose-50 px-1.5 py-0.5 text-[10px] font-bold text-rose-600">
                    -00%
                  </span>
                </>
              )}
            </div>
            <span className="mt-0.5 line-clamp-2 max-w-full whitespace-normal break-all text-[1.45rem] font-extrabold leading-tight tracking-tight text-zinc-900">
              {formatPrice(salePrice)}
            </span>
          </div>

          <Link
            to={`/productdetail?id=${product.id}`}
            className="inline-flex h-10 min-w-[118px] items-center justify-center rounded-xl bg-[#5A517B] px-4 text-[0.95rem] font-semibold text-white shadow-md shadow-[#5A517B]/25 transition-all hover:bg-[#463F61] hover:shadow-lg hover:shadow-[#5A517B]/35"
          >
            Mua hàng
          </Link>
        </div>
      </div>
    </article>
  );
}
