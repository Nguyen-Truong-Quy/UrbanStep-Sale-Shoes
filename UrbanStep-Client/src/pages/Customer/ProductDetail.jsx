import React, { useCallback, useEffect, useMemo, useState } from "react";
import axios from "axios";
import { useNavigate, useSearchParams } from "react-router-dom";

import Header from "../../components/header";
import Footer from "../../components/Footer";
import useProducts from "../../hooks/useProducts";
import useCategories from "../../hooks/useCategories";
import useProvider from "../../hooks/useProvider";
import { useAuth } from "../../Context/AuthProvider";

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
import ShoppingBagIcon from "@mui/icons-material/ShoppingBag";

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
const getOptionalValueId = (x) => getNumber(x?.id ?? x?.Id ?? x?.optionalValueId ?? x?.OptionalValueId, 0);
const getVariantOptionValueId = (x) =>
  getNumber(
    x?.optionalValueId ?? x?.OptionalValueId ?? x?.optionValueId ?? x?.OptionValueId ?? x?.id ?? x?.Id,
    0
  );
const getVariantOptionVariantId = (x) =>
  getNumber(x?.variantId ?? x?.VariantId ?? x?.productVariantId ?? x?.ProductVariantId, 0);
const getOptionValueText = (x) => x?.value ?? x?.Value ?? x?.name ?? x?.Name ?? "";
const getOptionValuePrice = (x) => getNumber(x?.price ?? x?.Price, 0);
const getVariantId = (v) => getNumber(v?.id ?? v?.variantId ?? v?.variantID, 0);
const getVariantQuantity = (v) => getNumber(v?.quantity, 0);
const getImageOptionalValueId = (x) =>
  getNumber(x?.optionalValueId ?? x?.OptionalValueId ?? x?.optionValueId ?? x?.OptionValueId, 0);

const getOptionTypeName = (optionTypeId) => {
  if (optionTypeId === 1) return "Kích cỡ";
  if (optionTypeId === 2) return "Màu sắc";
  return `Tùy chọn #${optionTypeId || "Khác"}`;
};

