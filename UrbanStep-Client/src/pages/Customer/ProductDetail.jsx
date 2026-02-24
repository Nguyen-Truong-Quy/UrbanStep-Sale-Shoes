import React, { useEffect, useMemo, useState } from "react";
import axios from "axios";
import { useNavigate, useSearchParams } from "react-router-dom";

import Header from "../../components/header";
import Footer from "../../components/Footer";
import useProducts from "../../hooks/useProducts";

import productVariantsApi from "../../api/productVariants";
import { getImagesByVariantId } from "../../api/variantImages";
import variantPricesApi from "../../api/variantPrices";

import ArrowBackIosNewIcon from "@mui/icons-material/ArrowBackIosNew";
import FavoriteBorderIcon from "@mui/icons-material/FavoriteBorder";
import ShoppingCartCheckoutIcon from "@mui/icons-material/ShoppingCartCheckout";
import Inventory2Icon from "@mui/icons-material/Inventory2";
import LocalShippingIcon from "@mui/icons-material/LocalShipping";
import VerifiedIcon from "@mui/icons-material/Verified";
import AutorenewIcon from "@mui/icons-material/Autorenew";
import CategoryIcon from "@mui/icons-material/Category";
import StorefrontIcon from "@mui/icons-material/Storefront";
import SellOutlinedIcon from "@mui/icons-material/SellOutlined";
import TuneIcon from "@mui/icons-material/Tune";

const API_HOST = "http://localhost:5000";
const API_BASE = `${API_HOST}/api`;
const CART_STORAGE_KEY = "urbanstep_cart";
const MIN_QTY = 1;
const MAX_QTY = 3;

const money = (value) =>
  new Intl.NumberFormat("vi-VN", {
    style: "currency",
    currency: "VND",
    maximumFractionDigits: 0,
  }).format(Math.max(0, Number(value) || 0));

const getNumber = (value, fallback = 0) => {
  const n = Number(value);
  return Number.isFinite(n) ? n : fallback;
};

const getActivePriceRow = (rows = []) => {
  if (!Array.isArray(rows) || rows.length === 0) return null;
  const now = new Date();

  const activeRows = rows
    .filter((row) => {
      if (getNumber(row?.status) !== 1) return false;
      const from = row?.validFrom ? new Date(row.validFrom) : new Date("1970-01-01");
      const to = row?.validTo ? new Date(row.validTo) : new Date("2099-12-31");
      return now >= from && now <= to;
    })
    .sort(
      (a, b) =>
        new Date(b?.validFrom || "1970-01-01").getTime() -
        new Date(a?.validFrom || "1970-01-01").getTime()
    );

  if (activeRows.length > 0) return activeRows[0];

  return [...rows].sort((a, b) => getNumber(b?.id) - getNumber(a?.id))[0] || null;
};

const getPriceParts = (priceRow) => {
  if (!priceRow) return { base: 0, discount: 0, final: 0, hasDiscount: false };

  const base = getNumber(priceRow?.price);
  const discount = getNumber(priceRow?.discountPrice);
  const final = Math.max(0, base - discount);

  return {
    base,
    discount,
    final,
    hasDiscount: discount > 0 && base > final,
  };
};

const getOptionTypeId = (x) => getNumber(x?.optionTypeId ?? x?.OptionTypeId, 0);
const getOptionValueId = (x) => getNumber(x?.optionalValueId ?? x?.OptionalValueId ?? x?.id ?? x?.Id, 0);
const getOptionValueText = (x) => x?.value ?? x?.Value ?? x?.name ?? x?.Name ?? "";
const getOptionValuePrice = (x) => getNumber(x?.price ?? x?.Price, 0);
const getVariantId = (v) => getNumber(v?.id ?? v?.variantId ?? v?.variantID, 0);
const getVariantQuantity = (v) => getNumber(v?.quantity, 0);

const getOptionTypeName = (optionTypeId) => {
  if (optionTypeId === 1) return "Kích cỡ";
  if (optionTypeId === 2) return "Màu sắc";
  return `Tùy chọn #${optionTypeId || "Khác"}`;
};

