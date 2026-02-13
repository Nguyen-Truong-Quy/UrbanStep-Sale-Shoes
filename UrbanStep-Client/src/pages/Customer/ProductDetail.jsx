import React, { useEffect, useState } from "react";
import { useSearchParams } from "react-router-dom";

import Header from "../../components/header";
import Footer from "../../components/Footer";

import useProducts from "../../hooks/useProducts";

// APIs
import productVariantsApi from "../../api/productVariants";
import { getImagesByVariantId } from "../../api/variantImages";
import variantPricesApi from "../../api/variantPrices";

// Icons
import FavoriteBorderIcon from "@mui/icons-material/FavoriteBorder";
import ShoppingCartIcon from "@mui/icons-material/ShoppingCart";
import InventoryIcon from "@mui/icons-material/Inventory";

// 🔥 IMPORTANT — same as Admin page
const API_HOST = "http://localhost:5000/";

export default function CustomerProductDetail() {
  const [searchParams] = useSearchParams();
  const productId = Number(searchParams.get("id"));

  const { products } = useProducts();

  const [product, setProduct] = useState(null);
  const [variants, setVariants] = useState([]);
  const [activeVariant, setActiveVariant] = useState(null);

  const [images, setImages] = useState([]);
  const [activeImage, setActiveImage] = useState(null);

  const [price, setPrice] = useState(null);
  const [loading, setLoading] = useState(true);

  // ---------- Helpers ----------
  const resolveImageUrl = (url) => {
    if (!url) return "";
    return url.startsWith("http") ? url : `${API_HOST}${url}`;
  };

  const getActivePrice = (prices = []) => {
    const now = new Date();
    return prices.find((p) => {
      if (p.status !== 1) return false;
      const from = p.validFrom ? new Date(p.validFrom) : new Date("1970-01-01");
      const to = p.validTo ? new Date(p.validTo) : new Date("2099-12-31");
      return now >= from && now <= to;
    });
  };

  // ---------- Load product ----------
  useEffect(() => {
    if (!products || products.length === 0) return;

    const found = products.find((p) => p.productID === productId);
    setProduct(found || null);
  }, [products, productId]);

  // ---------- Load variants ----------
  useEffect(() => {
    if (!productId) return;

    const loadVariants = async () => {
      const res = await productVariantsApi.getAll(productId);
      const activeVariants = res.data?.filter((v) => v.status === 1) || [];

      setVariants(activeVariants);
      setActiveVariant(activeVariants[0] || null);
    };

    loadVariants();
  }, [productId]);

  // ---------- Load images + price when variant changes ----------
  useEffect(() => {
    if (!activeVariant) return;

    const loadVariantData = async () => {
      setLoading(true);

      // Images
      const imgs = await getImagesByVariantId(activeVariant.id);
      const sortedImgs = [...imgs].sort((a, b) => a.sortOrder - b.sortOrder);

      setImages(sortedImgs);
      setActiveImage(sortedImgs[0] || null);

      // Prices
      const priceRes = await variantPricesApi.getAllByVariantId(
        activeVariant.id
      );
      const activePrice = getActivePrice(priceRes.data);

      setPrice(activePrice || null);
      setLoading(false);
    };

    loadVariantData();
  }, [activeVariant]);

  if (!product) {
    return (
      <div className="min-h-screen bg-gray-50">
        <Header />
        <div className="max-w-4xl mx-auto px-6 py-20 text-center text-gray-500">
          Không tìm thấy sản phẩm.
        </div>
        <Footer />
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <Header />

      <div className="max-w-7xl mx-auto px-6 py-16">
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-12">
          
          <div>
            <div className="relative bg-white rounded-xl border border-gray-200 overflow-hidden">
              <button
                className="absolute top-4 right-4 z-10 p-2 rounded-full bg-white shadow-md"
                title="Theo dõi sản phẩm"
              >
                <FavoriteBorderIcon className="text-red-500" />
              </button>

              {activeImage ? (
                <img
                  src={resolveImageUrl(activeImage.url)}
                  alt={product.productName}
                  className="w-full h-[420px] object-cover"
                  onError={(e) =>
                    (e.target.src =
                      "https://via.placeholder.com/600x600?text=Image+Error")
                  }
                />
              ) : (
                <div className="h-[420px] flex items-center justify-center text-gray-400">
                  Không có ảnh
                </div>
              )}
            </div>

            <div className="flex gap-3 mt-4">
              {images.map((img) => (
                <button
                  key={img.id}
                  onClick={() => setActiveImage(img)}
                  className={`w-20 h-20 border rounded-lg overflow-hidden ${
                    activeImage?.id === img.id
                      ? "border-blue-600"
                      : "border-gray-200"
                  }`}
                >
                  <img
                    src={resolveImageUrl(img.url)}
                    alt=""
                    className="w-full h-full object-cover"
                    onError={(e) =>
                      (e.target.src =
                        "https://via.placeholder.com/100x100?text=Error")
                    }
                  />
                </button>
              ))}
            </div>
          </div>

          <div>
            <h1 className="text-3xl font-bold text-gray-900 mb-3">
              {product.productName}
            </h1>

            <p className="text-gray-500 mb-6">
              {product.shortDescription || "Không có mô tả"}
            </p>

            <div className="mb-6">
              {price ? (
                <div className="text-3xl font-extrabold text-blue-600">
                  {new Intl.NumberFormat("vi-VN", {
                    style: "currency",
                    currency: "VND",
                  }).format(
                    Math.max(0, price.price - price.discountPrice)
                  )}
                </div>
              ) : (
                <div className="text-gray-400 italic">Liên hệ</div>
              )}
            </div>

            <div className="mb-6">
              <h3 className="font-semibold mb-2">Chọn phiên bản</h3>
              <div className="flex flex-wrap gap-2">
                {variants.map((v) => (
                  <button
                    key={v.id}
                    onClick={() => setActiveVariant(v)}
                    className={`px-4 py-2 rounded-lg border text-sm font-medium transition ${
                      activeVariant?.id === v.id
                        ? "border-blue-600 bg-blue-50 text-blue-700"
                        : "border-gray-300 hover:border-blue-400"
                    }`}
                  >
                    {v.variantName}
                  </button>
                ))}
              </div>
            </div>

            <div className="flex items-center gap-2 mb-6 text-gray-600">
              <InventoryIcon fontSize="small" />
              <span>
                Tồn kho:{" "}
                <strong>
                  {activeVariant ? activeVariant.quantity : 0}
                </strong>
              </span>
            </div>

            {/* Actions */}
            <div className="flex gap-4">
              <button className="flex-1 bg-blue-600 hover:bg-blue-700 text-white font-semibold py-3 rounded-lg flex items-center justify-center gap-2">
                <ShoppingCartIcon />
                Thêm vào giỏ
              </button>

              <button className="px-6 border border-red-500 text-red-500 hover:bg-red-50 rounded-lg">
                ❤️ Theo dõi
              </button>
            </div>
          </div>
        </div>
      </div>

      <Footer />
    </div>
  );
}
