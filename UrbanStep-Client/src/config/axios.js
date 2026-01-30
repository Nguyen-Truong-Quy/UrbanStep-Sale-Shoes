import axios from 'axios';

export default axios.create({
    baseURL: 'http://localhost:5000/api', // Đổi port theo Backend của bạn
    headers: { 'Content-Type': 'application/json' },
    withCredentials: true // QUAN TRỌNG: Để nhận/gửi Cookie Refresh Token
});