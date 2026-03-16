import React, { useEffect } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import Header from '../../components/header';
import useMyOrders from '../../hooks/useMyOrders';

const API_HOST = 'http://localhost:5000';
const IMAGE_PLACEHOLDER = 'https://via.placeholder.com/120x120?text=No+Image';

const STATUS_CONFIG = {
  1: { label: 'Ch? xác nh?n', color: 'bg-amber-100 text-amber-700' },
  2: { label: 'Ðang dóng gói', color: 'bg-blue-100 text-blue-700' },
  3: { label: 'Ðang giao', color: 'bg-purple-100 text-purple-700' },
  4: { label: 'Ðã giao thành công', color: 'bg-green-100 text-green-700' },
  5: { label: 'Ðã h?y', color: 'bg-red-100 text-red-700' }
};

const RANK_LABEL = {
  0: 'Standard',
  1: 'Silver',
  2: 'Gold',
  3: 'Diamond'
};

const RANK_COLOR = {
  Standard: 'bg-slate-100 text-slate-700',
  Silver: 'bg-cyan-100 text-cyan-700',
  Gold: 'bg-amber-100 text-amber-700',
  Diamond: 'bg-fuchsia-100 text-fuchsia-700'
};

const MOTION_DIV = motion.div;

const resolveImageUrl = (url) => {
  if (!url) return IMAGE_PLACEHOLDER;
  return String(url).startsWith('http')
    ? String(url)
    : `${API_HOST}/${String(url).replace(/^\/+/, '')}`;
};

const resolveRank = (rankValue) => {
  if (typeof rankValue === 'number') return RANK_LABEL[rankValue] || 'Standard';
  if (typeof rankValue === 'string' && rankValue.trim()) return rankValue;
  return 'Standard';
};

