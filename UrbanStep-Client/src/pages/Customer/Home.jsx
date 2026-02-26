import React, { useEffect, useState } from 'react';
import { Link } from "react-router-dom";
import Header from "../../components/header";
import Footer from "../../components/Footer";
import BannerImage from "../../assets/bannershoe.png";
import customerApi from "../../api/customerApi";
import { useAuth } from "../../Context/AuthProvider";

import useProducts from "../../hooks/useProducts";
import productVariantsApi from "../../api/productVariants";
import { getImagesByVariantId } from "../../api/variantImages";
import variantPricesApi from "../../api/variantPrices";

import ShoppingCartIcon from '@mui/icons-material/ShoppingCart';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';

// IMPORT SHADCN COMPONENTS
import { Button } from "@/components/ui/button";

const API_HOST = "http://localhost:5000/";

export default function BannerPage() {
  const { auth, setAuth } = useAuth();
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

  const getActivePrice = (prices = []) => {
    const now = new Date();
    return prices.find(p => {
      if (p.status !== 1) return false;
      const from = p.validFrom ? new Date(p.validFrom) : new Date('1970-01-01');
      const to = p.validTo ? new Date(p.validTo) : new Date('2099-12-31');
      return now >= from && now <= to;
    });
  };

  const resolveImageUrl = (url) => {
    if (!url) return "";
    return url.startsWith("http") ? url : `${API_HOST}${url}`;
  };

  useEffect(() => {
    const loadBannerProducts = async () => {
      if (!products || products.length === 0) return;
      setLoading(true);
      const result = [];

      for (const product of products) {
        if (result.length >= 10) break;
        const variantRes = await productVariantsApi.getAll(product.productID);
        const activeVariant = variantRes.data?.find(v => v.status === 1);
        if (!activeVariant) continue;

        const images = await getImagesByVariantId(activeVariant.id);
        const primaryImage = [...images].sort((a, b) => a.sortOrder - b.sortOrder)[0];
        if (!primaryImage) continue;

        const priceRes = await variantPricesApi.getAllByVariantId(activeVariant.id);
        const activePrice = getActivePrice(priceRes.data);
        if (!activePrice) continue;

        const finalPrice = Math.max(0, activePrice.price - activePrice.discountPrice);

        result.push({
          id: product.productID,
          name: product.productName,
          image: resolveImageUrl(primaryImage.url),
          price: new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(finalPrice)
        });
      }
      setDisplayProducts(result);
      setLoading(false);
    };
    loadBannerProducts();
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

    const loadCustomerName = async () => {
      try {
        const res = await customerApi.getByUserId(accountId, accessToken);
        const rows = Array.isArray(res?.data) ? res.data : [];
        const row = rows[0];
        const name = (row?.name ?? row?.Name ?? "").trim();
        if (!mounted || !name) return;

        setCustomerName(name);
        setAuth((prev) => {
          if (prev?.user === name && prev?.accountId === accountId) return prev;
          return { ...prev, user: name, accountId };
        });
      } catch (err) {
        console.error("Cannot load customer name:", err);
      }
    };

    loadCustomerName();

    return () => {
      mounted = false;
    };
  }, [auth?.accessToken, auth?.accountId, setAuth]);

  return (
    <div className="min-h-screen bg-gray-50">
      <Header />

      {/* HIỆU ỨNG HERO: Fade in nhẹ nhàng */}
      <section className="duration-500 ease-out bg-white border-b border-gray-200 animate-in fade-in">
        <div className="grid items-center max-w-6xl grid-cols-1 gap-12 px-6 py-20 mx-auto md:grid-cols-2">
          <div>
            {customerName && (
              <p className="mb-4 text-sm font-semibold tracking-wide text-blue-700 uppercase">
                Xin chao, {customerName}
              </p>
            )}
            <h1 className="mb-6 text-4xl font-extrabold leading-tight text-gray-900 md:text-5xl">
              Bước chân thành thị<br />
              <span className="text-blue-600">Phong cách UrbanStep</span>
            </h1>
            <p className="max-w-xl mb-8 text-base text-gray-500 md:text-lg">
              Khám phá những mẫu giày hiện đại, bền bỉ và thoải mái – 
              được thiết kế cho nhịp sống năng động mỗi ngày theo tiêu chuẩn quốc tế.
            </p>
            <div className="flex gap-4">
              <Button size="lg" className="bg-blue-600 hover:bg-blue-700 transition-all duration-200 ease-out active:scale-[0.98]">Mua ngay</Button>
              <Button size="lg" variant="outline" className="transition-all duration-200 ease-out active:scale-[0.98]">Tìm hiểu thêm</Button>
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

      <section className="max-w-6xl px-6 py-20 mx-auto">
        <div className="mb-10">
          <h2 className="text-2xl font-bold tracking-tight text-gray-900">Gợi ý dành cho bạn</h2>
          <p className="mt-2 text-sm text-gray-500">Những sản phẩm nổi bật được UrbanStep chọn lọc</p>
        </div>

        {(productsLoading || loading) ? (
          <div className="py-20 text-sm font-medium text-center text-gray-500 animate-pulse">Đang tải sản phẩm...</div>
        ) : (
          <div className="grid grid-cols-2 gap-6 sm:grid-cols-3 md:grid-cols-4">
            {displayProducts.map(product => (
              /* HIỆU ỨNG CARD: hover:-translate-y-1, shadow-md, duration-200 ease-out */
              <div
                key={product.id}
                className="relative flex flex-col overflow-hidden transition-all duration-200 ease-out bg-white border border-gray-200 group rounded-xl hover:shadow-md hover:border-gray-300 hover:-translate-y-1"
              >
                <div className="relative overflow-hidden bg-gray-50 aspect-square">
                  <button className="absolute z-10 p-2 transition-all duration-200 ease-out bg-white border border-gray-200 rounded-lg shadow-sm opacity-0 top-3 right-3 group-hover:opacity-100 hover:border-gray-300 active:scale-[0.98]">
                    <FavoriteBorderIcon fontSize="small" className="text-gray-400 hover:text-gray-900" />
                  </button>

                  <Link to={`/productdetail?id=${product.id}`} className="block w-full h-full">
                    {/* HIỆU ỨNG ẢNH: Chỉ zoom nhẹ 1.02 */}
                    <img
                      src={product.image}
                      alt={product.name}
                      className="object-cover w-full h-full mix-blend-multiply transition-transform duration-200 ease-out group-hover:scale-[1.02]"
                      onError={(e) => { e.target.src = "https://via.placeholder.com/400x400?text=No+Image"; }}
                    />
                  </Link>
                </div>

                <div className="flex flex-col flex-1 p-5">
                  <Link
                    to={`/productdetail?id=${product.id}`}
                    className="block text-sm font-medium text-gray-900 truncate transition-colors duration-200 hover:text-blue-600"
                  >
                    {product.name}
                  </Link>
                  <p className="mt-1 text-sm font-semibold text-gray-900">{product.price}</p>
                  
                  <Button variant="outline" className="w-full mt-auto mt-4 flex gap-2 transition-all duration-200 ease-out active:scale-[0.98]">
                    <ShoppingCartIcon fontSize="small" /> Thêm vào giỏ hàng
                  </Button>
                </div>
              </div>
            ))}
          </div>
        )}
      </section>

      <Footer />
    </div>
  );
}