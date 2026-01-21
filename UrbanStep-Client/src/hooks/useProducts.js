// src/hooks/useProducts.js
import { useState, useEffect, useCallback } from 'react';
import { 
    getAllProducts, 
    createProduct, 
    updateProduct, 
    deleteProduct 
} from '../api/products';

export default function useProducts() {
    const [products, setProducts] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    // Dùng useCallback để tránh tạo lại hàm khi re-render
    const fetchProducts = useCallback(async () => {
        setLoading(true);
        try {
            const data = await getAllProducts();
            setProducts(data);
            setError(null);
        } catch (err) {
            setError(err.message || "Lỗi khi tải danh sách");
        } finally {
            setLoading(false);
        }
    }, []);

    // Load danh sách lần đầu
    useEffect(() => {
        fetchProducts();
    }, [fetchProducts]);

    // Xử lý Tạo mới
    const handleCreate = async (newProduct) => {
        setLoading(true);
        try {
            // Backend trả về object vừa tạo (CreatedAtAction)
            const created = await createProduct(newProduct);
            
            // Cập nhật list ngay lập tức
            setProducts((prev) => [...prev, created]);
            return true;
        } catch (err) {
            // Lấy message lỗi từ backend trả về (nếu có)
            const msg = err.response?.data?.message || err.message;
            setError(msg);
            return false;
        } finally {
            setLoading(false);
        }
    };

    // Xử lý Cập nhật
    const handleUpdate = async (id, updateData) => {
        setLoading(true);
        try {
            const updated = await updateProduct(id, updateData);
            
            // Cập nhật item trong list
            setProducts((prev) => 
                prev.map(p => p.productID === id ? updated : p)
            );
            return true;
        } catch (err) {
            const msg = err.response?.data?.message || err.response?.data || err.message;
            setError(msg); // Ví dụ: RowVersion mismatch
            return false;
        } finally {
            setLoading(false);
        }
    };

    // Xử lý Xóa
    const handleDelete = async (id, rowVersionBase64) => {
        setLoading(true);
        try {
            const deleteInput = {
                productID: id,
                rowVersionBase64: rowVersionBase64
            };
            
            await deleteProduct(id, deleteInput);

            // Xóa item khỏi list UI
            setProducts((prev) => prev.filter(p => p.productID !== id));
            return true;
        } catch (err) {
            const msg = err.response?.data?.message || err.message;
            setError(msg);
            return false;
        } finally {
            setLoading(false);
        }
    };

    return {
        products,
        loading,
        error,
        createProduct: handleCreate,
        updateProduct: handleUpdate,
        deleteProduct: handleDelete,
        refresh: fetchProducts
    };
}