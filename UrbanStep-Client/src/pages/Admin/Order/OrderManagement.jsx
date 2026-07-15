import React, { useEffect, useState } from 'react';
import useOrders from '../../../hooks/useOrders';
import { motion, AnimatePresence } from 'framer-motion';
import notify from '../../../utils/notify';

const API_HOST = 'http://localhost:5000';
const IMAGE_PLACEHOLDER = 'https://via.placeholder.com/120x120?text=No+Image';

const STATUS_CONFIG = {
  1: { label: 'Chờ xác nhận', color: 'bg-amber-100 text-amber-700' },
  2: { label: 'Đang đóng gói', color: 'bg-blue-100 text-blue-700' },
  3: { label: 'Đang giao', color: 'bg-purple-100 text-purple-700' },
  4: { label: 'Đã giao thành công', color: 'bg-green-100 text-green-700' },
  5: { label: 'Đã hủy', color: 'bg-red-100 text-red-700' },
  6: { label: 'Giao thất bại', color: 'bg-orange-100 text-orange-700' }
};

const PAYMENT_STATUS_CONFIG = {
  1: { label: 'Chưa thanh toán', color: 'bg-slate-100 text-slate-700' },
  2: { label: 'Đã thanh toán', color: 'bg-emerald-100 text-emerald-700' }
};

const resolveImageUrl = (url) => {
  if (!url) return IMAGE_PLACEHOLDER;
  return String(url).startsWith('http')
    ? String(url)
    : `${API_HOST}/${String(url).replace(/^\/+/, '')}`;
};