export default function CustomerProductDetail() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const productId = getNumber(searchParams.get("id"), 0);

  const { products, loading: productsLoading } = useProducts();

  const [product, setProduct] = useState(null);
  const [variants, setVariants] = useState([]);
  const [activeVariant, setActiveVariant] = useState(null);

  const [images, setImages] = useState([]);
  const [activeImage, setActiveImage] = useState(null);

  const [activePriceRow, setActivePriceRow] = useState(null);
  const [variantOptionLinks, setVariantOptionLinks] = useState([]);
  const [optionalValueMap, setOptionalValueMap] = useState({});

  const [selectedByGroup, setSelectedByGroup] = useState({});
  const [quantity, setQuantity] = useState(1);
  const [loadingVariantData, setLoadingVariantData] = useState(false);
  const [screenError, setScreenError] = useState("");
  const [notice, setNotice] = useState("");

  const resolveImageUrl = (url) => {
    if (!url) return "";
    return url.startsWith("http") ? url : `${API_HOST}/${String(url).replace(/^\/+/, "")}`;
  };

  const loadOptionalValues = async () => {
    try {
      const res = await axios.get(`${API_BASE}/optional-values`);
      const map = {};
      for (const row of res?.data || []) {
        const id = getOptionValueId(row);
        if (id > 0) map[id] = row;
      }
      setOptionalValueMap(map);
    } catch (err) {
      console.error("Không thể tải danh sách OptionValue:", err);
      setOptionalValueMap({});
    }
  };

  useEffect(() => {
    loadOptionalValues();
  }, []);

  useEffect(() => {
    if (!Array.isArray(products) || products.length === 0 || productId <= 0) {
      setProduct(null);
      return;
    }

    const found = products.find((p) => getNumber(p?.productID ?? p?.id) === productId);
    setProduct(found || null);
  }, [products, productId]);

  useEffect(() => {
    if (productId <= 0) return;

    let mounted = true;
    const loadVariants = async () => {
      try {
        setScreenError("");
        const res = await productVariantsApi.getAll(productId);
        const all = Array.isArray(res?.data) ? res.data : [];
        const activeRows = all.filter((v) => getNumber(v?.status) === 1);

        if (!mounted) return;
        setVariants(activeRows);
        setActiveVariant(activeRows[0] || null);
      } catch (err) {
        console.error("Không thể tải ProductVariant:", err);
        if (!mounted) return;
        setVariants([]);
        setActiveVariant(null);
        setScreenError("Không thể tải danh sách biến thể.");
      }
    };

    loadVariants();
    return () => {
      mounted = false;
    };
  }, [productId]);

  useEffect(() => {
    if (!activeVariant) {
      setImages([]);
      setActiveImage(null);
      setActivePriceRow(null);
      setVariantOptionLinks([]);
      return;
    }

    let mounted = true;
    const loadVariantData = async () => {
      setLoadingVariantData(true);
      setScreenError("");
      setNotice("");
      setSelectedByGroup({});

      try {
        const variantId = getVariantId(activeVariant);
        const [imageRows, priceRes, optionRes] = await Promise.all([
          getImagesByVariantId(variantId),
          variantPricesApi.getAllByVariantId(variantId),
          axios.get(`${API_BASE}/variant-option-values/by-variant/${variantId}`),
        ]);

        if (!mounted) return;

        const sortedImages = [...(Array.isArray(imageRows) ? imageRows : [])].sort(
          (a, b) => getNumber(a?.sortOrder) - getNumber(b?.sortOrder)
        );
        setImages(sortedImages);
        setActiveImage(sortedImages[0] || null);

        const activePrice = getActivePriceRow(priceRes?.data || []);
        setActivePriceRow(activePrice);

        setVariantOptionLinks(Array.isArray(optionRes?.data) ? optionRes.data : []);
      } catch (err) {
        console.error("Không thể tải dữ liệu biến thể:", err);
        if (!mounted) return;
        setImages([]);
        setActiveImage(null);
        setActivePriceRow(null);
        setVariantOptionLinks([]);
        setScreenError("Không thể tải dữ liệu ảnh/giá/tùy chọn của biến thể.");
      } finally {
        if (mounted) setLoadingVariantData(false);
      }
    };

    loadVariantData();
    return () => {
      mounted = false;
    };
  }, [activeVariant]);

  const optionGroups = useMemo(() => {
    const groups = {};

    for (const row of variantOptionLinks) {
      const optionValueId = getOptionValueId(row);
      if (!optionValueId || !optionalValueMap[optionValueId]) continue;

      const optionDetail = optionalValueMap[optionValueId];
      const optionTypeId = getOptionTypeId(optionDetail);

      if (!groups[optionTypeId]) {
        groups[optionTypeId] = {
          optionTypeId,
          label: getOptionTypeName(optionTypeId),
          items: [],
        };
      }

      groups[optionTypeId].items.push({
        id: optionValueId,
        text: getOptionValueText(optionDetail) || `Option #${optionValueId}`,
        price: getOptionValuePrice(optionDetail),
      });
    }

    const sorted = Object.values(groups).map((g) => ({
      ...g,
      items: [...g.items].sort((a, b) => a.text.localeCompare(b.text)),
    }));

    return sorted.sort((a, b) => a.optionTypeId - b.optionTypeId);
  }, [optionalValueMap, variantOptionLinks]);

  const selectedOptionTotal = useMemo(() => {
    let total = 0;
    for (const optionValueId of Object.values(selectedByGroup)) {
      const row = optionalValueMap[optionValueId];
      total += getOptionValuePrice(row);
    }
    return total;
  }, [optionalValueMap, selectedByGroup]);

  const priceParts = useMemo(() => getPriceParts(activePriceRow), [activePriceRow]);
  const finalPrice = Math.max(0, priceParts.final + selectedOptionTotal);
  const oldPrice = priceParts.hasDiscount ? Math.max(0, priceParts.base + selectedOptionTotal) : null;

  const variantStock = getVariantQuantity(activeVariant);
  const canBuy = !!activeVariant && variantStock > 0;

  const handleSelectOption = (groupId, optionValueId) => {
    setSelectedByGroup((prev) => {
      const current = prev[groupId];
      const next = { ...prev };
      if (current === optionValueId) {
        delete next[groupId];
      } else {
        next[groupId] = optionValueId;
      }
      return next;
    });
  };

  const updateQty = (value) => {
    const next = Math.min(MAX_QTY, Math.max(MIN_QTY, getNumber(value, 1)));
    setQuantity(next);
  };

  const handleAddToCart = () => {
    if (!canBuy || !activeVariant || !product) return;

    const payload = {
      productId: getNumber(product?.productID ?? product?.id),
      productName: product?.productName || "Sản phẩm",
      variantId: getVariantId(activeVariant),
      variantName: activeVariant?.variantName || "",
      quantity,
      optionValueIds: Object.values(selectedByGroup),
      unitPrice: finalPrice,
      createdAt: new Date().toISOString(),
    };

    try {
      const current = JSON.parse(localStorage.getItem(CART_STORAGE_KEY) || "[]");
      current.push(payload);
      localStorage.setItem(CART_STORAGE_KEY, JSON.stringify(current));
      setNotice("Đã thêm sản phẩm vào giỏ hàng tạm thời.");
    } catch (err) {
      console.error("Không thể lưu giỏ hàng local:", err);
      setNotice("Không thể thêm vào giỏ hàng lúc này.");
    }
  };

  const productName = product?.productName || "Sản phẩm";
  const shortDescription = product?.shortDescription || "Sản phẩm chưa có mô tả ngắn.";

  if (productsLoading) {
    return (
      <div className="min-h-screen bg-slate-50">
        <Header />
        <div className="mx-auto max-w-6xl px-4 py-16 text-center text-slate-500">
          Đang tải thông tin sản phẩm...
        </div>
        <Footer />
      </div>
    );
  }

  if (!product) {
    return (
      <div className="min-h-screen bg-slate-50">
        <Header />
        <div className="mx-auto max-w-6xl px-4 py-16 text-center text-slate-500">
          Không tìm thấy sản phẩm.
        </div>
        <Footer />
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-[radial-gradient(circle_at_top_left,_#eff6ff_0%,_#f8fafc_40%,_#ffffff_100%)]">
      <Header />

      <main className="mx-auto w-full max-w-7xl px-4 pb-16 pt-8 sm:px-6 lg:px-8">
        <nav className="mb-6 flex items-center gap-2 text-sm text-slate-500">
          <button
            onClick={() => navigate(-1)}
            className="inline-flex items-center gap-2 rounded-lg px-2 py-1.5 font-semibold text-slate-600 transition hover:bg-slate-100"
          >
            <ArrowBackIosNewIcon sx={{ fontSize: 14 }} />
            Quay lại
          </button>
          <span>/</span>
          <span className="font-medium text-slate-700">{productName}</span>
        </nav>

        {screenError && (
          <div className="mb-5 rounded-xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm font-medium text-rose-700">
            {screenError}
          </div>
        )}

        {notice && (
          <div className="mb-5 rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm font-medium text-emerald-700">
            {notice}
          </div>
        )}

        <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
          <section className="lg:col-span-5">
            <div className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
              <div className="relative aspect-square bg-slate-50 p-4 sm:p-6">
                <button
                  type="button"
                  className="absolute right-4 top-4 z-10 inline-flex h-10 w-10 items-center justify-center rounded-full border border-slate-200 bg-white text-slate-600 shadow-sm transition hover:border-rose-200 hover:text-rose-500"
                  title="Yêu thích sản phẩm"
                >
                  <FavoriteBorderIcon fontSize="small" />
                </button>

                {activeImage ? (
                  <img
                    src={resolveImageUrl(activeImage?.url)}
                    alt={productName}
                    className="h-full w-full object-contain transition duration-300 hover:scale-[1.02]"
                    onError={(e) => {
                      e.currentTarget.src = "https://via.placeholder.com/900x900?text=Image+Error";
                    }}
                  />
                ) : (
                  <div className="grid h-full place-items-center text-sm font-medium text-slate-400">
                    Chưa có ảnh cho biến thể này
                  </div>
                )}
              </div>

              <div className="flex min-h-[96px] flex-wrap gap-3 border-t border-slate-100 bg-slate-50 p-4">
                {images.length === 0 && (
                  <span className="text-sm text-slate-400">Không có ảnh phụ</span>
                )}
                {images.map((img) => (
                  <button
                    type="button"
                    key={getNumber(img?.id)}
                    onClick={() => setActiveImage(img)}
                    className={`h-20 w-20 overflow-hidden rounded-xl border-2 transition ${
                      activeImage?.id === img?.id
                        ? "border-indigo-500 shadow-md shadow-indigo-100"
                        : "border-slate-200 hover:border-indigo-300"
                    }`}
                  >
                    <img
                      src={resolveImageUrl(img?.url)}
                      alt={productName}
                      className="h-full w-full object-cover"
                      onError={(e) => {
                        e.currentTarget.src = "https://via.placeholder.com/120x120?text=Error";
                      }}
                    />
                  </button>
                ))}
              </div>
            </div>
          </section>

          <section className="space-y-5 lg:col-span-4">
            <div className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
              <div className="bg-gradient-to-r from-indigo-600 to-blue-600 px-5 py-4 text-white">
                <h1 className="text-2xl font-black leading-tight">{productName}</h1>
                <p className="mt-1 text-sm text-indigo-100">{shortDescription}</p>
              </div>
              <div className="grid grid-cols-2 gap-3 p-5">
                <div className="rounded-xl border border-slate-200 bg-slate-50 p-3">
                  <p className="mb-1 flex items-center gap-1 text-xs font-bold uppercase text-slate-500">
                    <CategoryIcon fontSize="inherit" /> Mã sản phẩm
                  </p>
                  <p className="font-semibold text-slate-900">#{getNumber(product?.productID ?? product?.id)}</p>
                </div>
                <div className="rounded-xl border border-slate-200 bg-slate-50 p-3">
                  <p className="mb-1 flex items-center gap-1 text-xs font-bold uppercase text-slate-500">
                    <StorefrontIcon fontSize="inherit" /> Trạng thái
                  </p>
                  <p className="font-semibold text-emerald-700">Hoạt động</p>
                </div>
              </div>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <div className="mb-4 flex items-center justify-between gap-2">
                <h2 className="text-lg font-black text-slate-900">Chọn ProductVariant</h2>
                {loadingVariantData && <span className="text-xs font-medium text-slate-500">Đang tải...</span>}
              </div>

              {variants.length === 0 ? (
                <p className="text-sm text-slate-500">Sản phẩm chưa có biến thể hoạt động.</p>
              ) : (
                <div className="grid grid-cols-2 gap-3">
                  {variants.map((v) => {
                    const vid = getVariantId(v);
                    const isActive = getVariantId(activeVariant) === vid;
                    return (
                      <button
                        type="button"
                        key={vid}
                        onClick={() => setActiveVariant(v)}
                        className={`rounded-xl border-2 px-3 py-3 text-left transition ${
                          isActive
                            ? "border-indigo-500 bg-indigo-50 shadow-sm"
                            : "border-slate-200 bg-white hover:border-indigo-300"
                        }`}
                      >
                        <p className="text-sm font-bold text-slate-900">{v?.variantName || `Biến thể #${vid}`}</p>
                        <p className="mt-1 text-xs text-slate-500">Kho: {getVariantQuantity(v)}</p>
                      </button>
                    );
                  })}
                </div>
              )}
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <div className="mb-4 flex items-center gap-2">
                <TuneIcon sx={{ fontSize: 18, color: "#2563eb" }} />
                <h2 className="text-lg font-black text-slate-900">OptionValue</h2>
              </div>

              {optionGroups.length === 0 ? (
                <p className="text-sm text-slate-500">Biến thể này chưa gán OptionValue.</p>
              ) : (
                <div className="space-y-4">
                  {optionGroups.map((group) => (
                    <div key={group.optionTypeId} className="rounded-xl border border-slate-200 bg-slate-50 p-3">
                      <p className="mb-3 text-xs font-bold uppercase tracking-wide text-slate-500">{group.label}</p>
                      <div className="flex flex-wrap gap-2">
                        {group.items.map((item) => {
                          const active = selectedByGroup[group.optionTypeId] === item.id;
                          return (
                            <button
                              type="button"
                              key={item.id}
                              onClick={() => handleSelectOption(group.optionTypeId, item.id)}
                              className={`rounded-full border px-3 py-1.5 text-sm font-semibold transition ${
                                active
                                  ? "border-emerald-500 bg-emerald-50 text-emerald-700"
                                  : "border-slate-300 bg-white text-slate-700 hover:border-emerald-300"
                              }`}
                            >
                              {item.text}
                              {item.price > 0 ? ` (+${money(item.price)})` : ""}
                            </button>
                          );
                        })}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </section>

          <aside className="lg:col-span-3">
            <div className="sticky top-6 rounded-2xl border border-slate-200 bg-white p-5 shadow-lg">
              <p className="mb-2 flex items-center gap-1 text-sm font-semibold text-slate-500">
                <SellOutlinedIcon sx={{ fontSize: 18 }} />
                Giá hiện tại
              </p>

              <div className="mb-1 text-3xl font-black text-slate-900">{money(finalPrice)}</div>
              {oldPrice && <div className="text-sm font-semibold text-slate-400 line-through">{money(oldPrice)}</div>}
              {priceParts.hasDiscount && (
                <div className="mt-2 inline-flex items-center gap-1 rounded-full border border-rose-200 bg-rose-50 px-2.5 py-1 text-xs font-bold text-rose-700">
                  Tiết kiệm {money(priceParts.discount)}
                </div>
              )}

              <div className="my-5 rounded-xl border border-slate-200 bg-slate-50 p-4">
                <p className="text-xs font-bold uppercase tracking-wide text-slate-500">Tồn kho</p>
                <p className={`mt-1 text-base font-bold ${variantStock > 0 ? "text-emerald-700" : "text-rose-600"}`}>
                  {variantStock > 0 ? `Còn ${variantStock} sản phẩm` : "Hết hàng"}
                </p>
              </div>

              <div className="mb-5">
                <p className="mb-2 text-sm font-semibold text-slate-600">Số lượng</p>
                <div className="inline-flex overflow-hidden rounded-xl border border-slate-300">
                  <button
                    type="button"
                    onClick={() => updateQty(quantity - 1)}
                    className="h-10 w-10 text-lg font-bold text-slate-700 transition hover:bg-slate-100"
                  >
                    -
                  </button>
                  <input
                    value={quantity}
                    onChange={(e) => updateQty(e.target.value)}
                    className="h-10 w-14 border-x border-slate-300 text-center text-sm font-bold text-slate-900 outline-none"
                  />
                  <button
                    type="button"
                    onClick={() => updateQty(quantity + 1)}
                    className="h-10 w-10 text-lg font-bold text-slate-700 transition hover:bg-slate-100"
                  >
                    +
                  </button>
                </div>
              </div>

              <button
                type="button"
                onClick={handleAddToCart}
                disabled={!canBuy}
                className="inline-flex w-full items-center justify-center gap-2 rounded-xl bg-gradient-to-r from-indigo-600 to-blue-600 px-4 py-3 font-bold text-white transition hover:from-indigo-700 hover:to-blue-700 disabled:cursor-not-allowed disabled:opacity-50"
              >
                <ShoppingCartCheckoutIcon />
                Thêm vào giỏ hàng
              </button>

              <div className="mt-5 space-y-2 border-t border-slate-200 pt-5 text-sm">
                <div className="flex items-center gap-2 text-slate-700">
                  <LocalShippingIcon sx={{ fontSize: 18, color: "#16a34a" }} />
                  Miễn phí vận chuyển nội thành
                </div>
                <div className="flex items-center gap-2 text-slate-700">
                  <VerifiedIcon sx={{ fontSize: 18, color: "#2563eb" }} />
                  Hàng chính hãng, đầy đủ bảo hành
                </div>
                <div className="flex items-center gap-2 text-slate-700">
                  <AutorenewIcon sx={{ fontSize: 18, color: "#7c3aed" }} />
                  Đổi trả trong 7 ngày nếu lỗi
                </div>
                <div className="flex items-center gap-2 text-slate-700">
                  <Inventory2Icon sx={{ fontSize: 18, color: "#0f766e" }} />
                  Giới hạn mua tối đa {MAX_QTY} sản phẩm/lần
                </div>
              </div>
            </div>
          </aside>
        </div>
      </main>

      <Footer />
    </div>
  );
}
