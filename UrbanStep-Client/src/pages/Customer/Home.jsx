import React, { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import axios from "axios";
import Header from "../../components/header";
import Footer from "../../components/Footer";
import BannerImage from "../../assets/bannershoe.png";

import useProducts from "../../hooks/useProducts";
import productVariantsApi from "../../api/productVariants";
import { getImagesByVariantId } from "../../api/variantImages";
import variantPricesApi from "../../api/variantPrices";
import HomeProductCard from "../../components/HomeProductCard";

import { Button } from "@/components/ui/button";

const API_HOST = "http://localhost:5000";
const API_BASE = `${API_HOST}/api`;
const HOME_DEBUG = import.meta.env.DEV;

const getNumber = (value, fallback = 0) => {
  const parsed = Number(value);
  return Number.isFinite(parsed) ? parsed : fallback;
};

const getVariantId = (row) => getNumber(row?.id ?? row?.variantId ?? row?.variantID, 0);
const getVariantStatus = (row) => getNumber(row?.status, 0);
const getVariantName = (row) => (row?.variantName ?? row?.name ?? "").trim();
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
  normalizeText(value).replace(/^(size|mau|màu|color)\s*[:\-]?\s*/i, "");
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
  return unwrapRows(prices).find((row) => {
    if (getNumber(row?.status) !== 1) return false;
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

export default function BannerPage() {
  const { products, loading: productsLoading } = useProducts();
  const [displayProducts, setDisplayProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [customerName, setCustomerName] = useState("");

  const getAccountIdFromToken = (token) => {
    if (!token) return 0;

    try {
      const payloadPart = token.split(".")[1];
      if (!payloadPart) return 0;

      const base64 = payloadPart.replace(/-/g, "+").replace(/_/g, "/");
      const padded = base64 + "=".repeat((4 - (base64.length % 4)) % 4);
      const payload = JSON.parse(atob(padded));

      const rawAccountId =
        payload?.AccountId ??
        payload?.accountId ??
        payload?.sub ??
        payload?.nameid ??
        payload?.["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"];

      const parsed = Number(rawAccountId);
      return Number.isFinite(parsed) && parsed > 0 ? parsed : 0;
    } catch {
      return 0;
    }
  };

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
        const optionalValueMap = new Map();
        let skipInvalidProductId = 0;
        let skipNoVariant = 0;
        let skipNoPrice = 0;
        let fallbackPriceCount = 0;
        let productErrorCount = 0;

        if (HOME_DEBUG) {
          console.log("[HOME_PRODUCTS] start", {
            productsCount: products.length,
            productSample: products[0] || null,
          });
        }

        try {
          const optionalValuesRes = await axios.get(`${API_BASE}/optional-values`);
          unwrapRows(optionalValuesRes?.data).forEach((row) => {
            const id = getNumber(row?.id ?? row?.Id ?? row?.optionalValueId ?? row?.OptionalValueId, 0);
            if (id > 0) optionalValueMap.set(id, row);
          });
          if (HOME_DEBUG) {
            console.log("[HOME_PRODUCTS] optional-values loaded", {
              count: optionalValueMap.size,
            });
          }
        } catch (error) {
          if (HOME_DEBUG) {
            console.warn("[HOME_PRODUCTS] optional-values failed, continue without option labels", getErrorMeta(error));
          }
        }

        const productRows = await Promise.all(
          products.map(async (product) => {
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
              const activeVariant = variantRows.find((row) => getVariantStatus(row) === 1);
              if (!activeVariant) {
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

              const variantId = getVariantId(activeVariant);
              if (variantId <= 0) return null;

              const [images, priceRes, optionLinkRes] = await Promise.all([
                getImagesByVariantId(variantId),
                variantPricesApi.getAllByVariantId(variantId),
                axios
                  .get(`${API_BASE}/variant-option-values/by-variant/${variantId}`)
                  .catch(() => ({ data: [] })),
              ]);

              const sortedImages = [...unwrapRows(images)].sort(
                (a, b) => getNumber(a?.sortOrder) - getNumber(b?.sortOrder)
              );
              const primaryImage = sortedImages[0];

              const activePrice = getActivePrice(priceRes?.data || []);
              const chosenPrice = activePrice || getLatestPrice(priceRes?.data || []);
              if (!chosenPrice) {
                skipNoPrice += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] skip no price", {
                    productId,
                    variantId,
                    pricePayload: priceRes?.data,
                  });
                }
                return null;
              }
              if (!activePrice) {
                fallbackPriceCount += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] no active price, fallback to latest", {
                    productId,
                    variantId,
                    chosenPriceId: chosenPrice?.id,
                    validFrom: chosenPrice?.validFrom,
                    validTo: chosenPrice?.validTo,
                  });
                }
              }

              const originalPrice = getNumber(chosenPrice?.price, 0);
              const discountAmount = getNumber(chosenPrice?.discountPrice, 0);
              const salePrice = Math.max(0, originalPrice - discountAmount);

              const seenOptionValueIds = new Set();
              const optionLabels = [];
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
                const optionLabel = buildOptionLabel({
                  ...baseOptionalValue,
                  value: getOptionValueText(baseOptionalValue) || fallbackValue,
                });

                if (optionLabel) optionLabels.push(optionLabel);
              });

              const displayName = [
                (product?.productName ?? product?.name ?? "").trim(),
                getVariantName(activeVariant),
                ...optionLabels,
              ]
                .filter(Boolean)
                .join(" ")
                .replace(/\s+/g, " ")
                .trim();

              return {
                id: productId,
                variantId,
                image: resolveImageUrl(primaryImage?.url),
                displayName: displayName || (product?.productName ?? "San pham"),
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
        const finalRows = productRows.filter(Boolean).slice(0, 10);
        if (HOME_DEBUG) {
          console.log("[HOME_PRODUCTS] done", {
            inputProducts: products.length,
            renderedProducts: finalRows.length,
            skipInvalidProductId,
            skipNoVariant,
            skipNoPrice,
            fallbackPriceCount,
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

  useEffect(() => {
    const accessToken = auth?.accessToken;
    if (!accessToken) {
      setCustomerName("");
      return;
    }

    const accountIdFromAuth = Number(auth?.accountId) || 0;
    const accountId = accountIdFromAuth > 0 ? accountIdFromAuth : getAccountIdFromToken(accessToken);
    if (accountId <= 0) return;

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
        const optionalValueMap = new Map();
        const colorTypeScore = new Map();
        let skipInvalidProductId = 0;
        let skipNoVariant = 0;
        let skipNoPrice = 0;
        let fallbackPriceCount = 0;
        let productErrorCount = 0;

        if (HOME_DEBUG) {
          console.log("[HOME_PRODUCTS] start", {
            productsCount: products.length,
            productSample: products[0] || null,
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
          products.map(async (product) => {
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
              const activeVariant = variantRows.find((row) => getVariantStatus(row) === 1);
              if (!activeVariant) {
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

              const variantId = getVariantId(activeVariant);
              if (variantId <= 0) return null;

              const [images, priceRes, optionLinkRes] = await Promise.all([
                getImagesByVariantId(variantId),
                variantPricesApi.getAllByVariantId(variantId),
                axios
                  .get(`${API_BASE}/variant-option-values/by-variant/${variantId}`)
                  .catch(() => ({ data: [] })),
              ]);

              const sortedImages = [...unwrapRows(images)].sort(
                (a, b) => getNumber(a?.sortOrder) - getNumber(b?.sortOrder)
              );
              const primaryImage = sortedImages[0];

              const activePrice = getActivePrice(priceRes?.data || []);
              const chosenPrice = activePrice || getLatestPrice(priceRes?.data || []);
              if (!chosenPrice) {
                skipNoPrice += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] skip no price", {
                    productId,
                    variantId,
                    pricePayload: priceRes?.data,
                  });
                }
                return null;
              }
              if (!activePrice) {
                fallbackPriceCount += 1;
                if (HOME_DEBUG) {
                  console.warn("[HOME_PRODUCTS] no active price, fallback to latest", {
                    productId,
                    variantId,
                    chosenPriceId: chosenPrice?.id,
                    validFrom: chosenPrice?.validFrom,
                    validTo: chosenPrice?.validTo,
                  });
                }
              }

              const originalPrice = getNumber(chosenPrice?.price, 0);
              const discountAmount = getNumber(chosenPrice?.discountPrice, 0);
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
                variantId,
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
        const finalRows = productRows.filter(Boolean).slice(0, 10);
        if (HOME_DEBUG) {
          console.log("[HOME_PRODUCTS] done", {
            inputProducts: products.length,
            renderedProducts: finalRows.length,
            skipInvalidProductId,
            skipNoVariant,
            skipNoPrice,
            fallbackPriceCount,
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

  return (
    <div className="min-h-screen bg-[radial-gradient(circle_at_top,#f8fbff_0%,#f3f6fb_45%,#eef2f7_100%)]">
      <Header />

      <section className="duration-500 ease-out bg-white border-b border-gray-200 animate-in fade-in">
        <div className="grid items-center max-w-6xl grid-cols-1 gap-12 px-6 py-20 mx-auto md:grid-cols-2">
          <div>
            {customerName && (
              <p className="mb-4 text-sm font-semibold tracking-wide text-blue-700 uppercase">
                Xin chao, {customerName}
              </p>
            )}
            <h1 className="mb-6 text-4xl font-extrabold leading-tight text-gray-900 md:text-5xl">
              Buoc chan thanh thi
              <br />
              <span className="text-blue-600">Phong cach UrbanStep</span>
            </h1>
            <p className="max-w-xl mb-8 text-base text-gray-500 md:text-lg">
              Kham pha nhung mau giay hien dai, ben bi va thoai mai, duoc thiet ke cho nhip song nang dong moi ngay.
            </p>
            <div className="flex gap-4">
              <Button asChild size="lg" className="bg-blue-600 hover:bg-blue-700">
                <Link to="/browse">Mua ngay</Link>
              </Button>
              <Button asChild size="lg" variant="outline">
                <Link to="/browse">Tim hieu them</Link>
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

      <section className="relative mx-auto max-w-6xl px-6 py-16 md:py-20">
        <div className="pointer-events-none absolute -left-8 top-12 h-40 w-40 rounded-full bg-blue-200/30 blur-3xl" />
        <div className="pointer-events-none absolute -right-10 top-20 h-44 w-44 rounded-full bg-rose-200/20 blur-3xl" />

        <div className="relative rounded-3xl border border-white/70 bg-white/70 p-8 shadow-xl shadow-slate-200/40 backdrop-blur-sm">
          <div className="mb-8 space-y-3">
            <span className="inline-flex rounded-full border border-blue-200 bg-blue-50 px-3 py-1 text-xs font-semibold tracking-wide text-blue-700">
              Curated Selection
            </span>
            <h2 className="text-3xl font-bold tracking-tight text-slate-900 md:text-4xl">Goi y danh cho ban</h2>
            <p className="max-w-3xl text-sm leading-6 text-slate-500 md:text-base">
              Ten hien thi theo dang Product + Variant + Option value, kem gia goc va gia giam.
            </p>
          </div>

          {productsLoading || loading ? (
            <div className="py-16 text-sm font-medium text-center text-slate-500 animate-pulse">Dang tai san pham...</div>
          ) : displayProducts.length === 0 ? (
            <div className="rounded-2xl border border-dashed border-slate-300 bg-slate-50/80 py-16 text-sm font-medium text-center text-slate-500">
              Chua co san pham de hien thi.
            </div>
          ) : (
            <div className="grid grid-cols-1 gap-8 md:grid-cols-2 xl:grid-cols-3">
              {displayProducts.map((product) => (
                <HomeProductCard key={`${product.id}-${product.variantId}`} product={product} />
              ))}
            </div>
          )}
        </div>
      </section>

      <section className="mx-auto max-w-6xl px-6 pb-20">
        <div className="rounded-3xl border border-slate-200 bg-white p-8 shadow-sm">
          <div className="grid gap-8 md:grid-cols-3">
            {[
              { title: "Spacing 4px", desc: "Card va section dung token 24/32/48 de bo cuc thoang va dong nhat." },
              { title: "Subtle Motion", desc: "Duration 200ms, ease-out, image zoom 1.02 va hover shadow nhe." },
              { title: "Clear Hierarchy", desc: "Tieu de, gia goc, gia sale, CTA duoc tach cap ro rang de de quet mat." },
            ].map((item) => (
              <div key={item.title} className="rounded-2xl border border-slate-200 bg-slate-50/70 p-6">
                <h3 className="text-lg font-semibold text-slate-900">{item.title}</h3>
                <p className="mt-2 text-sm leading-6 text-slate-600">{item.desc}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      <Footer />
    </div>
  );
}
