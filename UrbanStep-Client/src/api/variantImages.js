// src/api/variantImages.js
import axios from 'axios';

// Đổi port 5000/7000 tùy vào cấu hình backend của bạn
const BASE_URL = 'http://localhost:5000/api/variant-images'; 

// 1. Lấy danh sách ảnh theo VariantId
export const getImagesByVariantId = async (variantId) => {
    // Gọi endpoint: GET /api/variant-images/by-variant/{variantId}
    const response = await axios.get(`${BASE_URL}/by-variant/${variantId}`);
    return response.data;
};

// 2. Upload ảnh mới (Quan trọng: Dùng FormData)
export const createVariantImage = async (data) => {
    // data bao gồm: { variantId, imageFile, sortOrder, descriptionImg }
    
    const formData = new FormData();
    formData.append('VariantId', data.variantId);
    
    // Backend yêu cầu ImageFile (IFormFile)
    if (data.imageFile) {
        formData.append('ImageFile', data.imageFile);
    }
    
    formData.append('SortOrder', data.sortOrder || 0);
    formData.append('DescriptionImg', data.descriptionImg || '');
    
    // Header 'Content-Type': 'multipart/form-data' thường axios tự set khi thấy FormData
    // nhưng khai báo rõ ràng để đảm bảo
    const response = await axios.post(BASE_URL, formData, {
        headers: {
            'Content-Type': 'multipart/form-data',
        },
    });
    return response.data;
};

// 3. Xóa ảnh
export const deleteVariantImage = async (id) => {
    const response = await axios.delete(`${BASE_URL}/${id}`);
    return response.data;
};

// 4. Cập nhật thông tin ảnh (nếu cần)
export const updateVariantImage = async (id, data) => {
    const response = await axios.put(`${BASE_URL}/${id}`, data);
    return response.data;
};