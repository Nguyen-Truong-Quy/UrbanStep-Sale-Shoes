import axios from '../config/axios';

export const loginApi = async (email, password) => {
    // Chỉ return promise, không xử lý lỗi ở đây để hook xử lý
    return await axios.post('/auth/login', { email, password });
};

export const registerApi = async (data) => {
    // data bao gồm: UserName, Email, Password, phone, address, Date...
    return await axios.post('/auth/Register', data);
};