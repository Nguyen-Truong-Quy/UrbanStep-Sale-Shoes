import React from "react";
import Header from "../../../components/home/header";
import Footer from "../../../components/home/Footer";
import { motion, AnimatePresence } from "framer-motion"; 
import NotifyMessage from "../../../components/notification/NotifyMessage";
import { reviewApi } from "../../../api/Review/reviews";

// IMPORT SHADCN COMPONENTS
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";

// Icon Imports
import ArrowBackIosNewIcon from "@mui/icons-material/ArrowBackIosNew";
import FavoriteBorderIcon from "@mui/icons-material/FavoriteBorder";
import ShoppingCartCheckoutIcon from "@mui/icons-material/ShoppingCartCheckout";
import Inventory2Icon from "@mui/icons-material/Inventory2";
import LocalShippingIcon from "@mui/icons-material/LocalShipping";
import VerifiedIcon from "@mui/icons-material/Verified";
import AutorenewIcon from "@mui/icons-material/Autorenew";
import CategoryIcon from "@mui/icons-material/Category";
import StorefrontIcon from "@mui/icons-material/Storefront";
import TuneIcon from "@mui/icons-material/Tune";
import ShoppingBagIcon from "@mui/icons-material/ShoppingBag";

// Import Custom Hook
import useProductDetailLogic, { money, getNumber, getVariantId, getVariantQuantity } from "../../../hooks/useProductDetail";

const Motion_div = motion.div;
const PRODUCT_IMAGE_PLACEHOLDER = "https://via.placeholder.com/900x900?text=No+Image";

const MIN_QTY = 1;
const MAX_QTY = 3;

// ANIMATION CHUẨN (150-200ms, ease-out)
const staggerContainer = {
  hidden: { opacity: 0 },
  show: { opacity: 1, transition: { staggerChildren: 0.1 } }
};

const slideUpItem = {
  hidden: { opacity: 0, y: 15 },
  show: { opacity: 1, y: 0, transition: { duration: 0.25, ease: "easeOut" } }
};

