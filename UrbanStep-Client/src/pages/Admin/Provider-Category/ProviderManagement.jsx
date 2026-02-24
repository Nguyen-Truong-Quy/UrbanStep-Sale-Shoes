import React, { useMemo, useState } from "react";
import useProvider from "../../../hooks/useProvider";

// --- MUI Components ---
import { IconButton } from "@mui/material";

// --- MUI Icons ---
import {
  Add as AddIcon,
  Search as SearchIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  Warning as WarningIcon,
  Save as SaveIcon,
  Business as BusinessIcon,
} from "@mui/icons-material";

export default function ProviderManagement() {
  const {
    providers,
    loading,
    error: apiError,
    createProvider,
    updateProvider,
    deleteProvider,
  } = useProvider();

  // giống RolesPage: form + query + uiError/uiMessage
  const [form, setForm] = useState({ id: null, providerName: "" });
  const [query, setQuery] = useState("");
  const [uiError, setUiError] = useState("");
  const [uiMessage, setUiMessage] = useState("");
  const normalizeName = (value) => value.trim().replace(/\s+/g, " ").toLowerCase();

  // stats giống RolesPage
  const stats = useMemo(() => {
    const total = providers.length;
    const filled = providers.filter((p) => (p.providerName || "").trim().length > 0).length;
    const empty = total - filled;
    return { total, filled, empty };
  }, [providers]);

  // filter giống RolesPage
  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    if (!q) return providers;
    return providers.filter((p) => (p.providerName || "").toLowerCase().includes(q));
  }, [providers, query]);

  const resetForm = () => {
    setForm({ id: null, providerName: "" });
    setUiError("");
    setUiMessage("");
  };

  const handleEdit = (item) => {
    setForm({ id: item.providerID, providerName: item.providerName || "" });
    setUiError("");
    setUiMessage("");
  };

  const handleDeleteClick = async (id) => {
    if (!window.confirm("Bạn có chắc chắn muốn xóa nhà cung cấp này không?")) return;

    const ok = await deleteProvider(id);
    if (ok) {
      setUiMessage("Đã xóa nhà cung cấp thành công.");
      if (form.id === id) resetForm();
    } else {
      setUiError("Xóa thất bại.");
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setUiError("");
    setUiMessage("");

    if (!form.providerName.trim()) {
      setUiError("Tên nhà cung cấp là bắt buộc.");
      return;
    }

    const sanitizedProviderName = form.providerName.trim().replace(/\s+/g, " ");
    const normalizedInput = normalizeName(form.providerName);
    const isDuplicatedName = providers.some(
      (provider) =>
        provider.providerID !== form.id &&
        normalizeName(provider.providerName || "") === normalizedInput
    );

    if (isDuplicatedName) {
      setUiError("Ten nha cung cap da ton tai.");
      return;
    }

    const payload = { providerName: sanitizedProviderName };
    let ok = false;

    if (form.id) {
      ok = await updateProvider(form.id, payload);
      if (ok) setUiMessage("Cập nhật thành công!");
    } else {
      ok = await createProvider(payload);
      if (ok) setUiMessage("Tạo mới thành công!");
    }

    if (ok) resetForm();
    if (!ok) setUiError("Thao tác thất bại.");
  };

  return (
    <div className="min-h-screen bg-gradient-to-b from-indigo-50 via-white to-slate-50 px-4 py-8">
      {loading && <div className="fixed top-0 left-0 w-full h-1 bg-indigo-500 animate-pulse z-50" />}

      <div className="mx-auto max-w-5xl space-y-6">
        {/* HEADER (giống RolesPage) */}
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <p className="text-xs font-semibold uppercase tracking-[0.2em] text-indigo-600">
              Provider Management
            </p>
            <h1 className="text-2xl font-bold text-slate-900">Quản lý Nhà Cung Cấp</h1>
            <p className="text-sm text-slate-600">Thiết lập và quản lý đối tác cung ứng.</p>
          </div>

          <div className="flex items-center gap-3">
            <input
              type="text"
              placeholder="Tìm tên nhà cung cấp..."
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              className="w-64 rounded-lg border border-gray-200 bg-white px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-200 shadow-sm"
            />
            <button
              onClick={resetForm}
              className="rounded-lg border border-indigo-200 bg-indigo-50 px-4 py-2 text-sm font-semibold text-indigo-700 hover:bg-indigo-100 transition shadow-sm flex items-center gap-2"
            >
              <AddIcon fontSize="small" />
              + Tạo mới
            </button>
          </div>
        </div>

        {/* STATS (giống RolesPage) */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div className="rounded-xl border border-indigo-100 bg-gradient-to-br from-indigo-50 to-white p-4 shadow-sm">
            <p className="text-sm text-slate-600">Tổng số Providers</p>
            <p className="text-3xl font-bold text-slate-900">{stats.total}</p>
          </div>
          <div className="rounded-xl border border-violet-100 bg-gradient-to-br from-violet-50 to-white p-4 shadow-sm">
            <p className="text-sm text-slate-600">Tên hợp lệ</p>
            <p className="text-3xl font-bold text-slate-900">{stats.filled}</p>
          </div>
          <div className="rounded-xl border border-slate-200 bg-gradient-to-br from-slate-50 to-white p-4 shadow-sm">
            <p className="text-sm text-slate-600">Tên trống</p>
            <p className="text-3xl font-bold text-slate-900">{stats.empty}</p>
          </div>
        </div>

        {/* MAIN GRID (giống RolesPage) */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* FORM LEFT */}
          <div className="lg:col-span-1">
            <div className="bg-white rounded-2xl shadow-sm border border-gray-200 overflow-hidden sticky top-6">
              <div className="px-5 py-4 border-b border-gray-200 bg-gradient-to-r from-indigo-50 to-white">
                <div className="flex items-center gap-3">
                  <div className="p-2 bg-indigo-100 rounded-lg">
                    <BusinessIcon className="text-indigo-600" fontSize="small" />
                  </div>
                  <div>
                    <h2 className="text-lg font-semibold text-gray-900">
                      {form.id ? "Cập nhật Provider" : "Thêm Provider mới"}
                    </h2>
                    <p className="text-xs text-gray-500">Nhập thông tin bên dưới</p>
                  </div>
                </div>
              </div>

              {(uiError || apiError) && (
                <div className="mx-5 mt-4 rounded-md bg-red-50 p-3 border border-red-200 text-red-700 text-sm flex items-center gap-2">
                  <WarningIcon fontSize="small" />
                  <span>{uiError || apiError}</span>
                </div>
              )}

              {uiMessage && (
                <div className="mx-5 mt-4 rounded-md bg-emerald-50 p-3 border border-emerald-200 text-emerald-700 text-sm">
                  {uiMessage}
                </div>
              )}

              <form onSubmit={handleSubmit} className="p-5 space-y-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Tên nhà cung cấp
                  </label>
                  <input
                    value={form.providerName}
                    onChange={(e) => setForm((f) => ({ ...f, providerName: e.target.value }))}
                    placeholder="VD: Nike Distributor..."
                    disabled={loading}
                    className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 transition-colors duration-200 disabled:bg-gray-100"
                  />
                </div>

                <div className="pt-4 border-t border-gray-200 flex items-center justify-end gap-3">
                  {form.id && (
                    <button
                      type="button"
                      onClick={resetForm}
                      className="inline-flex items-center px-4 py-2 border border-gray-300 text-sm font-medium rounded-lg text-gray-700 bg-white hover:bg-gray-50 transition-colors"
                    >
                      Hủy
                    </button>
                  )}

                  <button
                    type="submit"
                    disabled={loading}
                    className="inline-flex items-center px-6 py-2 border border-transparent text-sm font-medium rounded-lg text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none transition-colors shadow-sm disabled:opacity-50"
                  >
                    <SaveIcon fontSize="small" className="mr-2" />
                    {loading ? "Đang lưu..." : form.id ? "Lưu thay đổi" : "Lưu Provider"}
                  </button>
                </div>
              </form>
            </div>
          </div>

          {/* TABLE RIGHT */}
          <div className="lg:col-span-2">
            <div className="bg-white rounded-2xl shadow-sm border border-gray-200 overflow-hidden min-h-[400px]">
              <div className="px-5 py-4 border-b border-gray-200 flex items-center justify-between">
                <div>
                  <h3 className="text-lg font-semibold text-gray-900">Danh sách Providers</h3>
                  <p className="text-sm text-gray-500">Tổng cộng {filtered.length} nhà cung cấp</p>
                </div>
              </div>

              <div className="overflow-x-auto">
                <table className="min-w-full text-sm">
                  <thead className="bg-slate-50 text-left text-xs font-semibold uppercase text-slate-500">
                    <tr>
                      <th className="px-4 py-3">ID</th>
                      <th className="px-4 py-3">Tên nhà cung cấp</th>
                      <th className="px-4 py-3 text-right">Hành động</th>
                    </tr>
                  </thead>

                  <tbody className="divide-y divide-slate-100 text-slate-700">
                    {loading && providers.length === 0 && (
                      <tr>
                        <td colSpan="3" className="px-4 py-8 text-center text-indigo-500">
                          ⏳ Đang tải dữ liệu...
                        </td>
                      </tr>
                    )}

                    {filtered.map((item) => (
                      <tr key={item.providerID} className="hover:bg-indigo-50/40 transition-colors">
                        <td className="px-4 py-3 font-medium text-slate-500">#{item.providerID}</td>

                        <td className="px-4 py-3 font-semibold text-gray-800">
                          <div className="flex items-center gap-2">
                            <BusinessIcon fontSize="small" className="text-indigo-500" />
                            {item.providerName}
                          </div>
                        </td>

                        <td className="px-4 py-3 text-right space-x-2">
                          <IconButton size="small" onClick={() => handleEdit(item)}>
                            <EditIcon fontSize="small" />
                          </IconButton>
                          <IconButton size="small" onClick={() => handleDeleteClick(item.providerID)}>
                            <DeleteIcon fontSize="small" color="error" />
                          </IconButton>
                        </td>
                      </tr>
                    ))}

                    {!loading && filtered.length === 0 && (
                      <tr>
                        <td colSpan="3" className="px-4 py-12 text-center text-slate-500">
                          Không tìm thấy nhà cung cấp nào.
                        </td>
                      </tr>
                    )}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
