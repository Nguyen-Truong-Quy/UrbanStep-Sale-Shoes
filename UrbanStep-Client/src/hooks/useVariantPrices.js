import { useState, useCallback } from 'react';
import variantPricesApi from '../api/variantPrices';
import { toast } from 'react-toastify';

const useVariantPrices = () => {
    const [loading, setLoading] = useState(false);
    const [priceConfig, setPriceConfig] = useState(null);
    const [calculatedData, setCalculatedData] = useState(null);
    
    // --- STATE MỚI: Danh sách lịch sử giá ---
    const [priceHistory, setPriceHistory] = useState([]);

    // Lấy thông tin cấu hình (ít dùng nếu chỉ Create)
    const fetchPriceConfig = useCallback(async (id) => {
        setLoading(true);
        try {
            const res = await variantPricesApi.getById(id);
            setPriceConfig(res.data);
        } catch (error) {
            console.error(error);
        } finally {
            setLoading(false);
        }
    }, []);

    // Lấy giá preview (đã tính toán)
    const fetchCalculatedPrice = useCallback(async (variantPriceId) => {
        try {
            const res = await variantPricesApi.getCalculatedPrice(variantPriceId);
            setCalculatedData(res.data || res); 
        } catch (error) {
            console.error("Lỗi tính giá:", error);
        }
    }, []);

    const fetchCalculatedPriceByRank = useCallback(async (variantPriceId, rank) => {
        const res = await variantPricesApi.getCalculatedPrice(variantPriceId, { rank });
        return res.data || res;
    }, []);

    // --- HÀM MỚI: Load danh sách giá ---
    const fetchPriceHistory = useCallback(async (variantId) => {
        setLoading(true);
        try {
            const res = await variantPricesApi.getAllByVariantId(variantId);
            // API trả về list, gán vào state
            setPriceHistory(Array.isArray(res.data) ? res.data : []);
        } catch (error) {
            console.error("Lỗi tải lịch sử giá:", error);
        } finally {
            setLoading(false);
        }
    }, []);

    const createPrice = async (payload) => {
        setLoading(true);
        try {
            const res = await variantPricesApi.create(payload);
            toast.success("Thiết lập giá thành công!");
            
            // --- QUAN TRỌNG: Load lại danh sách ngay sau khi tạo ---
            if (payload.variantId) {
                await fetchPriceHistory(payload.variantId);
            }
            
            return { success: true, data: res.data || res };
        } catch (error) {
            const msg = error.response?.data?.message || "Lỗi khi tạo giá";
            toast.error(msg);
            return { success: false, message: msg };
        } finally {
            setLoading(false);
        }
    };

    const updatePrice = async (payload) => {
        setLoading(true);
        try {
            await variantPricesApi.update(payload);
            toast.success("Cập nhật giá thành công!");
            return { success: true };
        } catch (error) {
            toast.error("Lỗi cập nhật giá");
            return { success: false };
        } finally {
            setLoading(false);
        }
    };

    // --- HÀM MỚI: Xóa giá ---
    const deletePrice = async (id, variantId) => {
        if(!window.confirm("Bạn có chắc muốn xóa cấu hình giá này?")) return;
        setLoading(true);
        try {
            await variantPricesApi.delete(id);
            toast.success("Đã xóa giá!");
            // Load lại danh sách sau khi xóa
            await fetchPriceHistory(variantId); 
        } catch (error) {
            toast.error("Xóa thất bại");
        } finally {
            setLoading(false);
        }
    };

    return {
        loading,
        priceConfig,
        calculatedData,
        priceHistory,       // Trả về state danh sách
        fetchCalculatedPrice,
        fetchCalculatedPriceByRank,
        fetchPriceHistory,  // Trả về hàm load danh sách
        createPrice,
        updatePrice,
        deletePrice         // Trả về hàm xóa
    };
};

export default useVariantPrices;
