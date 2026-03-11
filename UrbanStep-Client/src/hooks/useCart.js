import { useState, useEffect, useCallback, useMemo } from 'react';
import { cartApi } from '../api/cart';
import { useAuth } from '../Context/AuthProvider';
import useRefreshToken from './useRefreshToken';


const useCart = () => {
    const { auth } = useAuth();
    const refresh = useRefreshToken();

    const [cartItems, setCartItems] = useState([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState(null);

    const cartSummary = useMemo(() => {
        const selectedItems = (cartItems || []).filter(item => item.isSelected);
        const subtotal = selectedItems.reduce((sum, item) => {
            const unitPrice = Number(item.unitPrice) || 0;
            const quantity = Number(item.quantity) || 0;
            return sum + (unitPrice * quantity);
        }, 0);

        return {
            subtotal,
            discountTotal: 0,
            shippingFee: 0,
            grandTotal: subtotal
        };
    }, [cartItems]);

    const getAccessToken = useCallback(async () => {
        if (auth?.accessToken) return auth.accessToken;
        const refreshed = await refresh();
        return refreshed?.accessToken || '';
    }, [auth?.accessToken, refresh]);

    // Hàm tải giỏ hàng từ server
    const fetchCart = useCallback(async () => {
        setIsLoading(true);
        try {
            const accessToken = await getAccessToken();
            const response = await cartApi.getCart(accessToken);
            const data = response?.data || {};
            // Hứng mảng danh sách sản phẩm
            setCartItems(Array.isArray(data.items) ? data.items : []); 
            setError(null);
        } catch (err) {
            console.error("Lỗi khi tải giỏ hàng:", err);
            if (err?.response?.status === 401) {
                setError("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");
                return;
            }
            setError("Không thể tải giỏ hàng. Vui lòng thử lại.");
        } finally {
            setIsLoading(false);
        }
    }, [getAccessToken]);

    // Tự động fetch giỏ hàng khi hook được gọi lần đầu
    useEffect(() => {
        fetchCart();
    }, [fetchCart]);

    // Gọi API: PATCH /items/{itemId}
    const updateQuantity = async (itemId, newQuantity) => {
        if (newQuantity < 1) return;
        
        // Optimistic UI: Đổi số lượng trên UI ngay lập tức cho mượt
        setCartItems(prev => {
            return prev.map(item =>
                item.id === itemId ? { ...item, quantity: newQuantity } : item
            );
        });

        try {
            const accessToken = await getAccessToken();
            await cartApi.updateQuantity(itemId, newQuantity, accessToken);
        } catch (err) {
            console.error("Lỗi cập nhật số lượng:", err);
            fetchCart(); // Nếu API lỗi thì rollback lại data cũ từ server
        }
    };

    // Gọi API: PATCH /items/{itemId}/toggle
    const toggleSelect = async (itemId) => {
        // Optimistic UI: Tick checkbox ngay lập tức
        setCartItems(prev => {
            return prev.map(item =>
                item.id === itemId ? { ...item, isSelected: !item.isSelected } : item
            );
        });

        try {
            const accessToken = await getAccessToken();
            await cartApi.toggleSelect(itemId, accessToken);
        } catch (err) {
            console.error("Lỗi khi tick chọn:", err);
            fetchCart();
        }
    };

    // Gọi API: DELETE /items/{itemId}
    const removeItem = async (itemId) => {
        // Optimistic UI: Xóa mất hút trên UI 
        setCartItems(prev => {
            return prev.filter(item => item.id !== itemId);
        });

        try {
            const accessToken = await getAccessToken();
            await cartApi.removeItem(itemId, accessToken);
        } catch (err) {
            console.error("Lỗi khi xóa món hàng:", err);
            fetchCart();
        }
    };

    // Gọi API: POST /items (Hàm này bạn sẽ import vào trang ProductDetail.jsx để xài)
    const addToCart = async (productVariantId, quantity = 1) => {
        try {
            const accessToken = await getAccessToken();
            await cartApi.addToCart(productVariantId, quantity, accessToken);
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
