// src/api/accounts.js
import axios from 'axios';

// Đổi port 7000 thành port thực tế của Backend C# bạn đang chạy (xem trong launchSettings.json)
const BASE_URL = 'https://localhost:7000/api/accounts'; 

// 1. Lấy danh sách (Controller: [HttpGet])
export const getAllAccounts = async () => {
    const response = await axios.get(BASE_URL);
    return response.data;
};

// 2. Tạo mới (Controller: [HttpPost])
// ĐÂY LÀ HÀM BẠN ĐANG BỊ THIẾU
export const createAccount = async (accountData) => {
    const response = await axios.post(BASE_URL, accountData);
    return response.data;
};

// 3. Cập nhật (Controller: [HttpPut("{id:int}")])
export const updateAccount = async (id, accountData) => {
    const response = await axios.put(`${BASE_URL}/${id}`, accountData);
    return response.data;
};

// 4. Xóa (Controller: [HttpDelete("{id:int}")])
export const deleteAccount = async (id) => {
    const response = await axios.delete(`${BASE_URL}/${id}`);
    return response.data;
};