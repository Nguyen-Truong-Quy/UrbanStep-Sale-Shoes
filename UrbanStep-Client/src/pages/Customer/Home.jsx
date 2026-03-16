import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import axios from "axios";
import Header from "../../components/header";
import Footer from "../../components/Footer";
import BannerImage from "../../assets/bannershoe.png";

import useProducts from "../../hooks/useProducts";
import useCategories from "../../hooks/useCategories";
import useProvider from "../../hooks/useProvider";
import productVariantsApi from "../../api/productVariants";
import { getImagesByVariantId } from "../../api/variantImages";
import variantPricesApi from "../../api/variantPrices";
import HomeProductCard from "../../components/HomeProductCard";
import HomeFilterSidebar from "../../components/home/HomeFilterSidebar";
import NotifyMessage from "../../components/notification/NotifyMessage";
import { PRICE_STATUS, PRODUCT_STATUS, VARIANT_STATUS } from "../../constrants/status";

import { Button } from "@/components/ui/button";

const API_HOST = "http://localhost:5000";
const API_BASE = `${API_HOST}/api`;
const HOME_DEBUG = import.meta.env.DEV;

const getNumber = (value, fallback = 0) => {
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : fallback;
};

const getVariantId = (row) => getNumber(row?.id ?? row?.variantId ?? row?.variantID, 0);
const getVariantStatus = (row) => getNumber(row?.status, VARIANT_STATUS.INACTIVE);
const getProductStatus = (row) => getNumber(row?.status, PRODUCT_STATUS.INACTIVE);
const getPriceStatus = (row) => getNumber(row?.status, PRICE_STATUS.INACTIVE);
const getProductCategoryId = (row) =>
  getNumber(row?.accessoriesID ?? row?.categoryID ?? row?.CategoryID ?? row?.accessoryID, 0);
const getProductProviderId = (row) =>
  getNumber(row?.providerID ?? row?.ProviderID ?? row?.providerId ?? row?.idProvider, 0);
const getVariantOptionValueId = (row) =>
  getNumber(row?.optionalValueId ?? row?.OptionalValueId ?? row?.optionValueId ?? row?.id, 0);
const getOptionTypeId = (row) => getNumber(row?.optionTypeId ?? row?.OptionTypeId, 0);
const getOptionValueText = (row) => (row?.value ?? row?.Value ?? row?.name ?? row?.Name ?? "").trim();
const unwrapRows = (payload) => {
  if (Array.isArray(payload)) return payload;
  if (Array.isArray(payload?.value)) return payload.value;
  if (Array.isArray(payload?.items)) return payload.items;
  return [];
};

const normalizeText = (value) => String(value || "").replace(/\s+/g, " ").trim();
const normalizeTagText = (value) => normalizeText(value).toUpperCase();
const normalizeNoAccent = (value) =>
  normalizeText(value)
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "");
const COLOR_WORDS = new Set([
  "black",
  "white",
  "red",
  "blue",
  "green",
  "yellow",
  "pink",
  "gray",
  "grey",
  "orange",
  "purple",
  "brown",
  "beige",
  "teal",
  "navy",
  "silver",
  "gold",
  "maroon",
  "olive",
  "mint",
  "cyan",
  "cream",
  "den",
  "trang",
  "do",
  "xanh",
  "vang",
  "hong",
  "xam",
  "tim",
  "nau",
  "bac",
  "reu",
  "kem",
  "ngoc",
]);
const isLikelyColorValue = (value) => {
  const normalized = normalizeNoAccent(value);
  if (!normalized) return false;
  const words = normalized.split(/[\s/,+-]+/).filter(Boolean);
  return words.some((word) => COLOR_WORDS.has(word));
};
const cleanColorLabel = (value) =>
  normalizeText(value).replace(/^(size|mau|màu|color)\s*[:-]?\s*/i, "");
const buildDisplayName = (productName, primaryColor) => {
  const cleanProductName = normalizeText(productName);
  const cleanColor = normalizeText(primaryColor);
  if (!cleanProductName && !cleanColor) return "San pham";
  if (!cleanColor) return cleanProductName;

  const productLower = cleanProductName.toLocaleLowerCase("vi-VN");
  const colorLower = cleanColor.toLocaleLowerCase("vi-VN");
  if (productLower.includes(colorLower)) return cleanProductName;

  return `${cleanProductName} - ${cleanColor}`;
};

