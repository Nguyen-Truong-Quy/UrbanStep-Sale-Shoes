import { useState, useEffect, useCallback } from "react";
import {
  getAllProviders,
  createProvider,
  updateProvider,
  deleteProvider,
} from "../api/provider";
import notify from "../utils/notify";

export default function useProvider() {
  const [providers, setProviders] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const fetchProviders = useCallback(async () => {
    setLoading(true);
    try {
      const data = await getAllProviders();
      setProviders(data);
      setError(null);
    } catch (err) {
      setError(err.message || "Loi khi tai danh sach nha cung cap");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchProviders();
  }, [fetchProviders]);

  const handleCreate = async (inputData) => {
    setLoading(true);
    try {
      const created = await createProvider(inputData);
      setProviders((prev) => [...prev, created]);
      setError(null);
      notify.success("Tao nha cung cap thanh cong!");
      return true;
    } catch (err) {
      const msg = err.response?.data?.message || err.message || "Tao nha cung cap that bai.";
      setError(msg);
      notify.failed(msg);
      return false;
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (id, inputData) => {
    setLoading(true);
    try {
      const updated = await updateProvider(id, inputData);
      setProviders((prev) => prev.map((p) => (p.providerID === id ? updated : p)));
      setError(null);
      notify.success("Cap nhat nha cung cap thanh cong!");
      return true;
    } catch (err) {
      const msg = err.response?.data?.message || err.message || "Cap nhat nha cung cap that bai.";
      setError(msg);
      notify.failed(msg);
      return false;
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id) => {
    setLoading(true);
    try {
      await deleteProvider(id);
      setProviders((prev) => prev.filter((p) => p.providerID !== id));
      setError(null);
      notify.success("Xoa nha cung cap thanh cong!");
      return true;
    } catch (err) {
      const msg = err.response?.data?.message || err.message || "Xoa nha cung cap that bai.";
      setError(msg);
      notify.failed(msg);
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
    refresh: fetchProviders,
  };
}
