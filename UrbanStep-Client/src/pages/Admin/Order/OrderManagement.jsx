import React, { useEffect, useState } from 'react';
import useOrders from '../../../hooks/useOrders';
import { motion, AnimatePresence } from 'framer-motion';

const STATUS_CONFIG = {
    0: { label: 'Pending', color: 'bg-yellow-100 text-yellow-700' },
    1: { label: 'Processing', color: 'bg-blue-100 text-blue-700' },
    2: { label: 'Shipping', color: 'bg-purple-100 text-purple-700' },
    3: { label: 'Success', color: 'bg-green-100 text-green-700' },
    4: { label: 'Cancelled', color: 'bg-red-100 text-red-700' }
};

const OrderManagement = () => {
    const { orders, selectedOrder, loading, fetchOrders, fetchOrderDetails, updateStatus, handleCancel, setSelectedOrder } = useOrders();

    const MOTION_DIV = motion.div

    const [reason, setReason] = useState('');

    useEffect(() => { fetchOrders({ page: 1, pageSize: 10 }); }, [fetchOrders]);

    const onUpdate = async (id, nextStatus) => {
        if (await updateStatus(id, nextStatus, "Updated by Admin")) {
            fetchOrders(); 
            setSelectedOrder(null);
        }
    };

    const onCancel = async (id) => {
        if (!reason) return alert("Please enter reason");
        if (await handleCancel(id, reason)) {
            fetchOrders();
            setSelectedOrder(null);
            setReason('');
        }
    };

    return (
        <div className="min-h-screen p-8 bg-slate-50">
            <h1 className="mb-8 text-3xl font-extrabold text-slate-800">Quản lý Order</h1>

           <div className={`relative bg-white rounded-[2rem] shadow-xl overflow-hidden border border-slate-100 transition-opacity duration-300 ${loading ? 'opacity-50 pointer-events-none' : 'opacity-100'}`}>
                
                {/* Hiển thị dòng chữ Loading nhỏ đè lên bảng khi đang gọi API */}
                {loading && (
                    <div className="absolute inset-0 z-10 flex items-center justify-center">
                        <span className="px-4 py-2 font-bold text-purple-600 rounded-full shadow-md bg-white/80 backdrop-blur-sm animate-pulse">
                            Loading orders...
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
                        {/* Kiểm tra nếu có đơn hàng thì mới map, không thì hiện thông báo */}
                        {orders && orders.length > 0 ? (
                            orders.map(order => (
                                <tr key={order.orderID} className="transition-colors hover:bg-slate-50/50">
                                    <td className="p-6 font-semibold text-slate-700">#{order.orderID}</td>
                                    {/* ... các ô dữ liệu khác ... */}
                                    <td className="p-6 text-center">
                                        <button onClick={() => fetchOrderDetails(order.orderID)} className="font-bold text-purple-600 hover:underline">View Details</button>
                                    </td>
                                </tr>
                            ))
                        ) : (
                            /* Hiển thị khi SQL trống hoặc không tìm thấy đơn hàng */
                            <tr>
                                <td colSpan="5" className="p-20 text-center">
                                    <div className="flex flex-col items-center justify-center text-slate-400">
                                        <span className="mb-4 text-5xl">📦</span>
                                        <p className="text-lg font-medium">Chưa có đơn hàng nào cần xử lý</p>
                                    </div>
                                </td>
                            </tr>
                        )}
                    </tbody>
                </table>
            </div>

            {/* Modal chi tiết đơn hàng */}
            <AnimatePresence>
                {selectedOrder && (
                    <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-slate-900/40 backdrop-blur-sm">
                        <MOTION_DIV
                            initial={{ opacity: 0, scale: 0.9, y: 20 }}
                            animate={{ opacity: 1, scale: 1, y: 0 }}
                            exit={{ opacity: 0, scale: 0.9, y: 20 }}
                            className="bg-white rounded-[2.5rem] max-w-2xl w-full p-10 shadow-2xl overflow-hidden relative"
                        >
                            <button onClick={() => setSelectedOrder(null)} className="absolute text-2xl top-8 right-8 text-slate-400 hover:text-slate-600">✕</button>
                            <h2 className="mb-2 text-2xl font-bold text-slate-800">Order Details</h2>
                            <p className="mb-8 text-sm font-semibold tracking-widest uppercase text-slate-400">Order #{selectedOrder.orderID}</p>

                            <div className="pr-2 mb-8 space-y-4 overflow-y-auto max-h-60">
                                {selectedOrder.details.map((item, i) => (
                                    <div key={i} className="flex items-center gap-4 p-4 border bg-slate-50 rounded-3xl border-slate-100">
                                        <img src={item.imageUrl} className="object-cover bg-white shadow-sm w-14 h-14 rounded-2xl" alt="" />
                                        <div className="flex-1">
                                            <p className="text-sm font-bold text-slate-700">{item.name}</p>
                                            <p className="text-xs font-medium text-slate-400">{item.optionSummary} | x{item.quantity}</p>
                                        </div>
                                        <p className="font-bold text-slate-800">{(item.unitPrice * item.quantity).toLocaleString()}đ</p>
                                    </div>
                                ))}
                            </div>

                            {/* Actions */}
                            {selectedOrder.orderStatus < 3 ? (
                                <div className="pt-6 space-y-4 border-t border-slate-100">
                                    <button 
                                        onClick={() => onUpdate(selectedOrder.orderID, selectedOrder.orderStatus + 1)}
                                        className="w-full py-4 font-bold text-white transition-all bg-purple-600 rounded-full shadow-lg shadow-purple-200 hover:bg-purple-700 active:scale-95"
                                    >
                                        Mark as {STATUS_CONFIG[selectedOrder.orderStatus + 1].label}
                                    </button>

                                    <div className="p-6 bg-red-50 rounded-[2rem] border border-red-100">
                                        <p className="text-[10px] font-black text-red-400 uppercase tracking-widest mb-3">Cancel Order</p>
                                        <input 
                                            className="w-full px-5 py-3 mb-3 text-sm border-none rounded-2xl focus:ring-2 focus:ring-red-200" 
                                            placeholder="Reason for cancellation..." 
                                            value={reason} onChange={e => setReason(e.target.value)}
                                        />
                                        <button onClick={() => onCancel(selectedOrder.orderID)} className="w-full py-2 text-xs font-bold text-white transition bg-red-500 rounded-full hover:bg-red-600">Confirm Cancel</button>
                                    </div>
                                </div>
                            ) : (
                                <p className="py-8 text-sm italic text-center text-slate-400 bg-slate-50 rounded-3xl">This order is completed and cannot be modified.</p>
                            )}
                        </MOTION_DIV>
                    </div>
                )}
            </AnimatePresence>
        </div>
    );
};

export default OrderManagement;