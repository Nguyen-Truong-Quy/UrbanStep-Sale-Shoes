import React, { useEffect, useState } from 'react';
import { Link } from "react-router-dom";
import Header from "../../components/header";
import Footer from "../../components/Footer";
import BannerImage from "../../assets/bannershoe.png";

import useProducts from "../../hooks/useProducts";

import productVariantsApi from "../../api/productVariants";
import { getImagesByVariantId } from "../../api/variantImages";
import variantPricesApi from "../../api/variantPrices";

import ShoppingCartIcon from '@mui/icons-material/ShoppingCart';
import FavoriteBorderIcon from '@mui/icons-material/FavoriteBorder';

const API_HOST = "http://localhost:5000/";

export default function BannerPage() {
  const { products, loading: productsLoading } = useProducts();

  const [displayProducts, setDisplayProducts] = useState([]);
  const [loading, setLoading] = useState(true);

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
        const primaryImage = [...images]
          .sort((a, b) => a.sortOrder - b.sortOrder)[0];
        if (!primaryImage) continue;

        const priceRes = await variantPricesApi.getAllByVariantId(activeVariant.id);
        const activePrice = getActivePrice(priceRes.data);
        if (!activePrice) continue;

        const finalPrice = Math.max(
          0,
          activePrice.price - activePrice.discountPrice
        );

        result.push({
          id: product.productID,
          name: product.productName,
          image: resolveImageUrl(primaryImage.url),
          price: new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
          }).format(finalPrice)
        });
      }

      setDisplayProducts(result);
      setLoading(false);
    };

    loadBannerProducts();
  }, [products]);

  return (
    <div className="min-h-screen bg-gray-50">
      <Header />

      <section className="relative overflow-hidden bg-gradient-to-r from-blue-50 to-indigo-100">
        <div className="relative max-w-7xl mx-auto px-6 py-16 grid grid-cols-1 md:grid-cols-2 gap-12 items-center">

          <div>
            <h1 className="text-4xl md:text-5xl font-extrabold text-gray-900 leading-tight mb-6">
              Bước chân thành thị<br />
              <span className="text-blue-600">Phong cách UrbanStep</span>
            </h1>

            <p className="text-lg text-gray-600 mb-8 max-w-xl">
              Khám phá những mẫu giày hiện đại, bền bỉ và thoải mái –
              được thiết kế cho nhịp sống năng động mỗi ngày.
            </p>
          </div>

          <div className="hidden md:flex justify-center">
            <img
              src={BannerImage}
              alt="UrbanStep Banner"
              className="w-full max-w-md h-auto rounded-2xl shadow-xl"
            />
          </div>

        </div>
      </section>


      <section className="max-w-7xl mx-auto px-6 py-16">
        <div className="mb-10">
          <h2 className="text-2xl md:text-3xl font-bold text-gray-900">
            Gợi ý dành cho bạn
          </h2>
          <p className="text-gray-500 mt-1">
            Những sản phẩm nổi bật được UrbanStep chọn lọc
          </p>
        </div>

        {(productsLoading || loading) ? (
          <div className="text-center text-gray-400 py-20">
            Đang tải sản phẩm...
          </div>
        ) : (
          <div className="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 lg:grid-cols-5 gap-6">
            {displayProducts.map(product => (
              <div
                key={product.id}
                className="group bg-white rounded-xl border border-gray-200 shadow-sm hover:shadow-md transition overflow-hidden relative"
              >

                <div className="aspect-square bg-gray-100 overflow-hidden relative">
                  <button
                    className="absolute top-3 right-3 z-10 p-2 rounded-full bg-white shadow-md
                               opacity-0 group-hover:opacity-100 transition"
                    title="Theo dõi sản phẩm"
                  >
                    <FavoriteBorderIcon fontSize="small" className="text-red-500" />
                  </button>

                  <Link
                    to={`/productdetail?id=${product.id}`}
                    className="block w-full h-full"
                  >
                    <img
                      src={product.image}
                      alt={product.name}
                      className="w-full h-full object-cover hover:scale-105 transition-transform duration-300"
                      onError={(e) => {
                        e.target.src = "https://via.placeholder.com/400x400?text=No+Image";
                      }}
                    />
                  </Link>
                </div>

                {/* INFO */}
                <div className="p-4">
                  <Link
                    to={`/productdetail?id=${product.id}`}
                    className="block text-sm font-semibold text-gray-800 truncate hover:text-blue-600 transition"
                  >
                    {product.name}
                  </Link>

                  <p className="text-blue-600 font-bold mt-1">
                    {product.price}
                  </p>

                  <button className="mt-3 w-full bg-blue-600 hover:bg-blue-700 text-white text-sm py-2 rounded-lg transition
                                     flex items-center justify-center gap-2">
                    <ShoppingCartIcon fontSize="small" />
                    Thêm vào giỏ
                  </button>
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
