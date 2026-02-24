import React from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutline';
import AddIcon from '@mui/icons-material/Add';
import RemoveIcon from '@mui/icons-material/Remove';
import StorefrontIcon from '@mui/icons-material/Storefront';
import usecart from '../../hooks/useCart'; // Nhớ kiểm tra lại đường dẫn import hook này cho đúng với dự án của bạn

export default function Cart() {
  // Lấy toàn bộ state và hàm xử lý từ Custom Hook
  const { 
    cartItems, 
    cartSummary, 
    isLoading, 
    error, 
    updateQuantity, 
    toggleSelect, 
    removeItem 
  } = usecart();

  const MOTION_DIV = motion.div;

  // Hàm định dạng tiền tệ VNĐ
  const formatPrice = (price) => {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(price);
  };

  // Tính số lượng món hàng đang được tick chọn để thanh toán
  const totalSelectedItems = cartItems.filter(item => item.isSelected).length;
  // Kiểm tra xem có phải tất cả đều đang được tick không
  const isAllSelected = cartItems.length > 0 && cartItems.every(item => item.isSelected);

  // Xử lý tick chọn tất cả (Tạm thời gọi API từng món, sau này bạn có thể viết thêm UC ToggleAllCartItemUC bên C# để tối ưu)
  const handleToggleSelectAll = () => {
    const targetState = !isAllSelected;
    cartItems.forEach(item => {
      if (item.isSelected !== targetState) {
        toggleSelect(item.id);
      }
    });
  };

  // HIỂN THỊ TRẠNG THÁI LOADING
  if (isLoading) {
    return (
      <div className="flex items-center justify-center min-h-screen bg-gray-50">
        <div className="flex items-center gap-2 text-xl font-bold text-blue-600">
          <svg className="w-6 h-6 text-blue-600 animate-spin" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
            <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
            <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
          </svg>
          Đang tải giỏ hàng...
        </div>
      </div>
    );
  }

  // HIỂN THỊ TRẠNG THÁI LỖI
  if (error) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50">
        <p className="mb-4 text-xl font-semibold text-red-500">{error}</p>
        <button onClick={() => window.location.reload()} className="px-6 py-2 text-white bg-blue-600 rounded-full">Thử lại</button>
      </div>
    );
  }

  return (
    <div className="min-h-screen px-4 py-10 font-sans bg-gray-50 sm:px-6 lg:px-8">
      <div className="mx-auto max-w-7xl">
        <h1 className="flex items-center gap-3 mb-8 text-3xl font-extrabold text-gray-900">
          <StorefrontIcon fontSize="large" className="text-blue-600" />
          Giỏ Hàng Của Bạn
        </h1>

        <div className="grid grid-cols-1 gap-8 lg:grid-cols-3">
          
          {/* ================= CỘT TRÁI: DANH SÁCH SẢN PHẨM ================= */}
          <div className="space-y-4 lg:col-span-2">
            
            {/* Header: Chọn tất cả */}
            {cartItems.length > 0 && (
              <div className="flex items-center justify-between p-4 bg-white border border-gray-100 shadow-sm rounded-xl">
                <label className="flex items-center gap-3 cursor-pointer">
                  <input 
                    type="checkbox" 
                    checked={isAllSelected}
                    onChange={handleToggleSelectAll}
                    className="w-5 h-5 text-blue-600 border-gray-300 rounded cursor-pointer focus:ring-blue-500"
                  />
                  <span className="font-semibold text-gray-700">Chọn tất cả ({cartItems.length} sản phẩm)</span>
                </label>
              </div>
            )}

            {/* Vòng lặp các Cart Item hoặc hiển thị Giỏ hàng trống */}
            {cartItems.length === 0 ? (
              <div className="p-10 text-center bg-white border border-gray-100 shadow-sm rounded-xl">
                <img src="https://cdn-icons-png.flaticon.com/512/11329/11329060.png" alt="Empty Cart" className="w-32 h-32 mx-auto mb-4 opacity-50" />
                <p className="text-lg text-gray-500">Giỏ hàng của bạn đang trống</p>
                <button className="px-6 py-2 mt-4 font-medium text-white transition bg-blue-600 rounded-full hover:bg-blue-700">
                  Tiếp tục mua sắm
                </button>
              </div>
            ) : (
              <AnimatePresence>
                {cartItems.map((item) => (
                  <MOTION_DIV
                    key={item.id}
                    layout
                    initial={{ opacity: 0, y: 20 }}
                    animate={{ opacity: 1, y: 0 }}
                    exit={{ opacity: 0, x: -50, transition: { duration: 0.2 } }}
                    className={`bg-white p-5 rounded-xl shadow-sm border transition duration-200 ${item.isSelected ? 'border-blue-400 ring-1 ring-blue-100' : 'border-gray-100'}`}
                  >
                    <div className="flex items-start gap-4">
                      
                      {/* Checkbox từng món */}
                      <div className="pt-2">
                        <input 
                          type="checkbox" 
                          checked={item.isSelected}
                          onChange={() => toggleSelect(item.id)}
                          className="w-5 h-5 text-blue-600 border-gray-300 rounded cursor-pointer focus:ring-blue-500"
                        />
                      </div>

                      {/* Hình ảnh sản phẩm */}
                      <img src={item.imageUrl} alt={item.name} className="object-cover w-24 h-24 border border-gray-100 rounded-lg bg-gray-50" />

                      {/* Thông tin sản phẩm */}
                      <div className="flex flex-col justify-between flex-1 sm:flex-row">
                        <div className="space-y-1">
                          <h3 className="text-lg font-semibold text-gray-800 line-clamp-2">{item.name}</h3>
                          <p className="text-sm text-gray-500">{item.optionSummary}</p>
                          <p className="mt-2 font-bold text-blue-600">{formatPrice(item.unitPrice)}</p>
                        </div>

                        {/* Nút Số lượng & Nút Xóa */}
                        <div className="flex flex-col items-start justify-between mt-4 sm:items-end sm:mt-0">
                          
                          <div className="flex items-center overflow-hidden border border-gray-200 rounded-lg">
                            <button 
                              onClick={() => updateQuantity(item.id, item.quantity - 1)}
                              disabled={item.quantity <= 1}
                              className={`p-1.5 transition ${item.quantity <= 1 ? 'bg-gray-100 text-gray-300 cursor-not-allowed' : 'bg-gray-50 hover:bg-gray-200 text-gray-600'}`}
                            >
                              <RemoveIcon fontSize="small" />
                            </button>
                            <input 
                              type="number" 
                              value={item.quantity}
                              readOnly
                              className="w-12 p-1 text-sm font-semibold text-center border-none focus:ring-0"
                            />
                            <button 
                              onClick={() => updateQuantity(item.id, item.quantity + 1)}
                              className="p-1.5 bg-gray-50 hover:bg-gray-200 text-gray-600 transition"
                            >
                              <AddIcon fontSize="small" />
                            </button>
                          </div>

                          <button 
                            onClick={() => removeItem(item.id)}
                            className="flex items-center gap-1 mt-4 text-sm font-medium text-gray-400 transition hover:text-red-500"
                          >
                            <DeleteOutlineIcon fontSize="small" /> Xóa
                          </button>
                        </div>
                      </div>

                    </div>
                  </MOTION_DIV>
                ))}
              </AnimatePresence>
            )}
          </div>

          {/* ================= CỘT PHẢI: TỔNG KẾT ĐƠN HÀNG ================= */}
          <div className="lg:col-span-1">
            <div className="sticky p-6 bg-white border border-gray-100 shadow-sm rounded-xl top-24">
              <h2 className="pb-4 mb-6 text-xl font-bold text-gray-800 border-b">Tóm tắt đơn hàng</h2>
              
              <div className="mb-6 space-y-4">
                
                {/* Tạm tính */}
                <div className="flex justify-between text-gray-600">
                  <span>Tạm tính ({totalSelectedItems} sản phẩm)</span>
                  <span>{formatPrice(cartSummary?.subtotal || 0)}</span>
                </div>

                {/* Giảm giá (Chỉ hiện khi lớn hơn 0) */}
                {(cartSummary?.discountTotal > 0) && (
                  <div className="flex justify-between font-medium text-green-600">
                    <span>Giảm giá</span>
                    <span>- {formatPrice(cartSummary.discountTotal)}</span>
                  </div>
                )}

                {/* Phí giao hàng */}
                <div className="flex justify-between text-gray-600">
                  <span>Phí giao hàng</span>
                  <span>{cartSummary?.shippingFee === 0 ? "Miễn phí" : formatPrice(cartSummary?.shippingFee || 0)}</span>
                </div>

              </div>

              {/* TỔNG CỘNG */}
              <div className="pt-4 mb-6 border-t">
                <div className="flex items-end justify-between">
                  <span className="text-lg font-semibold text-gray-800">Tổng cộng</span>
                  <div className="text-right">
                    <span className="block text-3xl font-extrabold text-blue-600">
                      {formatPrice(cartSummary?.grandTotal || 0)}
                    </span>
                    <span className="block mt-1 text-xs text-gray-500">(Đã bao gồm VAT nếu có)</span>
                  </div>
                </div>
              </div>

              {/* Nút thanh toán */}
              <button 
                disabled={totalSelectedItems === 0}
                className={`w-full py-4 rounded-full font-bold text-lg transition-all shadow-lg flex justify-center items-center gap-2 ${
                  totalSelectedItems > 0 
                    ? 'bg-blue-600 text-white hover:bg-blue-700 hover:shadow-blue-500/30 active:scale-[0.98]' 
                    : 'bg-gray-300 text-gray-500 cursor-not-allowed'
                }`}
              >
                Tiến hành thanh toán
              </button>
            </div>
          </div>

        </div>
      </div>
    </div>
  );
}