const getActivePrice = (prices = []) => {
  const now = new Date();
  const rows = unwrapRows(prices);

  const strictActivePrice = rows.find((row) => {
    if (getPriceStatus(row) !== PRICE_STATUS.ACTIVE) return false;
    const from = row?.validFrom ? new Date(row.validFrom) : new Date("1970-01-01");
    const to = row?.validTo ? new Date(row.validTo) : new Date("2099-12-31");
    return now >= from && now <= to;
  });
  if (strictActivePrice) return strictActivePrice;

  // Compatibility fallback for legacy data where active/inactive might be flipped.
  return rows.find((row) => {
    if (getPriceStatus(row) !== PRICE_STATUS.INACTIVE) return false;
    const from = row?.validFrom ? new Date(row.validFrom) : new Date("1970-01-01");
    const to = row?.validTo ? new Date(row.validTo) : new Date("2099-12-31");
    return now >= from && now <= to;
  });
};

const getLatestPrice = (prices = []) =>
  [...unwrapRows(prices)].sort(
    (a, b) =>
      new Date(b?.validFrom || "1970-01-01").getTime() - new Date(a?.validFrom || "1970-01-01").getTime() ||
      getNumber(b?.id) - getNumber(a?.id)
  )[0] || null;

const resolveImageUrl = (url) => {
  if (!url) return "";
  if (url.startsWith("http")) return url;
  return `${API_HOST}/${String(url).replace(/^\/+/, "")}`;
};

const getErrorMeta = (error) => ({
  message: error?.message,
  status: error?.response?.status,
  url: error?.config?.url,
  data: error?.response?.data,
});

const PRICE_MIN_M = 0;
const PRICE_MAX_M = 200;
const SORT_BY = Object.freeze({
  NEWEST: "newest",
  PRICE_ASC: "price-asc",
  PRICE_DESC: "price-desc",
  NAME_ASC: "name-asc",
  NAME_DESC: "name-desc",
});