export default function CustomerProductDetail() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const productId = getNumber(searchParams.get("id"), 0);
  const { auth } = useAuth();
  const token = auth?.accessToken;
  const accountId = getNumber(auth?.accountId, 0);

  const { products, loading: productsLoading } = useProducts();
  const { categories } = useCategories();
  const { providers } = useProvider();

  const [product, setProduct] = useState(null);
  const [variants, setVariants] = useState([]);
  const [activeVariant, setActiveVariant] = useState(null);

  const [images, setImages] = useState([]);
  const [activeImage, setActiveImage] = useState(null);

  const [activePriceRow, setActivePriceRow] = useState(null);
  const [allVariantOptionLinks, setAllVariantOptionLinks] = useState([]);
  const [optionalValueMap, setOptionalValueMap] = useState({});
  const [rankCalculatedPrice, setRankCalculatedPrice] = useState(null);
  const [rankMeta, setRankMeta] = useState({ appliedRank: "Standard", discountRate: 0 });

  const [selectedByGroup, setSelectedByGroup] = useState({});
  const [quantity, setQuantity] = useState(1);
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
        const id = getOptionalValueId(row);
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
      setRankCalculatedPrice(null);
      setRankMeta({ appliedRank: "Standard", discountRate: 0 });
      return;
    }

    let mounted = true;
    const loadVariantData = async () => {
      setScreenError("");
      setNotice("");
      // Keep previous variant data while fetching the next one to avoid UI flicker.

      try {
        const variantId = getVariantId(activeVariant);
        const [imageRows, priceRes] = await Promise.all([
          getImagesByVariantId(variantId),
          variantPricesApi.getAllByVariantId(variantId),
        ]);

        if (!mounted) return;

        const sortedImages = [...(Array.isArray(imageRows) ? imageRows : [])].sort(
          (a, b) => getNumber(a?.sortOrder) - getNumber(b?.sortOrder)
        );
        setImages(sortedImages);
        setActiveImage(sortedImages[0] || null);

        const activePrice = getActivePriceRow(priceRes?.data || []);
        setActivePriceRow(activePrice);

      } catch (err) {
        console.error("Không thể tải dữ liệu biến thể:", err);
        if (!mounted) return;
        setScreenError("Không thể tải dữ liệu ảnh/giá/tùy chọn của biến thể.");
      }
    };

    loadVariantData();
    return () => {
      mounted = false;
    };
  }, [activeVariant]);

  useEffect(() => {
    const variantPriceId = getNumber(activePriceRow?.id ?? activePriceRow?.Id, 0);
    if (variantPriceId <= 0 || (accountId <= 0 && !token)) {
      setRankCalculatedPrice(null);
      setRankMeta({ appliedRank: "Standard", discountRate: 0 });
      return;
    }

    let mounted = true;
    const loadRankPrice = async () => {
      try {
        const params = {};
        if (accountId > 0) params.accountId = accountId;
        const config = token ? { headers: { Authorization: `Bearer ${token}` } } : {};
        const res = await variantPricesApi.getCalculatedPrice(variantPriceId, params, config);
        const data = res?.data || {};
        if (!mounted) return;

        const calculated = getNumber(data?.price, Number.NaN);
        setRankCalculatedPrice(Number.isFinite(calculated) ? calculated : null);
        setRankMeta({
          appliedRank: data?.appliedRank || "Standard",
          discountRate: getNumber(data?.discountRate, 0),
        });
      } catch (err) {
        if (!mounted) return;
        console.error("Không thể tính giá theo rank:", err);
        setRankCalculatedPrice(null);
        setRankMeta({ appliedRank: "Standard", discountRate: 0 });
      }
    };

    loadRankPrice();
    return () => {
      mounted = false;
    };
  }, [activePriceRow, accountId, token]);

  useEffect(() => {
    let mounted = true;

    const loadAllVariantOptionLinks = async () => {
      const variantIds = [...new Set((variants || []).map((v) => getVariantId(v)).filter((id) => id > 0))];
      if (variantIds.length === 0) {
        setAllVariantOptionLinks([]);
        return;
      }

      try {
        const responses = await Promise.all(
          variantIds.map((variantId) =>
            axios.get(`${API_BASE}/variant-option-values/by-variant/${variantId}`).catch(() => ({ data: [] }))
          )
        );
        if (!mounted) return;

        const dedup = new Map();
        for (const response of responses) {
          const rows = Array.isArray(response?.data) ? response.data : [];
          for (const row of rows) {
            const rowVariantId = getVariantOptionVariantId(row);
            const optionValueId = getVariantOptionValueId(row);
            if (rowVariantId <= 0 || optionValueId <= 0) continue;
            dedup.set(`${rowVariantId}-${optionValueId}`, row);
          }
        }

        setAllVariantOptionLinks([...dedup.values()]);
      } catch (err) {
        console.error("Khong the tai danh sach VariantOptionValue toan bo:", err);
        if (!mounted) return;
        setAllVariantOptionLinks([]);
      }
    };

    loadAllVariantOptionLinks();
    return () => {
      mounted = false;
    };
  }, [variants]);

  const activeVariantOptionValueIds = useMemo(() => {
    const activeVariantId = getVariantId(activeVariant);
    if (activeVariantId <= 0) return new Set();

    const ids = new Set();
    for (const row of allVariantOptionLinks) {
      const rowVariantId = getVariantOptionVariantId(row);
      if (rowVariantId !== activeVariantId) continue;

      const optionValueId = getVariantOptionValueId(row);
      if (optionValueId > 0) ids.add(optionValueId);
    }

    return ids;
  }, [activeVariant, allVariantOptionLinks]);

  const optionGroups = useMemo(() => {
    const groups = {};
    for (const row of allVariantOptionLinks) {
      const optionValueId = getVariantOptionValueId(row);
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

      if (!groups[optionTypeId].items.some((item) => item.id === optionValueId)) {
        groups[optionTypeId].items.push({
          id: optionValueId,
          text: getOptionValueText(optionDetail) || `Option #${optionValueId}`,
          price: getOptionValuePrice(optionDetail),
        });
      }
    }

    const sorted = Object.values(groups).map((g) => ({
      ...g,
      items: [...g.items].sort((a, b) => a.text.localeCompare(b.text)),
    }));

    return sorted.sort((a, b) => a.optionTypeId - b.optionTypeId);
  }, [allVariantOptionLinks, optionalValueMap]);

  useEffect(() => {
    setSelectedByGroup((prev) => {
      let changed = false;
      const next = {};

      for (const [groupId, optionValueId] of Object.entries(prev)) {
        if (activeVariantOptionValueIds.has(getNumber(optionValueId, 0))) {
          next[groupId] = optionValueId;
        } else {
          changed = true;
        }
      }

      return changed ? next : prev;
    });
  }, [activeVariantOptionValueIds]);

  const selectedOptionTotal = useMemo(() => {
    let total = 0;
    for (const optionValueId of Object.values(selectedByGroup)) {
      const row = optionalValueMap[optionValueId];
      total += getOptionValuePrice(row);
    }
    return total;
  }, [optionalValueMap, selectedByGroup]);

  const priceParts = useMemo(() => getPriceParts(activePriceRow), [activePriceRow]);
  const baseAfterHardDiscount = priceParts.final;
  const hasRankDiscount = rankCalculatedPrice != null && rankCalculatedPrice < baseAfterHardDiscount;
  const effectiveBasePrice = hasRankDiscount ? rankCalculatedPrice : baseAfterHardDiscount;
  const finalPrice = Math.max(0, effectiveBasePrice + selectedOptionTotal);
  const oldPrice = hasRankDiscount
    ? Math.max(0, baseAfterHardDiscount + selectedOptionTotal)
    : priceParts.hasDiscount
    ? Math.max(0, priceParts.base + selectedOptionTotal)
    : null;
  const savingsAmount = oldPrice != null ? Math.max(0, oldPrice - finalPrice) : 0;

  const variantStock = getVariantQuantity(activeVariant);
  const canBuy = !!activeVariant && variantStock > 0;

  const pickImageBySelectedOptions = useCallback(
    (selection) => {
      const selectedIds = new Set(
        Object.values(selection || {})
          .map((id) => getNumber(id, 0))
          .filter((id) => id > 0)
      );
      if (selectedIds.size === 0) return null;

      return images.find((img) => selectedIds.has(getImageOptionalValueId(img))) || null;
    },
    [images]
  );

  useEffect(() => {
    if (images.length === 0) {
      if (activeImage != null) setActiveImage(null);
      return;
    }

    const matchedByOption = pickImageBySelectedOptions(selectedByGroup);
    if (matchedByOption) {
      if (getNumber(activeImage?.id, 0) !== getNumber(matchedByOption?.id, 0)) {
        setActiveImage(matchedByOption);
      }
      return;
    }

    const activeStillExists = images.some((img) => getNumber(img?.id, 0) === getNumber(activeImage?.id, 0));
    if (!activeStillExists) {
      setActiveImage(images[0]);
    }
  }, [activeImage, images, pickImageBySelectedOptions, selectedByGroup]);

  const handleSelectOption = (groupId, optionValueId) => {
    if (!activeVariantOptionValueIds.has(optionValueId)) return;

    setSelectedByGroup((prev) => {
      const current = prev[groupId];
      const next = { ...prev };
      if (current === optionValueId) {
        delete next[groupId];
      } else {
        next[groupId] = optionValueId;
      }

      // Uu tien anh cua option vua click.
      const directMatch =
        current === optionValueId
          ? null
          : images.find((img) => getImageOptionalValueId(img) === getNumber(optionValueId, 0)) || null;

      const matchedByOption = directMatch || pickImageBySelectedOptions(next);
      if (matchedByOption) {
        setActiveImage(matchedByOption);
      }
      return next;
    });
  };

  const updateQty = (value) => {
    const next = Math.min(MAX_QTY, Math.max(MIN_QTY, getNumber(value, 1)));
    setQuantity(next);
  };

  const addToCart = () => {
    if (!canBuy || !activeVariant || !product) return false;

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
      return true;
    } catch (err) {
      console.error("Không thể lưu giỏ hàng local:", err);
      setNotice("Không thể thêm vào giỏ hàng lúc này.");
      return false;
    }
  };

  const handleAddToCart = () => {
    addToCart();
  };

  const handleBuyNow = () => {
    const added = addToCart();
    if (added) navigate("/cart");
  };

  const productName = product?.productName || "Sản phẩm";
  const shortDescription = product?.shortDescription || "Sản phẩm chưa có mô tả ngắn.";
  const categoryName = useMemo(() => {
    const inlineName =
      product?.categoryName ??
      product?.CategoryName ??
      product?.accessoryName ??
      product?.accessoriesName ??
      product?.accessory?.name;
    if (inlineName) return inlineName;

    const categoryId = getNumber(product?.accessoriesID ?? product?.categoryID ?? product?.accessoryID, 0);
    if (categoryId <= 0) return "ChÆ°a cáº­p nháº­t";

    const found = (categories || []).find(
      (c) => getNumber(c?.id ?? c?.categoryID ?? c?.CategoryID, 0) === categoryId
    );
    return found?.name ?? found?.categoryName ?? found?.CategoryName ?? "ChÆ°a cáº­p nháº­t";
  }, [categories, product]);

  const providerName = useMemo(() => {
    const inlineName =
      product?.providerName ??
      product?.ProviderName ??
      product?.provider?.name ??
      product?.provider?.providerName;
    if (inlineName) return inlineName;

    const providerId = getNumber(product?.providerID ?? product?.ProviderID ?? product?.providerId, 0);
    if (providerId <= 0) return "ChÆ°a cáº­p nháº­t";

    const found = (providers || []).find(
      (p) => getNumber(p?.id ?? p?.providerID ?? p?.ProviderID, 0) === providerId
    );
    return found?.name ?? found?.providerName ?? found?.ProviderName ?? "ChÆ°a cáº­p nháº­t";
  }, [product, providers]);

  const activeVariantName = activeVariant?.variantName || "Chưa chọn phân loại";

  if (productsLoading) {
    return (
      <div className="min-h-screen bg-slate-50">
        <Header />
        <div className="mx-auto w-full max-w-[1700px] px-4 pb-20 pt-10 sm:px-6 lg:w-[90%] xl:w-[70%]">
          <div className="animate-pulse space-y-5">
            <div className="h-10 w-72 rounded-2xl bg-slate-200" />
            <div className="grid grid-cols-1 gap-6 lg:grid-cols-10 lg:gap-7">
              <div className="space-y-4 lg:col-span-3">
                <div className="aspect-[4/5] rounded-3xl bg-slate-200" />
                <div className="grid grid-cols-5 gap-2">
                  {[...Array(5)].map((_, idx) => (
                    <div key={idx} className="aspect-square rounded-xl bg-slate-200" />
                  ))}
                </div>
              </div>
              <div className="space-y-4 lg:col-span-4">
                <div className="h-44 rounded-3xl bg-slate-200" />
                <div className="h-44 rounded-3xl bg-slate-200" />
                <div className="h-52 rounded-3xl bg-slate-200" />
              </div>
              <div className="h-[520px] rounded-3xl bg-slate-200 lg:col-span-3" />
            </div>
          </div>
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
    <div className="min-h-screen bg-[radial-gradient(circle_at_top,#eff6ff_0%,#f8fafc_45%,#ffffff_100%)]">
      <Header />

      <main className="mx-auto w-full px-4 pb-20 pt-10 sm:px-6 lg:px-8">
        <div className="mx-auto w-full max-w-[1700px] lg:w-[90%] xl:w-[70%]">
          <nav className="mb-6 flex items-center gap-2 rounded-2xl border border-slate-200 bg-white/90 px-3 py-2 text-sm text-slate-500 backdrop-blur">
            <button
              onClick={() => navigate(-1)}
              className="inline-flex items-center gap-2 rounded-lg px-2 py-1.5 font-semibold text-slate-600 transition-all duration-200 ease-out hover:bg-slate-100 active:translate-y-px"
            >
              <ArrowBackIosNewIcon sx={{ fontSize: 14 }} />
              Quay láº¡i
            </button>
            <span>/</span>
            <span className="font-medium text-slate-700">{productName}</span>
          </nav>

          {screenError && (
            <div className="mb-5 rounded-2xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm font-medium text-rose-700 shadow-sm">
              {screenError}
            </div>
          )}

          {notice && (
            <div className="toast-in mb-5 rounded-2xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm font-medium text-emerald-700 shadow-sm">
              {notice}
            </div>
          )}

          <div className="grid grid-cols-1 gap-6 lg:grid-cols-10 lg:gap-7">
            <section className="space-y-5 lg:col-span-3">
              <div className="overflow-hidden rounded-3xl border border-slate-200 bg-white shadow-lg shadow-slate-200/50">
                <div className="relative aspect-[4/5] bg-slate-50 p-4 sm:p-6">
                  <button
                    type="button"
                    className="absolute right-4 top-4 z-10 inline-flex h-10 w-10 items-center justify-center rounded-full border border-slate-200 bg-white text-slate-600 shadow-sm transition-all duration-200 ease-out hover:border-rose-200 hover:bg-rose-50 hover:text-rose-500 active:translate-y-px"
                    title="Yêu thích sản phẩm"
                  >
                    <FavoriteBorderIcon fontSize="small" />
                  </button>

                  {activeImage ? (
                    <img
                      src={resolveImageUrl(activeImage?.url)}
                      alt={productName}
                      className="h-full w-full object-contain transition-transform duration-200 ease-out hover:scale-[1.02]"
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
              </div>

              <div className="rounded-3xl border border-slate-200 bg-white p-4 shadow-lg shadow-slate-200/40">
                <p className="text-xs font-bold uppercase tracking-[0.12em] text-slate-500">Danh sách ảnh</p>
                <div className="mt-3 grid grid-cols-5 gap-2">
                  {images.length === 0 && (
                    <span className="col-span-full text-sm text-slate-400">Không có ảnh phụ</span>
                  )}
                  {images.map((img) => (
                    <button
                      type="button"
                      key={getNumber(img?.id)}
                      onClick={() => setActiveImage(img)}
                      className={`aspect-square overflow-hidden rounded-xl border-2 transition-all duration-200 ease-out hover:-translate-y-1 active:translate-y-px ${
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
              <div className="overflow-hidden rounded-3xl border border-slate-200 bg-white shadow-lg shadow-slate-200/40">
                <div className="bg-gradient-to-r from-slate-900 via-slate-800 to-indigo-900 px-5 py-5 text-white">
                  <h1 className="mt-2 text-2xl font-black leading-tight">{productName}</h1>
                  <p className="mt-2 text-sm text-slate-200">{shortDescription}</p>
                </div>

                <div className="grid gap-3 p-5 sm:grid-cols-2">
                  <div className="rounded-xl border border-slate-200 bg-slate-50 p-3">
                    <p className="mb-1 flex items-center gap-1 text-xs font-bold uppercase text-slate-500">
                      <CategoryIcon fontSize="inherit" /> Danh mục
                    </p>
                    <p className="font-semibold text-slate-900">{categoryName}</p>
                  </div>

                  <div className="rounded-xl border border-slate-200 bg-slate-50 p-3">
                    <p className="mb-1 flex items-center gap-1 text-xs font-bold uppercase text-slate-500">
                      <StorefrontIcon fontSize="inherit" /> Nhà cung cấp
                    </p>
                    <p className="font-semibold text-slate-900">{providerName}</p>
                  </div>
                </div>
              </div>

              <div className="rounded-3xl border border-slate-200 bg-white p-5 shadow-lg shadow-slate-200/40">
                <div className="mb-3 flex items-center justify-between gap-2">
                  <h2 className="text-lg font-black text-slate-900">Chọn phân loại</h2>
                  <span className="rounded-full bg-slate-100 px-2.5 py-1 text-xs font-semibold text-slate-600">
                    {variants.length} máº«u
                  </span>
                </div>

                {variants.length === 0 ? (
                  <p className="text-sm text-slate-500">Sản phẩm chưa có phân loại đang hoạt động.</p>
                ) : (
                  <div className="max-h-64 overflow-y-auto pr-1">
                    <div className="grid grid-cols-2 gap-2 sm:grid-cols-3">
                      {variants.map((v) => {
                        const vid = getVariantId(v);
                        const stock = getVariantQuantity(v);
                        const outOfStock = stock <= 0;
                        const isActive = getVariantId(activeVariant) === vid;
                        return (
                          <button
                            type="button"
                            key={vid}
                            onClick={() => setActiveVariant(v)}
                            className={`rounded-lg border px-2.5 py-2 text-left transition-all duration-200 ease-out active:translate-y-px ${
                              isActive
                                ? "border-indigo-500 bg-indigo-50 shadow-sm shadow-indigo-100"
                                : outOfStock
                                ? "border-slate-200 bg-slate-50"
                                : "border-slate-200 bg-white hover:border-indigo-300 hover:shadow-sm"
                            }`}
                            title={v?.variantName || `....... #${vid}`}
                          >
                            <div className="flex items-center gap-1.5">
                              <span
                                className={`inline-block h-2 w-2 rounded-full ${
                                  isActive ? "bg-indigo-500" : outOfStock ? "bg-rose-500" : "bg-emerald-500"
                                }`}
                              />
                              <p className="min-w-0 flex-1 truncate text-sm font-semibold text-slate-900">
                                {v?.variantName || `Biến thể #${vid}`}
                              </p>
                            </div>
                            <p className={`mt-1 text-[11px] font-semibold ${outOfStock ? "text-rose-600" : "text-slate-500"}`}>
                              {outOfStock ? "Hết hàng" : `Kho ${stock}`}
                            </p>
                          </button>
                        );
                      })}
                    </div>
                  </div>
                )}
              </div>
              <div className="rounded-3xl border border-slate-200 bg-white p-5 shadow-lg shadow-slate-200/40">
                <div className="mb-4 flex items-center gap-2">
                  <TuneIcon sx={{ fontSize: 18, color: "#2563eb" }} />
                  <h2 className="text-lg font-black text-slate-900">Tùy chọn màu</h2>
                </div>
                {optionGroups.length === 0 ? (
                  <p className="text-sm text-slate-500">Phân loại này chưa có tùy chọn thêm.</p>
                ) : (
                  <div className="space-y-4">
                    {optionGroups.map((group) => (
                      <div key={group.optionTypeId} className="rounded-xl border border-slate-200 bg-slate-50 p-3">
                        <p className="mb-3 text-xs font-bold uppercase tracking-wide text-slate-500">{group.label}</p>
                        <div className="flex flex-wrap gap-2">
                          {group.items.map((item) => {
                            const active = selectedByGroup[group.optionTypeId] === item.id;
                            const disabled = !activeVariantOptionValueIds.has(item.id);
                            return (
                              <button
                                type="button"
                                key={item.id}
                                disabled={disabled}
                                onClick={() => handleSelectOption(group.optionTypeId, item.id)}
                                className={`inline-flex items-center gap-1.5 rounded-xl border px-3 py-2 text-sm font-semibold transition-all duration-200 ease-out active:translate-y-px ${
                                  active
                                    ? "border-emerald-500 bg-emerald-50 text-emerald-700 shadow-sm"
                                    : disabled
                                    ? "cursor-not-allowed border-slate-200 bg-slate-100 text-slate-400 opacity-60"
                                    : "border-slate-300 bg-white text-slate-700 hover:border-emerald-300 hover:bg-emerald-50/40"
                                }`}
                              >
                                <span>{item.text}</span>
                                {item.price > 0 && (
                                  <span className="rounded-full bg-slate-100 px-2 py-0.5 text-[11px] font-bold text-slate-600">
                                    +{money(item.price)}
                                  </span>
                                )}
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
              <div className="sticky top-6 rounded-3xl border border-slate-200 bg-white p-5 shadow-xl shadow-slate-300/40">
                <div className="mb-4 rounded-2xl border border-indigo-100 bg-indigo-50/70 p-3.5">
                  <p className="text-xs font-bold uppercase tracking-wide text-indigo-700">Phân loại đã chọn</p>
                  <p className="mt-1 text-sm font-bold text-slate-900">{activeVariantName}</p>
                </div>

                <p className="mb-2 flex items-center gap-1 text-sm font-semibold text-slate-500">
                  <SellOutlinedIcon sx={{ fontSize: 18 }} />
                  Giá hiện tại
                </p>

                <div className="mb-1 text-4xl font-black leading-none text-slate-900">{money(finalPrice)}</div>
                {oldPrice && <div className="text-sm font-semibold text-slate-400 line-through">{money(oldPrice)}</div>}
                {savingsAmount > 0 && (
                  <div className="badge-pop mt-2 inline-flex items-center gap-1 rounded-full border border-rose-200 bg-rose-50 px-2.5 py-1 text-xs font-bold text-rose-700">
                    Tiáº¿t kiá»‡m {money(savingsAmount)}
                  </div>
                )}
                {hasRankDiscount && rankMeta.appliedRank !== "Standard" && (
                  <p className="mt-2 text-xs font-medium text-indigo-600">
                    Ưu đãi hạng {rankMeta.appliedRank}: -{Math.round(rankMeta.discountRate * 100)}%
                  </p>
                )}

                <div className="my-5 rounded-xl border border-slate-200 bg-slate-50 p-4">
                  <p className="text-xs font-bold uppercase tracking-wide text-slate-500"></p>
                  <p className={`mt-1 text-base font-bold ${variantStock > 0 ? "text-emerald-700" : "text-rose-600"}`}>
                    {variantStock > 0 ? `Còn ${variantStock} sản phẩm` : "Hết hàng"}
                  </p>
                </div>

                <div className="mb-5">
                  <p className="mb-2 text-sm font-semibold text-slate-600">Sá»‘ lÆ°á»£ng</p>
                  <div className="inline-flex overflow-hidden rounded-xl border border-slate-300">
                    <button
                      type="button"
                      onClick={() => updateQty(quantity - 1)}
                      className="h-10 w-10 text-lg font-bold text-slate-700 transition-all duration-200 ease-out hover:bg-slate-100 active:translate-y-px"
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
                      className="h-10 w-10 text-lg font-bold text-slate-700 transition-all duration-200 ease-out hover:bg-slate-100 active:translate-y-px"
                    >
                      +
                    </button>
                  </div>
                </div>

                <button
                  type="button"
                  onClick={handleAddToCart}
                  disabled={!canBuy}
                  className="inline-flex w-full items-center justify-center gap-2 rounded-xl bg-gradient-to-r from-indigo-600 to-blue-600 px-4 py-3.5 font-bold text-white transition-all duration-200 ease-out hover:from-indigo-700 hover:to-blue-700 active:translate-y-px disabled:cursor-not-allowed disabled:opacity-50"
                >
                  <ShoppingCartCheckoutIcon />
                  Thêm vào giỏ hàng
                </button>
                <button
                  type="button"
                  onClick={handleBuyNow}
                  disabled={!canBuy}
                  className="mt-3 inline-flex w-full items-center justify-center gap-2 rounded-xl border border-emerald-600 bg-emerald-50 px-4 py-3.5 font-bold text-emerald-700 transition-all duration-200 ease-out hover:bg-emerald-100 active:translate-y-px disabled:cursor-not-allowed disabled:opacity-50"
                >
                  <ShoppingBagIcon />
                  Mua hàng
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
                    Giá»›i háº¡n mua tá»‘i Ä‘a {MAX_QTY} sản phẩm/láº§n
                  </div>
                </div>
              </div>
            </aside>
          </div>
        </div>
      </main>

      <Footer />
    </div>
  );
}


