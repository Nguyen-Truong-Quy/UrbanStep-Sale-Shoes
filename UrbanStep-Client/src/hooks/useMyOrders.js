import { useState, useCallback } from 'react';
import * as orderApi from '../api/orders';
import customerApi from '../api/customerApi';
import { useAuth } from '../Context/AuthProvider';
import useRefreshToken from './useRefreshToken';

const useMyOrders = () => {
    const { auth } = useAuth();
    const refresh = useRefreshToken();

    const [orders, setOrders] = useState([]);
    const [selectedOrder, setSelectedOrder] = useState(null);
    const [loyaltySummary, setLoyaltySummary] = useState(null);
    const [loading, setLoading] = useState(false);
    const [loadingLoyalty, setLoadingLoyalty] = useState(false);
    const [error, setError] = useState('');
    const [pagination, setPagination] = useState({ page: 1, total: 0, pageSize: 10 });

    const getAccessToken = useCallback(async () => {
        if (auth?.accessToken) return auth.accessToken;
        const refreshed = await refresh();
        return refreshed?.accessToken || '';
    }, [auth?.accessToken, refresh]);

    const fetchMyOrders = useCallback(async (query = { page: 1, pageSize: 10 }) => {
        setLoading(true);
        setError('');
        try {
            const accessToken = await getAccessToken();
            const res = await orderApi.getMyOrders(query, accessToken);
            setOrders(Array.isArray(res?.data?.items) ? res.data.items : []);
            setPagination({
                page: res?.data?.page || 1,
                total: res?.data?.total || 0,
                pageSize: res?.data?.pageSize || query.pageSize || 10
            });
        } catch (err) {
            setError(err?.response?.data?.message || 'Kh?ng th? t?i ??n h?ng c?a b?n.');
            setOrders([]);
        } finally {
            setLoading(false);
        }
    }, [getAccessToken]);

    const fetchMyOrderDetails = useCallback(async (id) => {
        setLoading(true);
        setError('');
        try {
            const accessToken = await getAccessToken();
            const res = await orderApi.getMyOrderDetails(id, accessToken);
            setSelectedOrder(res.data);
            return res.data;
        } catch (err) {
            const msg = err?.response?.data?.message || 'Kh?ng th? xem chi ti?t ??n h?ng.';
            setError(msg);
            return null;
        } finally {
            setLoading(false);
        }
    }, [getAccessToken]);

    const fetchMyLoyaltySummary = useCallback(async () => {
        setLoadingLoyalty(true);
        try {
            const accessToken = await getAccessToken();
            const res = await customerApi.getMyLoyalty(accessToken);
            setLoyaltySummary(res?.data || null);
            return res?.data || null;
        } catch (err) {
            setLoyaltySummary(null);
            const message = err?.response?.data?.message || 'Kh?ng th? t?i th?ng tin ?i?m th?nh vi?n.';
            setError((prev) => prev || message);
            return null;
        } finally {
            setLoadingLoyalty(false);
        }
    }, [getAccessToken]);

    return {
        orders,
        selectedOrder,
        loyaltySummary,
        loading,
        loadingLoyalty,
        error,
        pagination,
        fetchMyOrders,
        fetchMyOrderDetails,
        fetchMyLoyaltySummary,
        setSelectedOrder
    };
};

export default useMyOrders;
