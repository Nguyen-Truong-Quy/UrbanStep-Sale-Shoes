import { useState, useCallback } from "react";

//fetch API product-Variant
import productVariantsApi from "../api/productVariants";

const useProductVariants = () => {
  const [variants, setVariants] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  // Hàm lấy danh sách biến thể (thường dựa theo ProductId)
  const fetchVariants = useCallback(async (productId) => {
    setLoading(true);
    setError(null);
    try {
      const response = await productVariantsApi.getAll(productId);
      // Dữ liệu trả về từ API C# (Ok(result))
      setVariants(response.data);
    } catch (err) 
    {
      console.error("Lỗi khi tải danh sách variant:", err);
      setError(err.response?.data?.message || "Không thể tải dữ liệu.");
    } finally {
      setLoading(false);
    }
  }, []);

  // Hàm tạo mới
  const createVariant = async (data) => {
    setLoading(true);
    try {
      await productVariantsApi.create(data);
      // Sau khi tạo thành công, reload lại danh sách của product đó
      await fetchVariants(data.productId);
      return { success: true };
    } catch (err) {
      const msg = err.response?.data?.message || "Tạo thất bại";
      setError(msg);
      return { success: false, message: msg };
    } finally {
      setLoading(false);
    }
  };

  // Tạo hàng loạt biến thể cho 1 sản phẩm (ví dụ size 35-44)
  const createVariantsBulk = async (items, productId) => {
    if (!Array.isArray(items) || items.length === 0) {
      return { success: false, created: 0, failed: [], message: "Không có biến thể để tạo." };
    }

    setLoading(true);
    setError(null);

    const failed = [];
    let created = 0;

    try {
      for (const item of items) {
        try {
          await productVariantsApi.create(item);
          created += 1;
        } catch (err) {
          failed.push({
            item,
            message: err.response?.data?.message || "Tạo biến thể thất bại",
          });
        }
      }

      // Reload lại list 1 lần sau khi xử lý xong toàn bộ
      await fetchVariants(productId);

      const success = failed.length === 0;
      if (!success) {
        setError(`Đã tạo ${created}/${items.length} biến thể. Một số biến thể bị lỗi.`);
      }

      return { success, created, failed };
    } finally {
      setLoading(false);
    }
  };

  // Hàm cập nhật
  const updateVariant = async (id, data) => {
    setLoading(true);
    try {
      await productVariantsApi.update(id, data);
      await fetchVariants(data.productId); // Reload lại list
      return { success: true };
    } catch (err) {
      const msg = err.response?.data?.message || "Cập nhật thất bại";
      setError(msg);
      return { success: false, message: msg };
    } finally {
      setLoading(false);
    }
  };

  // Hàm xóa
  const deleteVariant = async (id, currentProductId) => {
    if (!window.confirm("Bạn có chắc chắn muốn xóa biến thể này?")) return;
    
    setLoading(true);
    try {
      await productVariantsApi.delete(id);
      // Xóa xong thì reload lại list
      await fetchVariants(currentProductId);
      return { success: true };
    } catch (err) {
      const msg = err.response?.data?.message || "Xóa thất bại";
      setError(msg);
      alert(msg);
    } finally {
      setLoading(false);
    }
  };

  return {
    variants,
    loading,
    error,
    fetchVariants,
    createVariant,
    createVariantsBulk,
    updateVariant,
    deleteVariant,
  };
};

export default useProductVariants;