export default function MyOrders() {
  const {
    orders,
    selectedOrder,
    loyaltySummary,
    loading,
    loadingLoyalty,
    error,
    fetchMyOrders,
    fetchMyOrderDetails,
    fetchMyLoyaltySummary,
    setSelectedOrder
  } = useMyOrders();

  useEffect(() => {
    fetchMyOrders({ page: 1, pageSize: 10 });
    fetchMyLoyaltySummary();
  }, [fetchMyLoyaltySummary, fetchMyOrders]);

  const formatDate = (value) => (value ? new Date(value).toLocaleString('vi-VN') : '-');
  const formatPrice = (value) => `${(Number(value) || 0).toLocaleString('vi-VN')}d`;
  const memberPoint = Number(loyaltySummary?.memberPoint) || 0;
  const rank = resolveRank(loyaltySummary?.rank);
  const nextRank = resolveRank(loyaltySummary?.nextRank);
  const pointsToNextRank = Math.max(0, Number(loyaltySummary?.pointsToNextRank) || 0);
  const progressPercent = Math.max(0, Math.min(100, Number(loyaltySummary?.progressPercent) || 0));

  return (
    <div className="min-h-screen bg-slate-50">
      <Header />
      <main className="w-full max-w-6xl px-6 py-10 mx-auto">
        <h1 className="mb-8 text-3xl font-extrabold text-slate-800">Ðon hàng c?a tôi</h1>

        {loadingLoyalty ? (
          <div className="p-6 mb-6 border shadow-sm rounded-3xl border-slate-100 bg-white animate-pulse">
            <div className="w-40 h-5 mb-3 rounded bg-slate-200" />
            <div className="w-56 h-8 mb-3 rounded bg-slate-200" />
            <div className="w-full h-2 rounded bg-slate-200" />
          </div>
        ) : loyaltySummary ? (
          <div className="p-6 mb-6 border shadow-sm rounded-3xl border-slate-100 bg-white">
            <div className="flex flex-wrap items-center gap-3 mb-4">
              <h2 className="text-lg font-bold text-slate-800">Member Point</h2>
              <span className={`inline-flex rounded-full px-3 py-1 text-xs font-bold ${RANK_COLOR[rank] || RANK_COLOR.Standard}`}>
                Rank: {rank}
              </span>
            </div>
            <p className="mb-3 text-3xl font-black text-slate-900">{memberPoint.toLocaleString('vi-VN')} di?m</p>
            <div className="w-full h-2 mb-2 overflow-hidden rounded-full bg-slate-100">
              <div className="h-full rounded-full bg-gradient-to-r from-blue-500 to-indigo-500" style={{ width: `${progressPercent}%` }} />
            </div>
            <p className="text-sm text-slate-600">
              {nextRank && pointsToNextRank > 0
                ? `Còn ${pointsToNextRank.toLocaleString('vi-VN')} di?m d? lên ${nextRank}.`
                : 'B?n dã ? h?ng cao nh?t.'}
            </p>
          </div>
        ) : null}

        {error && (
          <div className="p-4 mb-4 text-red-700 border border-red-200 rounded-xl bg-red-50">
            {error}
          </div>
        )}

        <div className={`relative overflow-hidden rounded-[2rem] border border-slate-100 bg-white shadow-xl transition-opacity duration-300 ${loading ? 'opacity-50 pointer-events-none' : 'opacity-100'}`}>
          {loading && (
            <div className="absolute inset-0 z-10 flex items-center justify-center">
              <span className="px-4 py-2 font-bold text-purple-600 rounded-full shadow-md bg-white/80 backdrop-blur-sm animate-pulse">
                Ðang t?i don hàng...
              </span>
            </div>
          )}

          <table className="w-full text-left">
            <thead className="text-xs font-bold uppercase bg-slate-50 text-slate-500">
              <tr>
                <th className="p-6">Mã don hàng</th>
                <th className="p-6">Ngày d?t</th>
                <th className="p-6">T?ng ti?n</th>
                <th className="p-6">Tr?ng thái</th>
                <th className="p-6 text-center">Thao tác</th>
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
                      <span className={`inline-flex rounded-full px-3 py-1 text-xs font-bold ${STATUS_CONFIG[order.orderStatus]?.color || 'bg-slate-100 text-slate-600'}`}>
                        {STATUS_CONFIG[order.orderStatus]?.label || `Tr?ng thái ${order.orderStatus}`}
                      </span>
                    </td>
                    <td className="p-6 text-center">
                      <button
                        onClick={() => fetchMyOrderDetails(order.orderID)}
                        className="font-bold text-purple-600 hover:underline"
                      >
                        Xem chi ti?t
                      </button>
                    </td>
                  </tr>
                ))
              ) : (
                <tr>
                  <td colSpan="5" className="p-20 text-center">
                    <div className="flex flex-col items-center justify-center text-slate-400">
                      <p className="text-lg font-medium">B?n chua có don hàng nào</p>
                    </div>
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </main>

      <AnimatePresence>
        {selectedOrder && (
          <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-900/40 backdrop-blur-sm">
            <MOTION_DIV
              initial={{ opacity: 0, scale: 0.9, y: 20 }}
              animate={{ opacity: 1, scale: 1, y: 0 }}
              exit={{ opacity: 0, scale: 0.9, y: 20 }}
              className="relative w-full max-w-2xl overflow-hidden rounded-[2.5rem] bg-white p-10 shadow-2xl"
            >
              <button
                onClick={() => setSelectedOrder(null)}
                className="absolute text-2xl right-8 top-8 text-slate-400 hover:text-slate-600"
              >
                ×
              </button>
              <h2 className="mb-2 text-2xl font-bold text-slate-800">Chi ti?t don hàng</h2>
              <p className="mb-8 text-sm font-semibold tracking-widest uppercase text-slate-400">
                Ðon hàng #{selectedOrder.orderID}
              </p>

              <div className="mb-6 space-y-4">
                {(selectedOrder.details || []).map((item, idx) => (
                  <div key={`${item.productVariantID}-${idx}`} className="flex items-center gap-4 p-4 border rounded-3xl border-slate-100 bg-slate-50">
                    <img
                      src={resolveImageUrl(item.imageUrl)}
                      alt={item.name || 'S?n ph?m'}
                      className="object-cover bg-white shadow-sm h-14 w-14 rounded-2xl"
                      onError={(e) => { e.currentTarget.src = IMAGE_PLACEHOLDER; }}
                    />
                    <div className="flex-1">
                      <p className="text-sm font-bold text-slate-700">{item.name}</p>
                      <p className="text-xs font-medium text-slate-400">{item.optionSummary} | S? lu?ng: {item.quantity}</p>
                    </div>
                    <p className="font-bold text-slate-800">{formatPrice((Number(item.unitPrice) || 0) * (Number(item.quantity) || 0))}</p>
                  </div>
                ))}
              </div>

              <div className="p-4 border rounded-2xl border-slate-100 bg-slate-50">
                <div className="flex items-center justify-between text-sm text-slate-600">
                  <span>T?ng ti?n</span>
                  <span className="text-base font-extrabold text-slate-800">{formatPrice(selectedOrder.grandTotal)}</span>
                </div>
              </div>
            </MOTION_DIV>
          </div>
        )}
      </AnimatePresence>
    </div>
  );
}
