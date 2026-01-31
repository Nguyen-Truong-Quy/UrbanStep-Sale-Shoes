import React, { useMemo, useState, useEffect } from "react";
import useCategories from "../../../hooks/useCategories"; // Import Hook

export default function CategoryPage() {
  // Lấy hàm từ Hook
  const { 
      categories, 
      loading, 
      error: apiError, 
      createCategory, 
      updateCategory, 
      deleteCategory,
      refresh 
  } = useCategories();

  // State form
  const [form, setForm] = useState({ id: null, name: "" }); // Bỏ status, bỏ rowVersion
  const [query, setQuery] = useState("");
  const [uiMessage, setUiMessage] = useState("");

  // Load data khi vào trang
  useEffect(() => {
    refresh();
  }, [refresh]);

  // Filter tìm kiếm
  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    if (!q) return categories;
    return categories.filter((c) => c.name.toLowerCase().includes(q));
  }, [categories, query]);

  const resetForm = () => {
    setForm({ id: null, name: "" });
    setUiMessage("");
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setUiMessage("");

    if (!form.name.trim()) return;

    let success = false;
    // Chuẩn bị data gửi lên (Backend chỉ cần { name: "..." })
    const payload = { name: form.name.trim() };

    if (form.id) {
      // Sửa
      success = await updateCategory(form.id, payload);
      if (success) setUiMessage("Cập nhật thành công!");
    } else {
      // Thêm
      success = await createCategory(payload);
      if (success) setUiMessage("Tạo mới thành công!");
    }

    if (success) resetForm();
  };

  const handleEdit = (cat) => {
    // Backend trả về: { id, name } -> map đúng vào form
    setForm({ 
        id: cat.id, 
        name: cat.name 
    });
    setUiMessage("");
  };

  const handleDelete = async (id) => {
    if(!window.confirm("Bạn có chắc muốn xóa?")) return;
    
    // Gọi hàm xóa, chỉ cần ID
    const success = await deleteCategory(id);
    if (success) {
        setUiMessage("Đã xóa thành công.");
        if (form.id === id) resetForm();
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 px-4 py-8">
       {/* Loading Bar */}
       {loading && <div className="fixed top-0 left-0 w-full h-1 bg-green-500 animate-pulse z-50"></div>}
       
       <div className="mx-auto max-w-5xl space-y-6">
         {/* ... Phần Header (giữ nguyên code cũ của bạn) ... */}

         {/* Thông báo lỗi API */}
         {apiError && (
            <div className="p-4 bg-red-100 text-red-700 rounded-lg border border-red-200">
                Lỗi hệ thống: {apiError}
            </div>
         )}
         
         {/* Thông báo thành công UI */}
         {uiMessage && (
            <div className="p-4 bg-green-100 text-green-700 rounded-lg border border-green-200">
                {uiMessage}
            </div>
         )}

         <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            {/* --- FORM --- */}
            <div className="lg:col-span-1">
                <div className="bg-white rounded-xl shadow-sm border p-5">
                    <h2 className="text-lg font-bold mb-4">{form.id ? "Cập nhật" : "Tạo mới"}</h2>
                    <form onSubmit={handleSubmit} className="space-y-4">
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1">Tên danh mục</label>
                            <input
                                value={form.name}
                                onChange={(e) => setForm(f => ({ ...f, name: e.target.value }))}
                                className="w-full px-3 py-2 border rounded-lg focus:ring-2 focus:ring-green-500 outline-none"
                                placeholder="Nhập tên..."
                            />
                        </div>
                        <div className="flex justify-end gap-2 pt-2">
                             <button type="button" onClick={resetForm} className="px-3 py-2 text-sm text-gray-600 hover:bg-gray-100 rounded-lg">Hủy</button>
                             <button type="submit" className="px-4 py-2 text-sm text-white bg-green-600 hover:bg-green-700 rounded-lg font-medium">Lưu lại</button>
                        </div>
                    </form>
                </div>
            </div>

            {/* --- TABLE --- */}
            <div className="lg:col-span-2">
               <div className="bg-white rounded-xl shadow-sm border overflow-hidden">
                   <table className="min-w-full text-sm text-left">
                       <thead className="bg-gray-50 text-gray-500 uppercase font-semibold text-xs">
                           <tr>
                               <th className="px-4 py-3">ID</th>
                               <th className="px-4 py-3">Tên danh mục</th>
                               <th className="px-4 py-3 text-right">Hành động</th>
                           </tr>
                       </thead>
                       <tbody className="divide-y divide-gray-100">
                          {filtered.map((cat) => (
                            <tr key={cat.id} className="hover:bg-gray-50">
                              <td className="px-4 py-3 text-gray-500">#{cat.id}</td>
                              <td className="px-4 py-3 font-medium text-gray-900">{cat.name}</td>
                              <td className="px-4 py-3 text-right space-x-2">
                                <button
                                  onClick={() => handleEdit(cat)}
                                  className="text-blue-600 hover:bg-blue-50 px-2 py-1 rounded"
                                >
                                  Sửa
                                </button>
                                <button
                                  onClick={() => handleDelete(cat.id)}
                                  className="text-red-600 hover:bg-red-50 px-2 py-1 rounded"
                                >
                                  Xóa
                                </button>
                              </td>
                            </tr>
                          ))}
                          {filtered.length === 0 && (
                             <tr><td colSpan="3" className="text-center py-4 text-gray-500">Không có dữ liệu</td></tr>
                          )}
                       </tbody>
                   </table>
               </div>
            </div>
         </div>
       </div>
    </div>
  );
}