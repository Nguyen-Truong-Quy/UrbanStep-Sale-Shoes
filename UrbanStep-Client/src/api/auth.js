import axios from '../config/axios';

export const loginApi = async (email, password) => {
    // Chỉ return promise, không xử lý lỗi ở đây để hook xử lý
    return await axios.post('/auth/login', { email, password });
};