export default function BannerPage() {
  const { products, loading: productsLoading } = useProducts();
  const { categories, loading: categoriesLoading, error: categoriesError } = useCategories();
  const { providers, loading: providersLoading, error: providersError } = useProvider();
  const [displayProducts, setDisplayProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [isDesktopFilterOpen, setIsDesktopFilterOpen] = useState(true);
  const [isMobileFilterOpen, setIsMobileFilterOpen] = useState(false);
  const [priceRange, setPriceRange] = useState([PRICE_MIN_M, PRICE_MAX_M]);
  const [selectedCategoryIds, setSelectedCategoryIds] = useState([]);
  const [selectedProviderIds, setSelectedProviderIds] = useState([]);
  const [sortBy, setSortBy] = useState(SORT_BY.NEWEST);

  useEffect(() => {
    let mounted = true;

    const loadBannerProducts = async () => {
      if (!Array.isArray(products) || products.length === 0) {
        if (mounted) {
          setDisplayProducts([]);
          setLoading(false);
        }
        return;
      }

      if (mounted) setLoading(true);

      try {
        const activeProducts = products.filter((row) => getProductStatus(row) === PRODUCT_STATUS.ACTIVE);
        if (activeProducts.length === 0) {
          if (HOME_DEBUG) {
            console.log("[HOME_PRODUCTS] no active products", {
              productsCount: products.length,
            });
          }
          if (mounted) {
            setDisplayProducts([]);
            setLoading(false);
          }
          return;
        }

        const optionalValueMap = new Map();
        const colorTypeScore = new Map();
        let skipInvalidProductId = 0;
        let skipNoVariant = 0;
        let skipNoPrice = 0;
        let fallbackPriceCount = 0;
        let legacyVariantFallbackCount = 0;
        let productErrorCount = 0;

        if (HOME_DEBUG) {
          console.log("[HOME_PRODUCTS] start", {
            productsCount: products.length,
            activeProductsCount: activeProducts.length,
            productSample: activeProducts[0] || null,
          });
        }

        try {
          const optionalValuesRes = await axios.get(`${API_BASE}/optional-values`);
          unwrapRows(optionalValuesRes?.data).forEach((row) => {
            const id = getNumber(row?.id ?? row?.Id ?? row?.optionalValueId ?? row?.OptionalValueId, 0);
            if (id > 0) optionalValueMap.set(id, row);

            const typeId = getOptionTypeId(row);
            const valueText = getOptionValueText(row);
            if (typeId > 0 && isLikelyColorValue(valueText)) {
              colorTypeScore.set(typeId, (colorTypeScore.get(typeId) || 0) + 1);
            }
          });
          if (HOME_DEBUG) {
            console.log("[HOME_PRODUCTS] optional-values loaded", {
              count: optionalValueMap.size,
              colorTypeScore: Object.fromEntries(colorTypeScore),
            });
          }
        } catch (error) {
          if (HOME_DEBUG) {
            console.warn("[HOME_PRODUCTS] optional-values failed, continue without option labels", getErrorMeta(error));
          }
        }
        const preferredColorTypeId = [...colorTypeScore.entries()].sort((a, b) => b[1] - a[1])[0]?.[0] || 0;

        const productRows = await Promise.all(
          activeProducts.map(async (product) => {
            try {
              const productId = getNumber(product?.productID ?? product?.id, 0);
              if (productId <= 0) {
                skipInvalidProductId += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] skip invalid product id", { product });
                }
                return null;
              }

              const variantRes = await productVariantsApi.getAll(productId);
              const variantRows = unwrapRows(variantRes?.data);
              let activeVariants = variantRows
                .filter((row) => getVariantStatus(row) === VARIANT_STATUS.ACTIVE)
                .sort((a, b) => getVariantId(b) - getVariantId(a));
              if (activeVariants.length === 0) {
                // Compatibility fallback for legacy data where status is inverted.
                activeVariants = variantRows
                  .filter((row) => getVariantStatus(row) === VARIANT_STATUS.INACTIVE)
                  .sort((a, b) => getVariantId(b) - getVariantId(a));
                if (activeVariants.length > 0) legacyVariantFallbackCount += 1;
              }
              if (activeVariants.length === 0) {
                skipNoVariant += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] skip no active variant", {
                    productId,
                    productName: product?.productName,
                    variantsCount: variantRows.length,
                  });
                }
                return null;
              }

              let selectedVariantId = 0;
              let selectedPrice = null;
              let selectedActivePrice = null;

              for (const variant of activeVariants) {
                const candidateVariantId = getVariantId(variant);
                if (candidateVariantId <= 0) continue;

                const candidatePriceRes = await variantPricesApi.getAllByVariantId(candidateVariantId);
                const candidatePrices = unwrapRows(candidatePriceRes?.data || []);
                const candidateActivePrice = getActivePrice(candidatePrices);
                const candidatePrice = candidateActivePrice || getLatestPrice(candidatePrices);
                if (!candidatePrice) continue;

                if (!selectedPrice) {
                  selectedVariantId = candidateVariantId;
                  selectedPrice = candidatePrice;
                  selectedActivePrice = candidateActivePrice;
                }
                if (candidateActivePrice) {
                  selectedVariantId = candidateVariantId;
                  selectedPrice = candidatePrice;
                  selectedActivePrice = candidateActivePrice;
                  break;
                }
              }

              if (!selectedPrice || selectedVariantId <= 0) {
                skipNoPrice += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] skip no price on all active variants", {
                    productId,
                    productName: product?.productName,
                    activeVariantCount: activeVariants.length,
                  });
                }
                return null;
              }

              const [images, optionLinkRes] = await Promise.all([
                getImagesByVariantId(selectedVariantId),
                axios
                  .get(`${API_BASE}/variant-option-values/by-variant/${selectedVariantId}`)
                  .catch(() => ({ data: [] })),
              ]);

              const sortedImages = [...unwrapRows(images)].sort(
                (a, b) => getNumber(a?.sortOrder) - getNumber(b?.sortOrder)
              );
              const primaryImage = sortedImages[0];

              if (!selectedActivePrice) {
                fallbackPriceCount += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] no active price, fallback to latest", {
                    productId,
                    variantId: selectedVariantId,
                    chosenPriceId: selectedPrice?.id,
                    validFrom: selectedPrice?.validFrom,
                    validTo: selectedPrice?.validTo,
                  });
                }
              }

              const originalPrice = getNumber(selectedPrice?.price, 0);
              const discountAmount = getNumber(selectedPrice?.discountPrice, 0);
              const salePrice = Math.max(0, originalPrice - discountAmount);

              const seenOptionValueIds = new Set();
              const colorLabels = [];
              const optionLinks = unwrapRows(optionLinkRes?.data);

              optionLinks.forEach((link) => {
                const optionValueId = getVariantOptionValueId(link);
                if (optionValueId <= 0 || seenOptionValueIds.has(optionValueId)) return;
                seenOptionValueIds.add(optionValueId);

                const fromGlobalMap = optionalValueMap.get(optionValueId);
                const inlineOptionalValue = link?.optionalValue ?? link?.OptionalValue;
                const fallbackValue = (
                  link?.optionalValueName ??
                  link?.optionValueName ??
                  link?.value ??
                  link?.Value ??
                  ""
                ).trim();

                const baseOptionalValue = fromGlobalMap || inlineOptionalValue || {};
                const optionTypeId = getOptionTypeId({
                  ...baseOptionalValue,
                  optionTypeId: baseOptionalValue?.optionTypeId ?? link?.optionTypeId ?? link?.OptionTypeId,
                });
                const rawValue = getOptionValueText(baseOptionalValue) || fallbackValue;
                const isPreferredColorType = preferredColorTypeId > 0 && optionTypeId === preferredColorTypeId;
                const isFallbackColor = isLikelyColorValue(rawValue) && (preferredColorTypeId === 0 || optionTypeId <= 0);
                if (!isPreferredColorType && !isFallbackColor) return;

                const colorValue = cleanColorLabel(rawValue);
                if (colorValue) colorLabels.push(colorValue);
              });

              const productName = normalizeText(product?.productName ?? product?.name ?? "");
              const primaryColor = normalizeText(colorLabels[0] || "");
              let tags = Array.from(
                new Set(colorLabels.map((label) => normalizeTagText(label)).filter(Boolean))
              ).slice(0, 2);
              if (tags.length === 0) {
                tags = Array.from(
                  new Set(
                    optionLinks
                      .map((link) =>
                        cleanColorLabel(
                          link?.optionalValueName ?? link?.optionValueName ?? link?.value ?? link?.Value ?? ""
                        )
                      )
                      .filter((label) => isLikelyColorValue(label))
                      .map((label) => normalizeTagText(label))
                  )
                ).slice(0, 2);
              }
              const description = (
                product?.shortDescription ??
                product?.description ??
                product?.productDescription ??
                "No product description available."
              )
                .toString()
                .trim();
              const displayName = buildDisplayName(productName, primaryColor);
              const displayPrice = salePrice > 0 ? salePrice : originalPrice;

              return {
                id: productId,
                variantId: selectedVariantId,
                categoryId: getProductCategoryId(product),
                providerId: getProductProviderId(product),
                image: resolveImageUrl(primaryImage?.url),
                displayName,
                tags,
                description,
                price: displayPrice,
                originalPrice,
                salePrice,
              };
            } catch (error) {
              productErrorCount += 1;
              if (HOME_DEBUG) {
                console.error("[HOME_PRODUCTS] product build failed", {
                  productId: getNumber(product?.productID ?? product?.id, 0),
                  productName: product?.productName,
                  error: getErrorMeta(error),
                });
              }
              return null;
            }
          })
        );

        if (!mounted) return;
        const finalRows = productRows.filter(Boolean);
        if (HOME_DEBUG) {
          console.log("[HOME_PRODUCTS] done", {
            inputProducts: products.length,
            inputActiveProducts: activeProducts.length,
            renderedProducts: finalRows.length,
            skipInvalidProductId,
            skipNoVariant,
            skipNoPrice,
            fallbackPriceCount,
            legacyVariantFallbackCount,
            productErrorCount,
          });
        }
        setDisplayProducts(finalRows);
      } catch (error) {
        if (!mounted) return;
        console.error("Cannot build home products:", getErrorMeta(error));
        setDisplayProducts([]);
      } finally {
        if (mounted) setLoading(false);
      }
    };

    loadBannerProducts();

    return () => {
      mounted = false;
    };
  }, [products]);

  const filteredProducts = React.useMemo(() => {
    const safeMinM = Math.max(PRICE_MIN_M, Math.min(PRICE_MAX_M, getNumber(priceRange?.[0], PRICE_MIN_M)));
    const safeMaxM = Math.max(safeMinM, Math.min(PRICE_MAX_M, getNumber(priceRange?.[1], PRICE_MAX_M)));
    const minPrice = safeMinM * 1_000_000;
    const maxPrice = safeMaxM * 1_000_000;
    const hasCategoryFilter = selectedCategoryIds.length > 0;
    const hasProviderFilter = selectedProviderIds.length > 0;

    return displayProducts.filter((product) => {
      const priceValue = getNumber(product?.price, 0);
      const categoryId = getNumber(product?.categoryId, 0);
      const providerId = getNumber(product?.providerId, 0);

      const matchesPrice = priceValue >= minPrice && priceValue <= maxPrice;

      const matchesCategory = !hasCategoryFilter || selectedCategoryIds.includes(categoryId);
      const matchesProvider = !hasProviderFilter || selectedProviderIds.includes(providerId);

      return matchesPrice && matchesCategory && matchesProvider;
    });
  }, [displayProducts, priceRange, selectedCategoryIds, selectedProviderIds]);

  const sortedProducts = React.useMemo(() => {
    const rows = [...filteredProducts];

    rows.sort((a, b) => {
      if (sortBy === SORT_BY.PRICE_ASC) {
        return getNumber(a?.price, 0) - getNumber(b?.price, 0);
      }

      if (sortBy === SORT_BY.PRICE_DESC) {
        return getNumber(b?.price, 0) - getNumber(a?.price, 0);
      }

      if (sortBy === SORT_BY.NAME_ASC) {
        return String(a?.displayName || "").localeCompare(String(b?.displayName || ""), "vi-VN", {
          sensitivity: "base",
        });
      }

      if (sortBy === SORT_BY.NAME_DESC) {
        return String(b?.displayName || "").localeCompare(String(a?.displayName || ""), "vi-VN", {
          sensitivity: "base",
        });
      }

      const variantDiff = getNumber(b?.variantId, 0) - getNumber(a?.variantId, 0);
      if (variantDiff !== 0) return variantDiff;
      return getNumber(b?.id, 0) - getNumber(a?.id, 0);
    });

    return rows;
  }, [filteredProducts, sortBy]);

  const handleClearAllFilters = () => {
    setPriceRange([PRICE_MIN_M, PRICE_MAX_M]);
    setSelectedCategoryIds([]);
    setSelectedProviderIds([]);
  };

  return (
    <div className="min-h-screen bg-[radial-gradient(circle_at_top,#f8fbff_0%,#f3f6fb_45%,#eef2f7_100%)]">
      <Header />
      <NotifyMessage
        message={categoriesError}
        type="error"
        dedupeKey={categoriesError ? `categories:${categoriesError}` : "categories:none"}
      />
      <NotifyMessage
        message={providersError}
        type="error"
        dedupeKey={providersError ? `providers:${providersError}` : "providers:none"}
      />

      <section className="duration-500 ease-out bg-white border-b border-gray-200 animate-in fade-in">
        <div className="grid items-center max-w-6xl grid-cols-1 gap-12 px-6 py-20 mx-auto md:grid-cols-2">
          <div>
            <h1 className="mb-6 text-4xl font-extrabold leading-tight text-gray-900 md:text-5xl">
              Bước chân thành thị
              <br />
              <span className="text-blue-600">Phong cách UrbanStep</span>
            </h1>
            <p className="max-w-xl mb-8 text-base text-gray-500 md:text-lg">
              Khám phá những mẫu giày hiện đại, bền bỉ và thoải mái, được thiết kế cho nhịp sống năng động mỗi ngày.
            </p>
            <div className="flex gap-4">
              <Button asChild size="lg" className="bg-blue-600 hover:bg-blue-700">
                <Link to="/browse">Mua ngay</Link>
              </Button>
              <Button asChild size="lg" variant="outline">
                <Link to="/browse">Tìm hiểu thêm</Link>
              </Button>
            </div>
          </div>

          <div className="justify-end hidden md:flex">
            <img
              src={BannerImage}
              alt="UrbanStep Banner"
              className="object-cover w-full h-auto max-w-md bg-gray-50 rounded-xl"
            />
          </div>
        </div>
      </section>

      <section className="relative py-16 md:py-20">
        <div className="absolute w-40 h-40 rounded-full pointer-events-none -left-8 top-12 bg-blue-200/30 blur-3xl" />
        <div className="absolute rounded-full pointer-events-none -right-10 top-20 h-44 w-44 bg-rose-200/20 blur-3xl" />

        <div className="relative mx-auto flex w-full max-w-[1560px] flex-col gap-8 px-4 md:px-6 xl:flex-row xl:items-start xl:pl-0">
          <HomeFilterSidebar
            isDesktopOpen={isDesktopFilterOpen}
            isMobileOpen={isMobileFilterOpen}
            onCloseMobile={() => setIsMobileFilterOpen(false)}
            categories={categories}
            providers={providers}
            categoriesLoading={categoriesLoading}
            providersLoading={providersLoading}
            priceRange={priceRange}
            onChangePriceRange={setPriceRange}
            selectedCategoryIds={selectedCategoryIds}
            selectedProviderIds={selectedProviderIds}
            onChangeCategoryIds={setSelectedCategoryIds}
            onChangeProviderIds={setSelectedProviderIds}
            onClearAll={handleClearAllFilters}
            resultCount={sortedProducts.length}
            minPriceMillion={PRICE_MIN_M}
            maxPriceMillion={PRICE_MAX_M}
          />

          <div className="min-w-0 flex-1 xl:mx-auto xl:max-w-[1180px]">
            <div className="space-y-0">
              <div className="mb-8 flex flex-wrap items-center justify-between gap-3 border-b border-zinc-200 px-1 pb-5">
                <div className="flex items-center gap-2">
                  <button
                    type="button"
                    onClick={() => setIsDesktopFilterOpen((prev) => !prev)}
                    className="hidden items-center gap-2 rounded-full border border-zinc-300 px-4 py-2 text-sm font-semibold text-zinc-800 transition hover:border-zinc-900 md:inline-flex"
                  >
                    {isDesktopFilterOpen ? "An bo loc" : "Hien bo loc"}
                  </button>
                  <button
                    type="button"
                    onClick={() => setIsMobileFilterOpen(true)}
                    className="inline-flex items-center gap-2 rounded-full border border-zinc-300 px-4 py-2 text-sm font-semibold text-zinc-800 transition hover:border-zinc-900 md:hidden"
                  >
                    Bo loc
                  </button>
                </div>

                <div className="flex items-center gap-2">
                  <label htmlFor="home-sort" className="text-sm font-medium text-zinc-700">
                    Sap xep theo
                  </label>
                  <select
                    id="home-sort"
                    value={sortBy}
                    onChange={(event) => setSortBy(event.target.value)}
                    className="h-10 rounded-full border border-zinc-300 bg-white px-4 text-sm font-medium text-zinc-900 outline-none transition focus:border-zinc-900"
                  >
                    <option value={SORT_BY.NEWEST}>Moi nhat</option>
                    <option value={SORT_BY.PRICE_ASC}>Gia thap den cao</option>
                    <option value={SORT_BY.PRICE_DESC}>Gia cao den thap</option>
                    <option value={SORT_BY.NAME_ASC}>Ten A-Z</option>
                    <option value={SORT_BY.NAME_DESC}>Ten Z-A</option>
                  </select>
                </div>
              </div>

              <div className="mb-8 space-y-3 px-1">
                <span className="inline-flex px-3 py-1 text-xs font-semibold tracking-wide text-blue-700 border border-blue-200 rounded-full bg-blue-50">
                </span>
                <h2 className="text-3xl font-bold tracking-tight text-slate-900 md:text-4xl">Hãy thử sản phẩm của chúng tôi</h2>
                <p className="max-w-3xl text-sm leading-6 text-slate-500 md:text-base">
                </p>
              </div>

              {productsLoading || loading ? (
                <div className="rounded-2xl border border-dashed border-slate-300 bg-white/75 py-16 text-center text-sm font-medium text-slate-500 animate-pulse">Đang tải sản phẩm...</div>
              ) : displayProducts.length === 0 ? (
                <div className="rounded-2xl border border-dashed border-slate-300 bg-white/75 py-16 text-center text-sm font-medium text-slate-500">
                  Chưa có sản phẩm để hiển thị
                </div>
              ) : sortedProducts.length === 0 ? (
                <div className="rounded-2xl border border-dashed border-slate-300 bg-white/75 py-16 text-center text-sm font-medium text-slate-500">
                  Không có sản phẩm phù hợp bộ lọc.
                </div>
              ) : (
                <div className="grid min-w-0 grid-cols-1 gap-8 md:grid-cols-2 2xl:grid-cols-3">
                  {sortedProducts.map((product) => (
                    <HomeProductCard key={`${product.id}-${product.variantId}`} product={product} />
                  ))}
                </div>
              )}
            </div>
          </div>
        </div>
      </section>
      <Footer />
    </div>
  );
}
