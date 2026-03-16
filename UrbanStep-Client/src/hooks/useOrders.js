import { useState, useCallback } from 'react';
import * as orderApi from '../api/orders';
import notify from '../utils/notify';

const useOrders = () => {
    const [orders, setOrders] = useState([]);
    const [selectedOrder, setSelectedOrder] = useState(null);
    const [loading, setLoading] = useState(false);
    const [pagination, setPagination] = useState({ page: 1, total: 0 });

    const fetchOrders = useCallback(async (query) => {
        setLoading(true);
        try {
            const res = await orderApi.getAllOrders(query);
            setOrders(res.data.items);
            setPagination({ page: res.data.page, total: res.data.total });
        } catch (err) {
            console.error("Fetch orders failed", {
                message: err?.message,
                status: err?.response?.status,
                data: err?.response?.data
            });
            setOrders([]);
        } finally {
            setLoading(false);
        }
    }, []);

    const fetchOrderDetails = async (id) => {
        setLoading(true);
        try {
            const res = await orderApi.getOrderDetails(id);
            setSelectedOrder(res.data);
            return res.data;
        } catch (err) {
            notify.failed(err.response?.data?.message || "Order not found");
        } finally {
            setLoading(false);
        }
    };

    const updateStatus = async (id, newStatus, note = "") => {
        try {
            await orderApi.updateOrderStatus(id, { newStatus, note });
            return true;
        } catch (err) {
            notify.failed(err.response?.data?.message || "Update failed");
            return false;
        }
    };

    const handleCancel = async (id, reason) => {
        try {
            await orderApi.cancelOrder(id, { reason });
            return true;
        } catch (err) {
            notify.failed(err.response?.data?.message || "Cancel failed");
            return false;
        }
    };

    return { orders, selectedOrder, loading, pagination, fetchOrders, fetchOrderDetails, updateStatus, handleCancel, setSelectedOrder };
};

export default useOrders;
