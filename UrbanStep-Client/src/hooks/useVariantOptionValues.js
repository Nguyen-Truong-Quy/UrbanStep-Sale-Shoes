// src/hooks/useVariantOptionValues.js
import { useCallback, useEffect, useMemo, useState } from "react";
import { useAuth } from "../Context/AuthProvider";
import variantOptionValuesApi from "../api/variantOptionValues";

const useVariantOptionValues = (initialVariantId = null) => {
  const { auth } = useAuth();
  const token = auth?.accessToken;

  const [variantId, setVariantId] = useState(initialVariantId);
  const [items, setItems] = useState([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState(null);

  const canCall = useMemo(() => !!token, [token]);

  const refreshByVariantId = useCallback(
    async (vId = variantId) => {
      if (!canCall || !vId) return;
      setIsLoading(true);
      setError(null);
      try {
        const res = await variantOptionValuesApi.getByVariantId(vId, token);
        setItems(res.data || []);
      } catch (e) {
        console.error(e);
        setError("Không thể tải Variant Option Values theo VariantId.");
      } finally {
        setIsLoading(false);
      }
    },
    [canCall, token, variantId]
  );

  // Auto load nếu có variantId
  useEffect(() => {
    if (variantId) refreshByVariantId(variantId);
  }, [variantId, refreshByVariantId]);

  const getByKey = useCallback(
    async (vId, optionalValueId) => {
      if (!canCall) return null;
      const res = await variantOptionValuesApi.getByCompositeKey(
        vId,
        optionalValueId,
        token
      );
      return res.data;
    },
    [canCall, token]
  );

  const create = useCallback(
    async (payload) => {
      if (!canCall) return { success: false, message: "Chưa đăng nhập." };
      try {
        const res = await variantOptionValuesApi.create(payload, token);
        // Sau khi tạo, refresh list theo variantId của payload (nếu có)
        const vId = payload?.variantId ?? variantId;
        if (vId) await refreshByVariantId(vId);
        return { success: true, data: res.data };
      } catch (e) {
        return {
          success: false,
          message: e?.response?.data?.message || "Lỗi khi tạo.",
        };
      }
    },
    [canCall, token, variantId, refreshByVariantId]
  );

  const updateVariantIdById = useCallback(
    async (id, newVariantId) => {
      if (!canCall) return { success: false, message: "Chưa đăng nhập." };
      try {
        const res = await variantOptionValuesApi.updateVariantIdById(
          id,
          Number(newVariantId),
          token
        );
        // refresh theo variantId hiện tại hoặc newVariantId
        await refreshByVariantId(newVariantId || variantId);
        return { success: true, data: res.data };
      } catch (e) {
        return {
          success: false,
          message: e?.response?.data?.message || "Lỗi khi cập nhật.",
        };
      }
    },
    [canCall, token, variantId, refreshByVariantId]
  );

  const deleteById = useCallback(
    async (id) => {
      if (!canCall) return { success: false, message: "Chưa đăng nhập." };
      try {
        await variantOptionValuesApi.deleteById(id, token);
        // refresh list
        await refreshByVariantId(variantId);
        return { success: true };
      } catch (e) {
        return {
          success: false,
          message: e?.response?.data?.message || "Lỗi khi xóa.",
        };
      }
    },
    [canCall, token, variantId, refreshByVariantId]
  );

  return {
    variantId,
    setVariantId,

    items,
    isLoading,
    error,

    refreshByVariantId,
    getByKey,
    create,
    updateVariantIdById,
    deleteById,
  };
};

export default useVariantOptionValues;
