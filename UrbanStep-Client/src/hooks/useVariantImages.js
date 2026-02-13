// src/hooks/useVariantImages.js
import { useState, useCallback } from 'react';
import { 
    getImagesByVariantId, 
    createVariantImage, 
    deleteVariantImage 
} from '../api/variantImages';

const useVariantImages = () => {
    const [images, setImages] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    // Hàm lấy danh sách ảnh
    const fetchImages = useCallback(async (variantId) => {
        setLoading(true);
        try {
            const data = await getImagesByVariantId(variantId);
            setImages(data);
            setError(null);
        } catch (err) {
            console.error(err);
            setError("Không thể tải danh sách ảnh.");
        } finally {
            setLoading(false);
        }
    }, []);

    // Hàm upload ảnh
    const uploadImage = async (payload) => {
        setLoading(true);
        try {
            await createVariantImage(payload);
            // Sau khi upload thành công, load lại danh sách ảnh ngay lập tức
            await fetchImages(payload.variantId);
            return { success: true };
        } catch (err) {
            const msg = err.response?.data?.message || "Lỗi khi upload ảnh.";
            setError(msg);
            return { success: false, message: msg };
        } finally {
            setLoading(false);
        }
    };

    // Hàm xóa ảnh
    const removeImage = async (id, variantId) => {
        if (!window.confirm("Bạn có chắc chắn muốn xóa ảnh này?")) return;

        setLoading(true);
        try {
            await deleteVariantImage(id);
            // Cập nhật lại UI bằng cách lọc bỏ ảnh vừa xóa (nhanh hơn gọi API lại)
            setImages(prev => prev.filter(img => img.id !== id));
            return { success: true };
        } catch (err) {
            setError("Lỗi khi xóa ảnh.");
            return { success: false };
        } finally {
            setLoading(false);
        }
    };

    return {
        images,
        loading,
        error,
        fetchImages,
        uploadImage,
        removeImage
    };
};

export default useVariantImages;