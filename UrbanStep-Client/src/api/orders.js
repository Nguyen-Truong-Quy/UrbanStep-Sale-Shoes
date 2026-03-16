import axios from '../config/axios';

const authConfig = (accessToken) => (
    accessToken
        ? { headers: { Authorization: `Bearer ${accessToken}` } }
        : {}
);

// Lấy danh sách đơn hàng có phân trang và lọc
export const getAllOrders = (params) => {
    return axios.get('/orders', { params });
};

// Lấy chi tiết một đơn hàng
export const getOrderDetails = (id) => {
    return axios.get(`/orders/${id}`);
};

// Cập nhật trạng thái đơn hàng
export const updateOrderStatus = (id, data) => {
    return axios.put(`/orders/${id}/status`, data);
};

// Hủy đơn hàng
export const cancelOrder = (id, data) => {
    return axios.put(`/orders/${id}/cancel`, data);
};

export const getMyOrders = (params, accessToken) => {
    return axios.get('/orders/my', { ...authConfig(accessToken), params });
};

export const getMyOrderDetails = (id, accessToken) => {
    return axios.get(`/orders/${id}`, authConfig(accessToken));
};

export const cancelMyOrder = (id, data, accessToken) => {
    return axios.put(`/orders/${id}/cancel`, data, authConfig(accessToken));
};
