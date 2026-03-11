import { useState, useEffect, useCallback, useMemo } from 'react';
import { cartApi } from '../api/cart';
import { customerCheckoutApi } from '../api/customerCheckout';
import { getImagesByVariantId } from '../api/variantImages';
import { useAuth } from '../Context/AuthProvider';
import useRefreshToken from './useRefreshToken';

const API_HOST = 'http://localhost:5000';
const IMAGE_PLACEHOLDER = 'https://via.placeholder.com/300x300?text=No+Image';

const resolveImageUrl = (url) => {
  if (!url) return '';
  return String(url).startsWith('http')
    ? String(url)
    : `${API_HOST}/${String(url).replace(/^\/+/, '')}`;
};

const enrichCartItemsImage = async (items) => {
  const safeItems = Array.isArray(items) ? items : [];

  const enriched = await Promise.all(
    safeItems.map(async (item) => {
      let imageUrl = resolveImageUrl(item?.imageUrl);

      // Fallback l?y ?nh t? API variant-images n?u cart item thi?u ?nh.
      if (!imageUrl && Number(item?.productVariantId) > 0) {
        try {
          const variantImages = await getImagesByVariantId(Number(item.productVariantId));
          const firstImage = Array.isArray(variantImages) && variantImages.length > 0 ? variantImages[0] : null;
          imageUrl = resolveImageUrl(firstImage?.url);
        } catch (err) {
          console.error('Khong the lay anh variant cho cart item:', item?.id, err);
        }
      }

      return {
        ...item,
        imageUrl: imageUrl || IMAGE_PLACEHOLDER
      };
    })
  );

  return enriched;
};

const useCart = () => {
  const { auth } = useAuth();
  const refresh = useRefreshToken();

  const [cartItems, setCartItems] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  const cartSummary = useMemo(() => {
    const selectedItems = (cartItems || []).filter((item) => item.isSelected);
    const subtotal = selectedItems.reduce((sum, item) => {
      const unitPrice = Number(item.unitPrice) || 0;
      const quantity = Number(item.quantity) || 0;
      return sum + unitPrice * quantity;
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

  const fetchCart = useCallback(async () => {
    setIsLoading(true);
    try {
      const accessToken = await getAccessToken();
      const response = await cartApi.getCart(accessToken);
      const data = response?.data || {};
      const enrichedItems = await enrichCartItemsImage(data.items);
      setCartItems(enrichedItems);
      setError(null);
    } catch (err) {
      console.error('Loi khi tai gio hang:', err);
      if (err?.response?.status === 401) {
        setError('Phien dang nhap da het han. Vui long dang nhap lai.');
        return;
      }
      setError('Khong the tai gio hang. Vui long thu lai.');
    } finally {
      setIsLoading(false);
    }
  }, [getAccessToken]);

  useEffect(() => {
    fetchCart();
  }, [fetchCart]);

  const updateQuantity = async (itemId, newQuantity) => {
    if (newQuantity < 1) return;

    setCartItems((prev) => prev.map((item) => (item.id === itemId ? { ...item, quantity: newQuantity } : item)));

    try {
      const accessToken = await getAccessToken();
      await cartApi.updateQuantity(itemId, newQuantity, accessToken);
    } catch (err) {
      console.error('Loi cap nhat so luong:', err);
      fetchCart();
    }
  };

  const toggleSelect = async (itemId) => {
    setCartItems((prev) => prev.map((item) => (item.id === itemId ? { ...item, isSelected: !item.isSelected } : item)));

    try {
      const accessToken = await getAccessToken();
      await cartApi.toggleSelect(itemId, accessToken);
    } catch (err) {
      console.error('Loi khi tick chon:', err);
      fetchCart();
    }
  };

  const removeItem = async (itemId) => {
    setCartItems((prev) => prev.filter((item) => item.id !== itemId));

    try {
      const accessToken = await getAccessToken();
      await cartApi.removeItem(itemId, accessToken);
    } catch (err) {
      console.error('Loi khi xoa mon hang:', err);
      fetchCart();
    }
  };

  const addToCart = async (productVariantId, quantity = 1) => {
    try {
      const accessToken = await getAccessToken();
      await cartApi.addToCart(productVariantId, quantity, accessToken);
      fetchCart();
      return { success: true };
    } catch (err) {
      console.error('Loi them vao gio:', err);
      return { success: false, error: err };
    }
  };

  const checkoutCod = async (orderNote = '') => {
    try {
      const accessToken = await getAccessToken();
      const response = await customerCheckoutApi.checkoutCod(accessToken, { orderNote });
      await fetchCart();
      return { success: true, data: response.data };
    } catch (err) {
      const message = err?.response?.data?.message || 'Thanh toan COD that bai. Vui long thu lai.';
      return { success: false, message, error: err };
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
    addToCart,
    checkoutCod
  };
};

export default useCart;
