import { useState, useEffect, useCallback } from 'react';
import { 
    getAllProviders, 
    createProvider, 
    updateProvider, 
    deleteProvider 
} from '../api/provider';

export default function useProvider() {
    const [providers, setProviders] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    // Lấy danh sách
    const fetchProviders = useCallback(async () => {
        setLoading(true);
        try {
            const data = await getAllProviders();
            setProviders(data);
            setError(null);
        } catch (err) {
            setError(err.message || "Lỗi khi tải danh sách nhà cung cấp");
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        fetchProviders();
    }, [fetchProviders]);

    // Tạo mới
    const handleCreate = async (inputData) => {
        setLoading(true);
        try {
            const created = await createProvider(inputData);
            setProviders((prev) => [...prev, created]);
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
    const handleUpdate = async (id, inputData) => {
        setLoading(true);
        try {
            const updated = await updateProvider(id, inputData);
            setProviders((prev) =>
                prev.map(p => p.providerID === id ? updated : p)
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
    const handleDelete = async (id) => {
        setLoading(true);
        try {
            await deleteProvider(id);
            setProviders((prev) => prev.filter(p => p.providerID !== id));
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
        providers,
        loading,
        error,
        createProvider: handleCreate,
        updateProvider: handleUpdate,
        deleteProvider: handleDelete,
        refresh: fetchProviders
    };
}