const OrderManagement = () => {
  const {
    orders,
    selectedOrder,
    loading,
    fetchOrders,
    fetchOrderDetails,
    updateStatus,
    handleCancel,
    setSelectedOrder
  } = useOrders();

  const MOTION_DIV = motion.div;
  const [reason, setReason] = useState('');

  const formatDate = (value) => (value ? new Date(value).toLocaleString('vi-VN') : '-');
  const formatPrice = (value) => `${(Number(value) || 0).toLocaleString('vi-VN')}d`;

  useEffect(() => {
    fetchOrders({ page: 1, pageSize: 10 });
  }, [fetchOrders]);

  const onUpdate = async (id, nextStatus) => {
    if (await updateStatus(id, nextStatus, 'Updated by Admin')) {
      fetchOrders();
      setSelectedOrder(null);
    }
  };

  const onCancel = async (id) => {
    if (!reason) {
      notify.failed('Please enter reason');
      return;
    }
    if (await handleCancel(id, reason)) {
      fetchOrders();
      setSelectedOrder(null);
      setReason('');
    }
  };

  const getAvailableActions = (orderStatus) => {
    if (orderStatus === 1) return [{ label: 'Duyệt đơn', nextStatus: 2 }];
    if (orderStatus === 2) return [{ label: 'Bắt đầu giao hàng', nextStatus: 3 }];
    if (orderStatus === 3) {
      return [
        { label: 'Giao thành công', nextStatus: 4 },
        { label: 'Giao thất bại', nextStatus: 6, tone: 'warning' }
      ];
    }
    return [];
  };

  return (
    <div className="min-h-screen p-8 bg-slate-50">
      <h1 className="mb-8 text-3xl font-extrabold text-slate-800">Quản lý Order</h1>

      <div
        className={`relative bg-white rounded-[2rem] shadow-xl overflow-hidden border border-slate-100 transition-opacity duration-300 ${
          loading ? 'opacity-50 pointer-events-none' : 'opacity-100'
        }`}
      >
        {loading && (
          <div className="absolute inset-0 z-10 flex items-center justify-center">
            <span className="px-4 py-2 font-bold text-purple-600 rounded-full shadow-md bg-white/80 backdrop-blur-sm animate-pulse">
              Đang tải đơn hàng...
            </span>
          </div>
        )}

        <table className="w-full text-left">
          <thead className="text-xs font-bold uppercase bg-slate-50 text-slate-500">
            <tr>
              <th className="p-6">Order ID</th>
              <th className="p-6">Date</th>
              <th className="p-6">Grand Total</th>
              <th className="p-6">Status</th>
              <th className="p-6 text-center">Action</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {orders && orders.length > 0 ? (
              orders.map((order) => (
                <tr key={order.orderID} className="transition-colors hover:bg-slate-50/50">
                  <td className="p-6 font-semibold text-slate-700">#{order.orderID}</td>
                  <td className="p-6 text-slate-600">{formatDate(order.orderTime)}</td>
                  <td className="p-6 font-semibold text-slate-700">{formatPrice(order.grandTotal)}</td>
                  <td className="p-6">
                    <div className="flex flex-wrap gap-2">
                      <span
                        className={`inline-flex rounded-full px-3 py-1 text-xs font-bold ${
                          STATUS_CONFIG[order.orderStatus]?.color || 'bg-slate-100 text-slate-600'
                        }`}
                      >
                        {STATUS_CONFIG[order.orderStatus]?.label || `Status ${order.orderStatus}`}
                      </span>
                      <span
                        className={`inline-flex rounded-full px-3 py-1 text-xs font-bold ${
                          PAYMENT_STATUS_CONFIG[order.paymentStatus]?.color || 'bg-slate-100 text-slate-600'
                        }`}
                      >
                        {PAYMENT_STATUS_CONFIG[order.paymentStatus]?.label || 'Chưa thanh toán'}
                      </span>
                    </div>
                  </td>
                  <td className="p-6 text-center">
                    <button
                      onClick={() => fetchOrderDetails(order.orderID)}
                      className="font-bold text-purple-600 hover:underline"
                    >
                      Xem chi tiết
                    </button>
                  </td>
                </tr>
              ))
            ) : (
              <tr>
                <td colSpan="5" className="p-20 text-center">
                  <div className="flex flex-col items-center justify-center text-slate-400">
                    <p className="text-lg font-medium">Chưa có đơn hàng nào cần xử lý</p>
                  </div>
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      <AnimatePresence>
        {selectedOrder && (
          <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-900/40 backdrop-blur-sm">
            <MOTION_DIV
              initial={{ opacity: 0, scale: 0.9, y: 20 }}
              animate={{ opacity: 1, scale: 1, y: 0 }}
              exit={{ opacity: 0, scale: 0.9, y: 20 }}
              className="bg-white rounded-[2.5rem] max-w-2xl w-full p-10 shadow-2xl overflow-hidden relative"
            >
              <button
                onClick={() => setSelectedOrder(null)}
                className="absolute text-2xl top-8 right-8 text-slate-400 hover:text-slate-600"
              >
                ×
              </button>
              <h2 className="mb-2 text-2xl font-bold text-slate-800">Chi tiết đơn hàng</h2>
              <p className="mb-8 text-sm font-semibold tracking-widest uppercase text-slate-400">
                Order #{selectedOrder.orderID}
              </p>

              <div className="flex flex-wrap gap-2 mb-6">
                <span
                  className={`inline-flex rounded-full px-3 py-1 text-xs font-bold ${
                    STATUS_CONFIG[selectedOrder.orderStatus]?.color || 'bg-slate-100 text-slate-600'
                  }`}
                >
                  {STATUS_CONFIG[selectedOrder.orderStatus]?.label || `Status ${selectedOrder.orderStatus}`}
                </span>
                <span
                  className={`inline-flex rounded-full px-3 py-1 text-xs font-bold ${
                    PAYMENT_STATUS_CONFIG[selectedOrder.paymentStatus]?.color || 'bg-slate-100 text-slate-600'
                  }`}
                >
                  {PAYMENT_STATUS_CONFIG[selectedOrder.paymentStatus]?.label || 'Chưa thanh toán'}
                </span>
              </div>

              <div className="pr-2 mb-8 space-y-4 overflow-y-auto max-h-60">
                {selectedOrder.details.map((item, i) => (
                  <div key={i} className="flex items-center gap-4 p-4 border bg-slate-50 rounded-3xl border-slate-100">
                    <img
                      src={resolveImageUrl(item.imageUrl)}
                      className="object-cover bg-white shadow-sm w-14 h-14 rounded-2xl"
                      alt={item.name || 'Order item'}
                      onError={(e) => { e.currentTarget.src = IMAGE_PLACEHOLDER; }}
                    />
                    <div className="flex-1">
                      <p className="text-sm font-bold text-slate-700">{item.name}</p>
                      <p className="text-xs font-medium text-slate-400">
                        {item.optionSummary} | x{item.quantity}
                      </p>
                    </div>
                    <p className="font-bold text-slate-800">{(item.unitPrice * item.quantity).toLocaleString()}d</p>
                  </div>
                ))}
              </div>

              {getAvailableActions(selectedOrder.orderStatus).length > 0 || selectedOrder.orderStatus === 1 ? (
                <div className="pt-6 space-y-4 border-t border-slate-100">
                  <div className="flex flex-col gap-3">
                    {getAvailableActions(selectedOrder.orderStatus).map((action) => (
                      <button
                        key={action.nextStatus}
                        onClick={() => onUpdate(selectedOrder.orderID, action.nextStatus)}
                        className={`w-full rounded-full py-4 font-bold text-white transition-all active:scale-95 ${
                          action.tone === 'warning'
                            ? 'bg-orange-500 shadow-lg shadow-orange-200 hover:bg-orange-600'
                            : 'bg-purple-600 shadow-lg shadow-purple-200 hover:bg-purple-700'
                        }`}
                      >
                        {action.label}
                      </button>
                    ))}
                  </div>

                  {selectedOrder.orderStatus === 1 && (
                    <div className="p-6 bg-red-50 rounded-[2rem] border border-red-100">
                      <p className="text-[10px] font-black text-red-400 uppercase tracking-widest mb-3">Hủy đơn hàng</p>
                      <input
                        className="w-full px-5 py-3 mb-3 text-sm border-none rounded-2xl focus:ring-2 focus:ring-red-200"
                        placeholder="Reason for cancellation..."
                        value={reason}
                        onChange={(e) => setReason(e.target.value)}
                      />
                      <button
                        onClick={() => onCancel(selectedOrder.orderID)}
                        className="w-full py-2 text-xs font-bold text-white transition bg-red-500 rounded-full hover:bg-red-600"
                      >
                        Confirm Cancel
                      </button>
                    </div>
                  )}
                </div>
              ) : (
                <p className="py-8 text-sm italic text-center text-slate-400 bg-slate-50 rounded-3xl">
                  Đơn hàng này đã hoàn tất, đã hủy hoặc giao thất bại, không thể cập nhật trạng thái nữa.
                </p>
              )}
            </MOTION_DIV>
          </div>
        )}
      </AnimatePresence>
    </div>
  );
};

export default OrderManagement;
