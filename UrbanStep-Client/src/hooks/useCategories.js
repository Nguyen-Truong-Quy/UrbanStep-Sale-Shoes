// src/hooks/useCategories.js
import { useState, useEffect, useCallback } from 'react';
import { 
    getAllCategories, 
    createCategory, 
    updateCategory, 
    deleteCategory 
} from '../api/categories';

export default function useCategories() {
    const [categories, setCategories] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    // Lấy danh sách
    const fetchCategories = useCallback(async () => {
        setLoading(true);
        try {
            const data = await getAllCategories();
            setCategories(data);
            setError(null);
        } catch (err) {
            setError(err.message || "Lỗi khi tải danh mục");
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        fetchCategories();
    }, [fetchCategories]);

    // Tạo mới
    const handleCreate = async (newCategory) => {
        setLoading(true);
        try {
            const created = await createCategory(newCategory);
            setCategories((prev) => [...prev, created]);
            return true;
        } catch (err) {
            const msg = err.response?.data?.message || err.message;
            setError(msg);
            return false;
        } finally {
            setLoading(false);
        }
    };

    // Cập nhật
    const handleUpdate = async (id, updateData) => {
        setLoading(true);
        try {
            const updated = await updateCategory(id, updateData);
            // Cập nhật item trong list dựa trên categoryID
            setCategories((prev) => 
                prev.map(c => c.categoryID === id ? updated : c)
            );
            return true;
        } catch (err) {
            const msg = err.response?.data?.message || err.message;
            setError(msg);
            return false;
        } finally {
            setLoading(false);
        }
    };

    // Xóa
    const handleDelete = async (id, rowVersionBase64) => {
        setLoading(true);
        try {
            const deleteInput = {
                categoryID: id,
                rowVersionBase64: rowVersionBase64
            };
            
            await deleteCategory(id, deleteInput);

            setCategories((prev) => prev.filter(c => c.categoryID !== id));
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
        categories,
        loading,
        error,
        createCategory: handleCreate,
        updateCategory: handleUpdate,
        deleteCategory: handleDelete,
        refresh: fetchCategories
    };
}