import React, { useMemo, useState } from "react";

const seedCategories = [
  { id: 1, name: "Áo thun", status: "active", createdAt: "2024-12-01" },
  { id: 2, name: "Giày thể thao", status: "active", createdAt: "2024-12-03" },
  { id: 3, name: "Phụ kiện", status: "draft", createdAt: "2024-12-05" },
];

const statusTone = {
  active: "bg-emerald-100 text-emerald-700",
  draft: "bg-amber-100 text-amber-700",
  archived: "bg-slate-100 text-slate-700",
};

export default function CategoryPage() {
  const [categories, setCategories] = useState(seedCategories);
  const [form, setForm] = useState({ id: null, name: "", status: "active" });
  const [query, setQuery] = useState("");
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  const stats = useMemo(() => {
    const total = categories.length;
    const active = categories.filter((c) => c.status === "active").length;
    const draft = categories.filter((c) => c.status === "draft").length;
    return { total, active, draft };
  }, [categories]);

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    if (!q) return categories;
    return categories.filter((c) => c.name.toLowerCase().includes(q));
  }, [categories, query]);

  const resetForm = () => {
    setForm({ id: null, name: "", status: "active" });
    setError("");
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    setError("");
    setMessage("");

    if (!form.name.trim()) {
      setError("Tên danh mục là bắt buộc.");
      return;
    }

    if (form.id) {
      setCategories((prev) =>
        prev.map((c) =>
          c.id === form.id ? { ...c, name: form.name.trim(), status: form.status } : c
        )
      );
      setMessage("Đã cập nhật danh mục.");
    } else {
      const nextId = categories.length ? Math.max(...categories.map((c) => c.id)) + 1 : 1;
      setCategories((prev) => [
        { id: nextId, name: form.name.trim(), status: form.status, createdAt: new Date().toISOString().slice(0, 10) },
        ...prev,
      ]);
      setMessage("Đã tạo danh mục mới.");
    }

    resetForm();
  };

  const handleEdit = (cat) => {
    setForm({ id: cat.id, name: cat.name, status: cat.status });
    setMessage("");
    setError("");
  };

  const handleDelete = (id) => {
    setCategories((prev) => prev.filter((c) => c.id !== id));
    setMessage("Đã xóa danh mục.");
    if (form.id === id) resetForm();
  };

  return (
    <div className="min-h-screen bg-gradient-to-b from-green-50 via-white to-slate-50 px-4 py-8">
      <div className="mx-auto max-w-5xl space-y-6">
        {/* Header */}
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <p className="text-xs font-semibold uppercase tracking-[0.2em] text-emerald-600">Category</p>
            <h1 className="text-2xl font-bold text-slate-900">CRUD danh mục</h1>
            <p className="text-sm text-slate-600">Thêm, sửa, xóa danh mục sản phẩm.</p>
          </div>
          <div className="flex items-center gap-3">
            <input
              type="text"
              placeholder="Tìm nhanh..."
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              className="w-64 rounded-lg border border-gray-200 bg-white px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-emerald-200"
            />
            <button
              onClick={resetForm}
              className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-sm font-semibold text-emerald-700 hover:bg-emerald-100 transition"
            >
              Tạo mới
            </button>
          </div>
        </div>

        {/* Stats */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div className="rounded-xl border border-emerald-100 bg-gradient-to-br from-emerald-50 to-white p-4 shadow-sm">
            <p className="text-sm text-slate-600">Tổng danh mục</p>
            <p className="text-3xl font-bold text-slate-900">{stats.total}</p>
          </div>
          <div className="rounded-xl border border-blue-100 bg-gradient-to-br from-blue-50 to-white p-4 shadow-sm">
            <p className="text-sm text-slate-600">Đang hoạt động</p>
            <p className="text-3xl font-bold text-slate-900">{stats.active}</p>
          </div>
          <div className="rounded-xl border border-amber-100 bg-gradient-to-br from-amber-50 to-white p-4 shadow-sm">
            <p className="text-sm text-slate-600">Nháp</p>
            <p className="text-3xl font-bold text-slate-900">{stats.draft}</p>
          </div>
        </div>

        {/* Form & Table */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Form */}
          <div className="lg:col-span-1">
            <div className="bg-white rounded-2xl shadow-sm border border-gray-200 overflow-hidden">
              <div className="px-5 py-4 border-b border-gray-200 bg-gradient-to-r from-green-50 to-white">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-3">
                    <div className="p-2 bg-green-100 rounded-lg">
                      <span className="text-green-600 text-lg">＋</span>
                    </div>
                    <div>
                      <h2 className="text-lg font-semibold text-gray-900">
                        {form.id ? "Cập nhật danh mục" : "Thêm danh mục mới"}
                      </h2>
                      <p className="text-sm text-gray-500">Nhập thông tin danh mục</p>
                    </div>
                  </div>
                </div>
              </div>

              {error && (
                <div className="mx-5 mt-4 rounded-md bg-red-50 p-3 border border-red-200 text-red-700 text-sm">
                  {error}
                </div>
              )}
              {message && (
                <div className="mx-5 mt-4 rounded-md bg-emerald-50 p-3 border border-emerald-200 text-emerald-700 text-sm">
                  {message}
                </div>
              )}

              <form onSubmit={handleSubmit} className="p-5 space-y-4">
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">Tên danh mục</label>
                  <div className="relative">
                    <input
                      value={form.name}
                      onChange={(e) => setForm((f) => ({ ...f, name: e.target.value }))}
                      placeholder="Nhập tên danh mục..."
                      className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 transition-colors duration-200"
                    />
                    <div className="absolute inset-y-0 right-0 pr-3 flex items-center pointer-events-none text-gray-400">
                      #
                    </div>
                  </div>
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">Trạng thái</label>
                  <select
                    value={form.status}
                    onChange={(e) => setForm((f) => ({ ...f, status: e.target.value }))}
                    className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 transition-colors duration-200"
                  >
                    <option value="active">Active</option>
                    <option value="draft">Draft</option>
                    <option value="archived">Archived</option>
                  </select>
                </div>

                <div className="pt-4 border-t border-gray-200 flex items-center justify-end gap-3">
                  <button
                    type="button"
                    onClick={resetForm}
                    className="inline-flex items-center px-4 py-2 border border-gray-300 text-sm font-medium rounded-lg text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-gray-500 transition-colors duration-200"
                  >
                    Hủy
                  </button>
                  <button
                    type="submit"
                    className="inline-flex items-center px-6 py-2 border border-transparent text-sm font-medium rounded-lg text-white bg-green-600 hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-green-500 transition-colors duration-200 shadow-sm"
                  >
                    {form.id ? "Lưu thay đổi" : "Lưu danh mục"}
                  </button>
                </div>
              </form>
            </div>
          </div>

          {/* Table */}
          <div className="lg:col-span-2">
            <div className="bg-white rounded-2xl shadow-sm border border-gray-200 overflow-hidden">
              <div className="px-5 py-4 border-b border-gray-200 flex items-center justify-between">
                <div>
                  <h3 className="text-lg font-semibold text-gray-900">Danh sách danh mục</h3>
                  <p className="text-sm text-gray-500">Tổng cộng {filtered.length} mục</p>
                </div>
              </div>
              <div className="overflow-x-auto">
                <table className="min-w-full text-sm">
                  <thead className="bg-slate-50 text-left text-xs font-semibold uppercase text-slate-500">
                    <tr>
                      <th className="px-4 py-3">Tên</th>
                      <th className="px-4 py-3">Trạng thái</th>
                      <th className="px-4 py-3">Ngày tạo</th>
                      <th className="px-4 py-3 text-right">Hành động</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100 text-slate-700">
                    {filtered.map((cat) => (
                      <tr key={cat.id} className="hover:bg-slate-50/60">
                        <td className="px-4 py-3 font-semibold text-slate-900">{cat.name}</td>
                        <td className="px-4 py-3">
                          <span
                            className={`inline-flex items-center rounded-full px-2 py-1 text-xs font-semibold ${
                              statusTone[cat.status] || statusTone.archived
                            }`}
                          >
                            {cat.status}
                          </span>
                        </td>
                        <td className="px-4 py-3">{cat.createdAt || "-"}</td>
                        <td className="px-4 py-3 text-right space-x-2">
                          <button
                            onClick={() => handleEdit(cat)}
                            className="inline-flex items-center px-3 py-1.5 rounded-lg border border-blue-200 text-blue-700 text-xs font-semibold hover:bg-blue-50 transition"
                          >
                            Sửa
                          </button>
                          <button
                            onClick={() => handleDelete(cat.id)}
                            className="inline-flex items-center px-3 py-1.5 rounded-lg border border-rose-200 text-rose-700 text-xs font-semibold hover:bg-rose-50 transition"
                          >
                            Xóa
                          </button>
                        </td>
                      </tr>
                    ))}
                    {!filtered.length && (
                      <tr>
                        <td colSpan="4" className="px-4 py-6 text-center text-slate-500">
                          Không tìm thấy danh mục.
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
