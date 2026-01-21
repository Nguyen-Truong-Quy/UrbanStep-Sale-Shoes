// src/api/products.js
import axios from 'axios';

const BASE_URL = 'http://localhost:5000/api/products'; 

// 1. Lấy danh sách
export const getAllProducts = async () => {
    const response = await axios.get(BASE_URL);
    return response.data;
};

// 2. Tạo mới
export const createProduct = async (productData) => {
    // Input cần: Name, Price, AccessoriesID
    const response = await axios.post(BASE_URL, productData);
    return response.data;
};

// 3. Cập nhật
export const updateProduct = async (id, productData) => {
    // Input cần: ProductID, Name, Price, RowVersionBase64
    const response = await axios.put(`${BASE_URL}/${id}`, productData);
    return response.data;
};

// 4. Xóa
export const deleteProduct = async (id, deleteInput) => {
    // deleteInput cần: ProductID, RowVersionBase64
    const response = await axios.delete(`${BASE_URL}/${id}`, {
        data: deleteInput 
    });
    return response.data;
};