import axios from '../config/axios';

export const loginApi = async (userName, password) => {
    // Chỉ return promise, không xử lý lỗi ở đây để hook xử lý
    return await axios.post('/auth/login', { userName, password });
};

export const registerApi = async (data) => {
    // data bao gồm: UserName, Email, Password, phone, address, Date...
    return await axios.post('/auth/Register', data);
};


// api/auth.js
export const googleLoginApi = async (idToken) => {
    // Truyền idToken xuống backend theo đúng DTO GoogleLoginRequest
    return await axios.post('/auth/google-login', { idToken });
};

export const facebookLoginAPI = async (accessToken) => {
    return await axios.post('/auth/login-facebook', { accessToken });
};

export const logoutApi = async () => {
    return await axios.post('/auth/logout');
};

export const facebookLoginAPI = async (accessToken) => {
    return await axios.post('/auth/login-facebook', { accessToken });
};