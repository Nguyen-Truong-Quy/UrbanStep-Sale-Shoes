// src/api/categories.js
import axios from 'axios';

// Đổi port nếu cần
const BASE_URL = 'https://localhost:5000/api/categories'; 

// 1. Lấy danh sách
export const getAllCategories = async () => {
    const response = await axios.get(BASE_URL);
    return response.data;
};

// 2. Tạo mới
export const createCategory = async (categoryData) => {
    // Input thường chỉ cần: Name
    const response = await axios.post(BASE_URL, categoryData);
    return response.data;
};

// 3. Cập nhật
export const updateCategory = async (id, categoryData) => {
    // Input cần: CategoryID, Name, RowVersionBase64
    const response = await axios.put(`${BASE_URL}/${id}`, categoryData);
    return response.data;
};

// 4. Xóa
// Vẫn giữ logic gửi Body cho Delete giống Product vì backend dùng chung pattern
export const deleteCategory = async (id, deleteInput) => {
    // deleteInput cần: CategoryID, RowVersionBase64
    const response = await axios.delete(`${BASE_URL}/${id}`, {
        data: deleteInput 
    });
    return response.data;
};