export default function CustomerProductDetail() {
  const {
    navigate, productsLoading, product, productName, shortDescription,
    categoryName, providerName, variants, activeVariant, activeVariantName,
    variantStock, optionGroups, selectedByGroup, activeVariantOptionValueIds,
    finalPrice, oldPrice, savingsAmount, hasRankDiscount, rankMeta,
    images, activeImage, quantity, screenError, notice, canBuy,
    setNotice, setScreenError,setActiveVariant, setActiveImage, handleSelectOption, updateQty,
    handleAddToCart, handleBuyNow, resolveImageUrl
  } = useProductDetailLogic(); 
  const [reviews, setReviews] = React.useState([]);

  const getImageRawUrl = (img) => img?.url ?? img?.Url ?? "";
  const getImageId = (img) => getNumber(img?.id ?? img?.Id, 0);
  const activeImageUrl = resolveImageUrl(getImageRawUrl(activeImage));
  const activeImageId = getImageId(activeImage);

  React.useEffect(() => {
    let isMounted = true;
    const currentProductId = Number(product?.productID ?? product?.ProductID ?? 0);
    if (currentProductId <= 0) {
      setReviews([]);
      return;
    }

    const fetchReviews = async () => {
      try {
        const res = await reviewApi.getByProduct(currentProductId);
        if (!isMounted) return;
        setReviews(Array.isArray(res?.data) ? res.data : []);
      } catch {
        if (!isMounted) return;
        setReviews([]);
      }
    };

    fetchReviews();
    return () => {
      isMounted = false;
    };
  }, [product?.productID, product?.ProductID]);

  if (productsLoading) return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50">
      <div className="flex flex-col items-center gap-4 text-gray-400">
        <svg className="w-8 h-8 text-blue-600 animate-spin" fill="none" viewBox="0 0 24 24">
          <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
          <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
        </svg>
        <span className="text-sm font-medium">Đang tải sản phẩm...</span>
      </div>
    </div>
  );
  
  if (!product) return <div className="flex min-h-screen items-center justify-center text-gray-500 bg-gray-50">Không tìm thấy sản phẩm.</div>;

  return (
    <div className="min-h-screen text-gray-900 bg-gray-50">
      <Header />
      <NotifyMessage
        message={notice}
        type="success"
        onShown={() => setNotice("")}
        dedupeKey={`notice:${notice}`}
      />
      <NotifyMessage
        message={screenError}
        type="error"
        onShown={() => setScreenError("")}
        dedupeKey={`screen-error:${screenError}`}
      />

      <motion.main 
        variants={staggerContainer}
        initial="hidden"
        animate="show"
        className="w-full px-6 py-10 mx-auto max-w-7xl"
      >
        <motion.nav variants={slideUpItem} className="flex items-center gap-2 mb-8 text-sm font-medium text-gray-500">
          <Button variant="ghost" size="sm" onClick={() => navigate(-1)} className="-ml-3 text-gray-500 transition-all duration-200 ease-out hover:text-gray-900 active:scale-[0.98]">
            <ArrowBackIosNewIcon sx={{ fontSize: 14 }} className="mr-1" /> Quay lại
          </Button>
          <span>/</span>
          <span className="text-gray-900">{productName}</span>
        </motion.nav>

        <div className="grid grid-cols-1 gap-8 lg:grid-cols-12">
          
          <motion.section variants={slideUpItem} className="space-y-4 lg:col-span-4">
            <div className="overflow-hidden bg-white border border-gray-200 shadow-sm rounded-xl">
              <div className="relative flex items-center justify-center p-6 aspect-square bg-gray-50 group">
                <Button variant="outline" size="icon" className="absolute z-10 text-gray-500 transition-all duration-200 ease-out bg-white border-gray-200 shadow-sm right-4 top-4 rounded-xl hover:border-red-200 hover:bg-red-50 hover:text-red-500 active:scale-[0.98]">
                  <FavoriteBorderIcon fontSize="small" />
                </Button>
                
                <AnimatePresence mode="wait">
                  {activeImage ? (
                    <motion.img 
                      key={activeImageUrl || `img-${activeImageId || "unknown"}`}
                      initial={{ opacity: 0, scale: 0.96 }}
                      animate={{ opacity: 1, scale: 1 }}
                      exit={{ opacity: 0, scale: 1.02 }}
                      transition={{ duration: 0.2, ease: "easeOut" }}
                      src={activeImageUrl} 
                      alt={productName} 
                      className="object-contain w-full h-full mix-blend-multiply" 
                      onError={(e) => { e.currentTarget.src = "https://via.placeholder.com/900x900?text=Image+Error"; }} 
                    />
                  ) : (
                    <motion.img
                      key="empty"
                      initial={{ opacity: 0, scale: 0.96 }}
                      animate={{ opacity: 1, scale: 1 }}
                      transition={{ duration: 0.2, ease: "easeOut" }}
                      src={PRODUCT_IMAGE_PLACEHOLDER}
                      alt={`${productName} placeholder`}
                      className="object-contain w-full h-full mix-blend-multiply"
                    />
                  )}
                </AnimatePresence>
              </div>
              
              <div className="flex gap-3 p-6 overflow-x-auto bg-white border-t border-gray-100 custom-scrollbar">
                {images.length === 0 && <span className="text-sm text-gray-400">Không có ảnh phụ</span>}
                {images.map((img, idx) => {
                  const thumbUrl = resolveImageUrl(getImageRawUrl(img));
                  const thumbId = getImageId(img);
                  const isActive = activeImageUrl
                    ? thumbUrl === activeImageUrl
                    : activeImageId > 0 && thumbId === activeImageId;
                  return (
                    <button 
                      key={`${thumbId}-${thumbUrl || "no-url"}-${idx}`} 
                      onClick={() => setActiveImage(img)} 
                      className={`shrink-0 h-20 w-20 overflow-hidden rounded-lg border bg-gray-50 transition-all duration-200 ease-out active:scale-[0.95] ${isActive ? "border-blue-600 ring-1 ring-blue-600 shadow-sm" : "border-gray-200 hover:-translate-y-1 hover:border-gray-300 hover:shadow-sm"}`}
                    >
                      <img src={thumbUrl} alt={productName} className="object-cover w-full h-full mix-blend-multiply" onError={(e) => { e.currentTarget.src = "https://via.placeholder.com/120x120?text=Error"; }} />
                    </button>
                  );
                })}
              </div>
            </div>
          </motion.section>

          <motion.section variants={slideUpItem} className="space-y-6 lg:col-span-5">
            <div className="p-6 transition-all duration-200 bg-white border border-gray-200 shadow-sm rounded-xl hover:shadow-md">
              <h1 className="text-2xl font-bold leading-tight text-gray-900">{productName}</h1>
              <p className="mt-2 text-sm leading-relaxed text-gray-500">{shortDescription}</p>

              <div className="grid grid-cols-2 gap-4 mt-6">
                <div className="p-3 transition-colors duration-200 border border-gray-100 rounded-lg bg-gray-50 hover:bg-gray-100">
                  <p className="flex items-center gap-1 text-xs font-semibold tracking-wide text-gray-500 uppercase"><CategoryIcon fontSize="small" /> Danh mục</p>
                  <p className="mt-1 font-semibold text-gray-900">{categoryName}</p>
                </div>
                <div className="p-3 transition-colors duration-200 border border-gray-100 rounded-lg bg-gray-50 hover:bg-gray-100">
                  <p className="flex items-center gap-1 text-xs font-semibold tracking-wide text-gray-500 uppercase"><StorefrontIcon fontSize="small" /> Nhà cung cấp</p>
                  <p className="mt-1 font-semibold text-gray-900">{providerName}</p>
                </div>
              </div>
            </div>

            <div className="p-6 transition-all duration-200 bg-white border border-gray-200 shadow-sm rounded-xl hover:shadow-md">
              <div className="flex items-center justify-between gap-2 mb-4">
                <h2 className="text-base font-semibold text-gray-900">Chọn phân loại</h2>
                <Badge variant="secondary" className="text-gray-600 bg-gray-100 pointer-events-none">{variants.length} mẫu</Badge>
              </div>

              {variants.length === 0 ? (
                <p className="text-sm text-gray-500">Sản phẩm chưa có phân loại đang hoạt động.</p>
              ) : (
                <div className="grid grid-cols-2 gap-3 xl:grid-cols-3">
                  {variants.map((v) => {
                    const vid = getVariantId(v);
                    const stock = getVariantQuantity(v);
                    const outOfStock = stock <= 0;
                    const isActive = getVariantId(activeVariant) === vid;
                    return (
                      <button 
                        key={vid} 
                        onClick={() => setActiveVariant(v)} 
                        className={`group rounded-lg border p-3 text-left transition-all duration-200 ease-out active:scale-[0.98] ${isActive ? "border-blue-600 bg-blue-50 ring-1 ring-blue-600" : outOfStock ? "border-gray-200 bg-gray-50 opacity-60" : "border-gray-200 bg-white hover:-translate-y-0.5 hover:border-gray-300 hover:shadow-sm"}`}
                      >
                        <div className="flex items-center gap-2">
                          <span className={`h-2 w-2 shrink-0 rounded-full transition-colors duration-200 ${isActive ? "bg-blue-600" : outOfStock ? "bg-red-500" : "bg-green-500"}`} />
                          <p className={`truncate text-sm font-semibold transition-colors duration-200 ${isActive ? "text-blue-900" : "text-gray-900"}`}>{v?.variantName || `Biến thể #${vid}`}</p>
                        </div>
                        <p className={`mt-1 text-xs font-medium transition-colors duration-200 ${outOfStock ? "text-red-600" : "text-gray-500"}`}>{outOfStock ? "Hết hàng" : `Kho: ${stock}`}</p>
                      </button>
                    );
                  })}
                </div>
              )}
            </div>

            <div className="p-6 transition-all duration-200 bg-white border border-gray-200 shadow-sm rounded-xl hover:shadow-md">
              <div className="flex items-center gap-2 mb-4">
                <TuneIcon fontSize="small" className="text-blue-600" />
                <h2 className="text-base font-semibold text-gray-900">Tùy chọn thêm</h2>
              </div>
              
              {optionGroups.length === 0 ? (
                <p className="text-sm text-gray-500">Phân loại này chưa có tùy chọn thêm.</p>
              ) : (
                <div className="space-y-5">
                  {optionGroups.map((group) => (
                    <div key={group.optionTypeId}>
                      <p className="mb-2 text-sm font-medium text-gray-700">{group.label}</p>
                      <div className="flex flex-wrap gap-2">
                        {group.items.map((item) => {
                          const active = selectedByGroup[group.optionTypeId] === item.id;
                          const disabled = !activeVariantOptionValueIds.has(item.id);
                          return (
                            <Button 
                              key={item.id} 
                              variant="outline"
                              disabled={disabled} 
                              onClick={() => handleSelectOption(group.optionTypeId, item.id)} 
                              className={`h-auto gap-1.5 px-4 py-2 transition-all duration-200 ease-out active:scale-[0.98] ${
                                active 
                                  ? "border-blue-600 bg-blue-50 text-blue-700 hover:bg-blue-100 hover:text-blue-800" 
                                  : disabled 
                                  ? "bg-gray-50 text-gray-400" 
                                  : "text-gray-700 hover:-translate-y-0.5 hover:shadow-sm"
                              }`}
                            >
                              <span>{item.text}</span>
                              {item.price > 0 && <span className="rounded-md border border-gray-200 bg-white px-1.5 py-0.5 text-xs font-semibold text-gray-600 shadow-sm">+{money(item.price)}</span>}
                            </Button>
                          );
                        })}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </motion.section>

          <motion.aside variants={slideUpItem} className="lg:col-span-3">
            <div className="sticky top-24 w-full rounded-xl border border-gray-200 bg-white p-6 shadow-sm transition-all duration-200 ease-out hover:shadow-md">
              <AnimatePresence mode="wait">
                <Motion_div
                  key={activeVariantName}
                  initial={{ opacity: 0, y: -10 }}
                  animate={{ opacity: 1, y: 0 }}
                  className="p-4 mb-6 transition-colors duration-300 border border-blue-100 rounded-lg bg-blue-50"
                >
                  <p className="text-xs font-semibold tracking-wide text-blue-700 uppercase">Đang chọn</p>
                  <p className="mt-1 text-sm font-bold text-gray-900">{activeVariantName}</p>
                </Motion_div>
              </AnimatePresence>

              <p className="mb-1 text-sm font-medium text-gray-500">Giá sản phẩm</p>
              <div className="min-h-[48px] text-3xl font-bold leading-tight text-gray-900">{money(finalPrice)}</div>

              <div className="mt-1 min-h-[24px] text-sm font-medium text-gray-400">
                {oldPrice ? (
                  <span className="line-through">{money(oldPrice)}</span>
                ) : (
                  <span className="invisible">{money(finalPrice)}</span>
                )}
              </div>

              <div className="mt-2 min-h-[28px]">
                {savingsAmount > 0 ? (
                  <Badge variant="outline" className="pointer-events-none border-green-200 bg-green-50 text-green-700">
                    Tiết kiệm {money(savingsAmount)}
                  </Badge>
                ) : (
                  <span className="invisible inline-flex rounded-md border border-green-200 bg-green-50 px-2 py-0.5 text-sm font-medium text-green-700">
                    Tiết kiệm 0 đ
                  </span>
                )}
              </div>

              <div className="mt-2 min-h-[20px]">
                {hasRankDiscount && rankMeta.appliedRank !== "Standard" ? (
                  <p className="text-xs font-medium text-blue-600">
                    Ưu đãi hạng {rankMeta.appliedRank}: -{Math.round(rankMeta.discountRate * 100)}%
                  </p>
                ) : null}
              </div>

              <div className="pt-6 my-6 border-t border-gray-100">
                
                <div className="flex flex-col mb-6">
                  <div className="flex items-center justify-between mb-2">
                    <span className="text-sm font-medium text-gray-700">Số lượng</span>
                    {variantStock > 0 && variantStock <= 5 && (
                      <span className="text-xs font-semibold text-red-500 animate-pulse">Chỉ còn {variantStock} sản phẩm</span>
                    )}
                  </div>
                  
                  <div className="inline-flex items-center h-10 overflow-hidden bg-white border border-gray-200 rounded-lg w-fit">
                    <Button 
                      variant="ghost" 
                      size="icon"
                      onClick={() => updateQty(quantity - 1)} 
                      disabled={quantity <= MIN_QTY || variantStock === 0}
                      className="w-10 h-full text-gray-500 transition-colors duration-200 ease-out rounded-none hover:bg-gray-100 active:bg-gray-200"
                    >
                      -
                    </Button>
                    <input 
                      value={quantity} 
                      onChange={(e) => updateQty(e.target.value)}
                      readOnly={variantStock === 0}
                      className="w-12 text-sm font-medium text-center text-gray-900 transition-colors duration-200 border-gray-200 outline-none border-x disabled:bg-gray-50 disabled:text-gray-400" 
                    />
                    <Button 
                      variant="ghost"
                      size="icon" 
                      onClick={() => updateQty(quantity + 1)} 
                      disabled={quantity >= Math.min(MAX_QTY, variantStock) || variantStock === 0}
                      className="w-10 h-full text-gray-500 transition-colors duration-200 ease-out rounded-none hover:bg-gray-100 active:bg-gray-200"
                    >
                      +
                    </Button>
                  </div>
                </div>

                <Button 
                  size="lg"
                  onClick={handleAddToCart} 
                  disabled={!canBuy} 
                  className="mb-3 w-full gap-2 bg-blue-600 font-semibold text-white transition-all duration-200 ease-out hover:-translate-y-0.5 hover:bg-blue-700 hover:shadow-md active:translate-y-0 active:scale-[0.98]"
                >
                  <ShoppingCartCheckoutIcon fontSize="small" /> Thêm vào giỏ hàng
                </Button>

                <Button 
                  size="lg"
                  variant="outline"
                  onClick={handleBuyNow} 
                  disabled={!canBuy} 
                  className="w-full gap-2 font-semibold text-gray-900 transition-all duration-200 ease-out bg-white border-gray-200 hover:-translate-y-0.5 hover:bg-gray-50 hover:shadow-sm active:translate-y-0 active:scale-[0.98]"
                >
                  <ShoppingBagIcon fontSize="small" /> Mua ngay
                </Button>
              </div>

              <div className="pt-6 mt-6 space-y-3 text-sm border-t border-gray-100">
                <div className="flex items-center gap-2 text-gray-600"><LocalShippingIcon fontSize="small" className="text-gray-400" /> Miễn phí vận chuyển nội thành</div>
                <div className="flex items-center gap-2 text-gray-600"><VerifiedIcon fontSize="small" className="text-gray-400" /> Hàng chính hãng, đủ bảo hành</div>
                <div className="flex items-center gap-2 text-gray-600"><AutorenewIcon fontSize="small" className="text-gray-400" /> Đổi trả trong 7 ngày nếu lỗi</div>
                <div className="flex items-center gap-2 text-gray-600"><Inventory2Icon fontSize="small" className="text-gray-400" /> Giới hạn tối đa {MAX_QTY} món/lần</div>
              </div>
            </div>
          </motion.aside>
        </div>

        <motion.section variants={slideUpItem} className="mt-10">
          <div className="p-6 bg-white border border-gray-200 shadow-sm rounded-xl">
            <h2 className="text-xl font-bold text-gray-900">Đánh giá sản phẩm</h2>
            <p className="mt-1 text-sm text-gray-500">Ý kiến từ những khách hàng đã mua sản phẩm này.</p>

            <div className="mt-6 space-y-4">
              {reviews.length === 0 ? (
                <p className="text-sm text-gray-500">Chưa có đánh giá nào cho sản phẩm này.</p>
              ) : (
                reviews.map((review) => (
                  <div key={review.productReviewId} className="p-4 border rounded-xl border-gray-100 bg-gray-50">
                    <div className="flex items-center justify-between gap-3">
                      <p className="text-sm font-bold text-gray-900">{review.customerName}</p>
                      <p className="text-xs text-gray-500">{new Date(review.createdAtUtc).toLocaleString('vi-VN')}</p>
                    </div>
                    <p className="mt-1 text-sm font-semibold text-amber-600">{'★'.repeat(Number(review.rating || 0))}</p>
                    <p className="mt-2 text-sm leading-relaxed text-gray-600">{review.comment}</p>
                  </div>
                ))
              )}
            </div>
          </div>
        </motion.section>
      </motion.main>
      <Footer />
    </div>
  );
}
