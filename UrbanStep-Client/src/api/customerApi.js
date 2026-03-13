import axios from '../config/axios';

const customerApi = {
    // 1. Nhận thêm tham số accessToken
    getAll: async (accessToken) => {
        return await axios.get('/customers', {
            headers: {
                // 2. Gắn thẻ bài vào đây
                Authorization: `Bearer ${accessToken}`
            }
        });
    },

    getById: async (id, accessToken) => {
        return await axios.get(`/customers/${id}`, {
            headers: {
                Authorization: `Bearer ${accessToken}`
            }
        });
    },

    getByUserId: async (userId, accessToken) => {
        return await axios.get(`/customers/by-user/${userId}`, {
            headers: {
                Authorization: `Bearer ${accessToken}`
            }
        });
    },

    updateMe: async (payload, accessToken) => {
        return await axios.put('/customers/me', payload, {
            headers: {
                Authorization: `Bearer ${accessToken}`
            }
        });
    }
};

export default customerApi;
