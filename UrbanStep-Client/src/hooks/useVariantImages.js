import { useState, useCallback } from "react";
import {
  getImagesByVariantId,
  createVariantImage,
  deleteVariantImage,
} from "../api/Product/variantImages";
import notify from "../utils/notify";

const useVariantImages = () => {
  const [images, setImages] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchImages = useCallback(async (variantId) => {
    setLoading(true);
    try {
      const data = await getImagesByVariantId(variantId);
      setImages(data);
      setError(null);
    } catch (err) {
      console.error(err);
      setError("Khong the tai danh sach anh.");
    } finally {
      setLoading(false);
    }
  }, []);

  const uploadImage = async (payload) => {
    setLoading(true);
    try {
      await createVariantImage(payload);
      await fetchImages(payload.variantId);
      notify.success("Tai anh thanh cong!");
      return { success: true };
    } catch (err) {
      const msg = err.response?.data?.message || "Loi khi upload anh.";
      setError(msg);
      notify.failed(msg);
      return { success: false, message: msg };
    } finally {
      setLoading(false);
    }
  };

  const removeImage = async (id) => {
    if (!window.confirm("Ban co chac chan muon xoa anh nay?")) return;

    setLoading(true);
    try {
      await deleteVariantImage(id);
      setImages((prev) => prev.filter((img) => img.id !== id));
      notify.success("Xoa anh thanh cong!");
      return { success: true };
    } catch (err) {
      const msg = err.response?.data?.message || "Loi khi xoa anh.";
      setError(msg);
      notify.failed(msg);
      return { success: false, message: msg };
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
    removeImage,
  };
};

export default useVariantImages;
