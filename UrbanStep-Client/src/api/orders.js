import axios from 'axios';

// Lấy danh sách đơn hàng có phân trang và lọc
export const getAllOrders = (params) => {
    return axios.get('/api/orders', { params });
};

// Lấy chi tiết một đơn hàng
export const getOrderDetails = (id) => {
    return axios.get(`/api/orders/${id}`);
};

// Cập nhật trạng thái đơn hàng
export const updateOrderStatus = (id, data) => {
    return axios.put(`/api/orders/${id}/status`, data);
};

// Hủy đơn hàng
export const cancelOrder = (id, data) => {
    return axios.put(`/api/orders/${id}/cancel`, data);
};