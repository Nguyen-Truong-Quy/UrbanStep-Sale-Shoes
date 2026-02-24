import { useState, useEffect, useCallback } from 'react';
import { cartApi } from '../api/cart';


const useCart = () => {
    const [cartItems, setCartItems] = useState([]);
    const [cartSummary, setCartSummary] = useState({
        subtotal: 0,
        discountTotal: 0,
        shippingFee: 0,
        grandTotal: 0
    });
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState(null);

    // Hàm tải giỏ hàng từ server
    const fetchCart = useCallback(async () => {
        setIsLoading(true);
        try {
            const response = await cartApi.getCart();
            // Hứng mảng danh sách sản phẩm
            setCartItems(response.data || []); 

            // Hứng phần tổng tiền từ DTO C# trả về
            setCartSummary({
                subtotal: response.data.subtotal || 0,
                discountTotal: response.data.discountTotal || 0,
                shippingFee: response.data.shippingFee || 0,
                grandTotal: response.data.grandTotal || 0
            });
            setError(null);
        } catch (err) {
            console.error("Lỗi khi tải giỏ hàng:", err);
            setError("Không thể tải giỏ hàng. Vui lòng thử lại.");
        } finally {
            setIsLoading(false);
        }
    }, []);

    // Tự động fetch giỏ hàng khi hook được gọi lần đầu
    useEffect(() => {
        fetchCart();
    }, [fetchCart]);

    // Gọi API: PATCH /items/{itemId}
    const updateQuantity = async (itemId, newQuantity) => {
        if (newQuantity < 1) return;
        
        // Optimistic UI: Đổi số lượng trên UI ngay lập tức cho mượt
        setCartItems(prev => prev.map(item => 
            item.id === itemId ? { ...item, quantity: newQuantity } : item
        ));

        try {
            await cartApi.updateQuantity(itemId, newQuantity);
        } catch (err) {
            console.error("Lỗi cập nhật số lượng:", err);
            fetchCart(); // Nếu API lỗi thì rollback lại data cũ từ server
        }
    };

    // Gọi API: PATCH /items/{itemId}/toggle
    const toggleSelect = async (itemId) => {
        // Optimistic UI: Tick checkbox ngay lập tức
        setCartItems(prev => prev.map(item => 
            item.id === itemId ? { ...item, isSelected: !item.isSelected } : item
        ));

        try {
            await cartApi.toggleSelect(itemId);
        } catch (err) {
            console.error("Lỗi khi tick chọn:", err);
            fetchCart();
        }
    };

    // Gọi API: DELETE /items/{itemId}
    const removeItem = async (itemId) => {
        // Optimistic UI: Xóa mất hút trên UI 
        setCartItems(prev => prev.filter(item => item.id !== itemId));

        try {
            await cartApi.removeItem(itemId);
        } catch (err) {
            console.error("Lỗi khi xóa món hàng:", err);
            fetchCart();
        }
    };

    // Gọi API: POST /items (Hàm này bạn sẽ import vào trang ProductDetail.jsx để xài)
    const addToCart = async (productVariantId, quantity = 1) => {
        try {
            await cartApi.addToCart(productVariantId, quantity);
            fetchCart(); // Gọi lại để lấy ID mới nhất của CartItem
            return { success: true };
        } catch (err) {
            console.error("Lỗi thêm vào giỏ:", err);
            return { success: false, error: err };
        }
    };

    return {
        cartItems,
        cartSummary,
        isLoading,
        error,
        fetchCart,
        updateQuantity,
        toggleSelect,
        removeItem,
        addToCart
    };
};

export default useCart;