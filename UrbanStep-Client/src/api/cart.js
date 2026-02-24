import axios from 'axios';
const BASE_URL = '/api/v1/cart';

export const cartApi = {
    // Lấy toàn bộ giỏ hàng 
    getCart: () => {
        return axios.get(`${BASE_URL}`);
    },

    // 1. Thêm vào giỏ (AddToCart_UC)
    addToCart: (productVariantId, quantity) => {
        // Body gửi lên khớp với AddToCartDto
        return axios.post(`${BASE_URL}/items`, { productVariantId, quantity });
    },

    // 2. Cập nhật số lượng (UpdateCartItemQuantityUC)
    updateQuantity: (itemId, quantity) => {
        // Dùng PATCH theo đúng chuẩn Controller của bạn
        return axios.patch(`${BASE_URL}/items/${itemId}`, { quantity });
    },

    // 3. Tick chọn sản phẩm (ToggleCartItemSelectedUC)
    toggleSelect: (itemId) => {
        // Dùng PATCH
        return axios.patch(`${BASE_URL}/items/${itemId}/toggle`);
    },

    // 4. Xóa sản phẩm khỏi giỏ (RemoveCartItemUC)
    removeItem: (itemId) => {
        // Dùng DELETE
        return axios.delete(`${BASE_URL}/items/${itemId}`);
    }
};