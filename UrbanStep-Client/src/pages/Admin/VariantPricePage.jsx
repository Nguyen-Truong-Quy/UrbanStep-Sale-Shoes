import React, { useState, useEffect, useCallback } from 'react';
import { 
  Plus, 
  Edit2, 
  Trash2, 
  Search, 
  X, 
  Save, 
  AlertCircle, 
  CheckCircle2, 
  Calendar,
  DollarSign,
  Tag
} from 'lucide-react';

/* =========================================================================================
   LAYER 1: INFRASTRUCTURE (MOCK API SERVICE)
   Trong thực tế, đây là file: services/VariantPriceService.js
   ========================================================================================= */
const MOCK_DELAY = 500;
const INITIAL_DATA = [
  { id: 1, variantId: 101, currency: 'VND', price: 1500000, discountPrice: 1200000, status: 1, validFrom: '2023-01-01T00:00', validTo: '2023-06-30T23:59' },
  { id: 2, variantId: 101, currency: 'USD', price: 65, discountPrice: 60, status: 1, validFrom: '2023-01-01T00:00', validTo: null },
  { id: 3, variantId: 102, currency: 'VND', price: 500000, discountPrice: 0, status: 1, validFrom: '2023-06-01T00:00', validTo: null },
  { id: 4, variantId: 103, currency: 'VND', price: 2000000, discountPrice: 1800000, status: 0, validFrom: '2023-01-01T00:00', validTo: '2023-12-31T23:59' },
];

const VariantPriceService = {
  _data: [...INITIAL_DATA],

  createAsync: async (input) => {
    return new Promise((resolve, reject) => {
      setTimeout(() => {
        try {
          if (input.variantId <= 0)
             throw new Error("VariantId không hợp lệ.");

          if (!input.currency)
             throw new Error("Currency là bắt buộc.");

          if (input.price < 0) 
            throw new Error("Price không được âm.");

          if (input.discountPrice < 0)
             throw new Error("DiscountPrice không được âm.");

          if (Number(input.discountPrice) > Number(input.price))
             throw new Error("DiscountPrice không được lớn hơn Price.");
            
          if (input.validFrom && input.validTo && new Date(input.validFrom) > new Date(input.validTo)) {
            throw new Error("ValidFrom phải nhỏ hơn hoặc bằng ValidTo.");
          }

          const newId = Math.max(...VariantPriceService._data.map(d => d.id), 0) + 1;
          const newEntity = { ...input, id: newId, variantId: Number(input.variantId), price: Number(input.price), discountPrice: Number(input.discountPrice) };
          VariantPriceService._data = [newEntity, ...VariantPriceService._data];
          resolve(newEntity);
        } catch (e) {
          reject(e.message);
        }
      }, MOCK_DELAY);
    });
  },

  updateAsync: async (input) => {
    return new Promise((resolve, reject) => {
      setTimeout(() => {
        try {
          const index = VariantPriceService._data.findIndex(x => x.id === input.id);
          if (index === -1) throw new Error(`Không tìm thấy VariantPrice id=${input.id}`);
          if (Number(input.discountPrice) > Number(input.price)) throw new Error("DiscountPrice không được lớn hơn Price.");
          if (input.validFrom && input.validTo && new Date(input.validFrom) > new Date(input.validTo)) {
            throw new Error("ValidFrom phải nhỏ hơn hoặc bằng ValidTo.");
          }

          const updatedEntity = { 
            ...VariantPriceService._data[index], 
            ...input,
            variantId: Number(input.variantId), 
            price: Number(input.price), 
            discountPrice: Number(input.discountPrice)
          };
          VariantPriceService._data[index] = updatedEntity;
          resolve(updatedEntity);
        } catch (e) {
          reject(e.message);
        }
      }, MOCK_DELAY);
    });
  },

  deleteAsync: async (id) => {
    return new Promise((resolve, reject) => {
      setTimeout(() => {
        const exists = VariantPriceService._data.find(x => x.id === id);
        if (!exists) reject(`VariantPrice id=${id} không tồn tại.`);
        VariantPriceService._data = VariantPriceService._data.filter(x => x.id !== id);
        resolve(true);
      }, MOCK_DELAY);
    });
  },

  getAllAsync: async () => {
    return new Promise((resolve) => {
      setTimeout(() => {
        const sorted = [...VariantPriceService._data].sort((a, b) => a.variantId - b.variantId);
        resolve(sorted);
      }, MOCK_DELAY);
    });
  }
};

/* =========================================================================================
   LAYER 2: CUSTOM HOOK (APPLICATION LOGIC)
   Trong thực tế, đây là file: hooks/useVariantPrice.js
   ========================================================================================= */
/**
 * Hook quản lý logic nghiệp vụ của Variant Price
 * Tên hook: useVariantPrice (đúng chuẩn React Hook)
 */
const useVariantPrice = () => {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Hàm helper để load dữ liệu
  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const result = await VariantPriceService.getAllAsync();
      setData(result);
      setError(null);
    } catch (err) {
      setError(err);
    } finally {
      setLoading(false);
    }
  }, []);

  // Tự động load khi mount
  useEffect(() => {
    loadData();
  }, [loadData]);

  // Wrapper cho các hành động CRUD
  const create = async (formData) => {
    try {
      const newItem = await VariantPriceService.createAsync(formData);
      // Cập nhật state local ngay lập tức để UI mượt mà (Optimistic or standard update)
      setData(prev => {
        const newList = [...prev, newItem];
        return newList.sort((a, b) => a.variantId - b.variantId);
      });
      return { success: true, message: 'Tạo mới thành công!' };
    } catch (err) {
      return { success: false, message: err };
    }
  };

  const update = async (formData, id) => {
    try {
      const updatedItem = await VariantPriceService.updateAsync({ ...formData, id });
      setData(prev => {
        const newList = prev.map(item => item.id === updatedItem.id ? updatedItem : item);
        return newList.sort((a, b) => a.variantId - b.variantId);
      });
      return { success: true, message: 'Cập nhật thành công!' };
    } catch (err) {
      return { success: false, message: err };
    }
  };

  const remove = async (id) => {
    try {
      await VariantPriceService.deleteAsync(id);
      setData(prev => prev.filter(item => item.id !== id));
      return { success: true, message: 'Xóa thành công!' };
    } catch (err) {
      return { success: false, message: err };
    }
  };

  // Trả về mọi thứ mà View (Page) cần
  return {
    data,
    loading,
    error,
    actions: {
      create,
      update,
      remove,
      refresh: loadData
    }
  };
};

/* =========================================================================================
   LAYER 3: PRESENTATION (COMPONENTS & PAGE)
   Trong thực tế, đây là file: pages/VariantPricePage.jsx
   ========================================================================================= */

// 3.1. Sub-component: Modal Form
const PriceFormModal = ({ isOpen, onClose, onSubmit, initialData, isSubmitting }) => {
  const [formData, setFormData] = useState({
    variantId: '',
    currency: 'VND',
    price: 0,
    discountPrice: 0,
    status: 1,
    validFrom: '',
    validTo: ''
  });

  useEffect(() => {
    if (isOpen) {
      if (initialData) {
        setFormData({ ...initialData, validFrom: initialData.validFrom || '', validTo: initialData.validTo || '' });
      } else {
        setFormData({ variantId: '', currency: 'VND', price: 0, discountPrice: 0, status: 1, validFrom: '', validTo: '' });
      }
    }
  }, [isOpen, initialData]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 backdrop-blur-sm p-4 animate-in fade-in duration-200">
      <div className="bg-white rounded-xl shadow-2xl w-full max-w-lg overflow-hidden border border-gray-100">
        <div className="px-6 py-4 border-b border-gray-100 flex justify-between items-center bg-gray-50/50">
          <h2 className="text-lg font-bold text-gray-800 flex items-center gap-2">
            {initialData ? <Edit2 size={18} className="text-indigo-600"/> : <Plus size={18} className="text-emerald-600"/>}
            {initialData ? 'Cập nhật giá' : 'Thêm giá mới'}
          </h2>
          <button onClick={onClose} className="p-1.5 hover:bg-gray-200 rounded-full text-gray-400 hover:text-gray-600">
            <X size={20} />
          </button>
        </div>

        <div className="p-6 grid grid-cols-2 gap-x-4 gap-y-5">
          <div className="col-span-1">
            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-1.5">Variant ID</label>
            <input type="number" name="variantId" value={formData.variantId} onChange={handleChange} disabled={!!initialData} className="w-full px-3 py-2 bg-gray-50 border border-gray-200 rounded-lg text-sm focus:ring-2 focus:ring-indigo-500 outline-none" placeholder="101" />
          </div>
          <div className="col-span-1">
            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-1.5">Tiền tệ</label>
            <select name="currency" value={formData.currency} onChange={handleChange} className="w-full px-3 py-2 bg-white border border-gray-200 rounded-lg text-sm focus:ring-2 focus:ring-indigo-500 outline-none">
              <option value="VND">VND</option>
              <option value="USD">USD</option>
              <option value="EUR">EUR</option>
            </select>
          </div>
          <div className="col-span-1">
            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-1.5">Giá gốc</label>
            <input type="number" name="price" value={formData.price} onChange={handleChange} className="w-full px-3 py-2 bg-white border border-gray-200 rounded-lg text-sm focus:ring-2 focus:ring-indigo-500 outline-none font-medium" />
          </div>
          <div className="col-span-1">
            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-1.5">Giá giảm</label>
            <input type="number" name="discountPrice" value={formData.discountPrice} onChange={handleChange} className={`w-full px-3 py-2 border rounded-lg text-sm focus:ring-2 outline-none font-medium ${Number(formData.discountPrice) > Number(formData.price) ? 'border-red-300 bg-red-50 text-red-700' : 'bg-white border-gray-200 focus:ring-indigo-500'}`} />
          </div>
          <div className="col-span-1">
            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-1.5">Từ ngày</label>
            <input type="datetime-local" name="validFrom" value={formData.validFrom} onChange={handleChange} className="w-full px-3 py-2 bg-white border border-gray-200 rounded-lg text-sm text-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none" />
          </div>
          <div className="col-span-1">
            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-1.5">Đến ngày</label>
            <input type="datetime-local" name="validTo" value={formData.validTo} onChange={handleChange} className="w-full px-3 py-2 bg-white border border-gray-200 rounded-lg text-sm text-gray-600 focus:ring-2 focus:ring-indigo-500 outline-none" />
          </div>
           <div className="col-span-2 mt-2">
            <label className="block text-xs font-semibold text-gray-500 uppercase tracking-wider mb-2">Trạng thái</label>
            <div className="flex gap-6">
                <label className="flex items-center gap-2 cursor-pointer group">
                    <div className={`w-4 h-4 rounded-full border flex items-center justify-center ${Number(formData.status) === 1 ? 'border-indigo-600 bg-indigo-600' : 'border-gray-300 bg-white'}`}>
                        {Number(formData.status) === 1 && <div className="w-1.5 h-1.5 bg-white rounded-full" />}
                    </div>
                    <input type="radio" name="status" value={1} checked={Number(formData.status) === 1} onChange={(e) => setFormData({...formData, status: Number(e.target.value)})} className="hidden"/>
                    <span className="text-sm text-gray-700">Hoạt động</span>
                </label>
                <label className="flex items-center gap-2 cursor-pointer group">
                    <div className={`w-4 h-4 rounded-full border flex items-center justify-center ${Number(formData.status) === 0 ? 'border-gray-500 bg-gray-500' : 'border-gray-300 bg-white'}`}>
                         {Number(formData.status) === 0 && <div className="w-1.5 h-1.5 bg-white rounded-full" />}
                    </div>
                    <input type="radio" name="status" value={0} checked={Number(formData.status) === 0} onChange={(e) => setFormData({...formData, status: Number(e.target.value)})} className="hidden"/>
                    <span className="text-sm text-gray-700">Ngưng hoạt động</span>
                </label>
            </div>
          </div>
        </div>

        <div className="px-6 py-4 bg-gray-50 flex justify-end gap-3 border-t border-gray-100">
          <button onClick={onClose} disabled={isSubmitting} className="px-4 py-2 text-sm text-gray-600 hover:bg-gray-200 rounded-lg transition-all font-medium">Đóng</button>
          <button onClick={() => onSubmit(formData)} disabled={isSubmitting || Number(formData.discountPrice) > Number(formData.price)} className="px-5 py-2 text-sm text-white bg-indigo-600 rounded-lg hover:bg-indigo-700 transition-all font-medium shadow-sm flex items-center gap-2 disabled:opacity-70">
            {isSubmitting ? 'Đang lưu...' : (initialData ? 'Lưu thay đổi' : 'Tạo mới')}
          </button>
        </div>
      </div>
    </div>
  );
};

// 3.2. Main Page Component
export default function VariantPricePage() {
  // === SỬ DỤNG CUSTOM HOOK ===
  // Page bây giờ rất gọn, chỉ lo hiển thị, logic đã đẩy sang hook
  const { data, loading, actions } = useVariantPrice();
  
  // UI State (chỉ liên quan đến hiển thị popup/toast)
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingItem, setEditingItem] = useState(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [toast, setToast] = useState({ show: false, message: '', type: 'success' });

  // Toast logic
  useEffect(() => {
    if (toast.show) {
      const timer = setTimeout(() => setToast({ ...toast, show: false }), 3000);
      return () => clearTimeout(timer);
    }
  }, [toast.show]);

  const showToast = (message, type = 'success') => setToast({ show: true, message, type });

  // Handlers gọi xuống Hook actions
  const handleCreate = () => {
    setEditingItem(null);
    setIsModalOpen(true);
  };

  const handleEdit = (item) => {
    setEditingItem(item);
    setIsModalOpen(true);
  };

  const handleDelete = async (id) => {
    if (window.confirm('Bạn có chắc chắn muốn xóa bản ghi này?')) {
      const result = await actions.remove(id);
      showToast(result.message, result.success ? 'success' : 'error');
    }
  };

  const handleSubmit = async (formData) => {
    setIsSubmitting(true);
    let result;
    if (editingItem) {
      result = await actions.update(formData, editingItem.id);
    } else {
      result = await actions.create(formData);
    }
    
    setIsSubmitting(false);
    showToast(result.message, result.success ? 'success' : 'error');
    if (result.success) setIsModalOpen(false);
  };

  // Helper Formatter
  const formatMoney = (amount, currency) => new Intl.NumberFormat('vi-VN', { style: 'currency', currency: currency }).format(amount);
  const formatDate = (dateString) => (!dateString ? <span className="text-gray-300 italic">--</span> : new Date(dateString).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' }));

  return (
    <div className="min-h-screen bg-slate-50 font-sans text-slate-900 pb-20">
      {/* HEADER */}
      <div className="bg-white/80 backdrop-blur-md border-b border-slate-200 sticky top-0 z-30">
        <div className="max-w-6xl mx-auto px-6 h-16 flex justify-between items-center">
          <div className="flex items-center gap-3">
            <div className="bg-indigo-600 text-white p-2 rounded-lg shadow-indigo-200 shadow-md"><Tag size={18} /></div>
            <div>
                <h1 className="text-lg font-bold text-slate-800 tracking-tight">Price Manager</h1>
                <p className="text-[11px] text-slate-500 font-medium uppercase tracking-wider">Product Variants</p>
            </div>
          </div>
          <button onClick={handleCreate} className="bg-indigo-600 hover:bg-indigo-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-all shadow-lg shadow-indigo-100 flex items-center gap-2 active:scale-95">
            <Plus size={16} /><span>Thêm giá</span>
          </button>
        </div>
      </div>

      {/* MAIN CONTENT */}
      <div className="max-w-6xl mx-auto px-6 py-8">
        <div className="bg-white rounded-xl shadow-sm border border-slate-200 overflow-hidden ring-1 ring-slate-100">
          <div className="overflow-x-auto">
            <table className="w-full text-left border-collapse">
              <thead>
                <tr className="bg-slate-50/80 border-b border-slate-200 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                  <th className="px-6 py-4 w-[15%]">Variant ID</th>
                  <th className="px-6 py-4 w-[20%] text-right">Giá gốc</th>
                  <th className="px-6 py-4 w-[15%] text-right">Giá KM</th>
                  <th className="px-6 py-4 w-[20%]">Hiệu lực</th>
                  <th className="px-6 py-4 w-[15%] text-center">Trạng thái</th>
                  <th className="px-6 py-4 w-[15%] text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {loading ? (
                  <tr>
                    <td colSpan="6" className="px-6 py-12 text-center text-slate-400">
                        <div className="flex justify-center items-center gap-2 text-sm">
                             <div className="w-4 h-4 border-2 border-indigo-500 border-t-transparent rounded-full animate-spin"></div>
                             Đang tải dữ liệu...
                        </div>
                    </td>
                  </tr>
                ) : data.length === 0 ? (
                  <tr><td colSpan="6" className="px-6 py-16 text-center text-slate-400 italic text-sm">Chưa có dữ liệu.</td></tr>
                ) : (
                  data.map((item, index) => {
                    const isNewGroup = index === 0 || data[index-1].variantId !== item.variantId;
                    return (
                      <tr key={item.id} className="hover:bg-indigo-50/30 transition-colors group h-16">
                        <td className="px-6 py-3 align-middle">
                          {isNewGroup && (
                            <div className="flex items-center gap-2">
                                <span className="bg-slate-100 text-slate-600 px-2.5 py-1 rounded-md text-sm font-bold border border-slate-200">#{item.variantId}</span>
                            </div>
                          )}
                        </td>
                        <td className="px-6 py-3 text-right align-middle"><div className="font-medium text-slate-700 text-sm">{formatMoney(item.price, item.currency)}</div></td>
                        <td className="px-6 py-3 text-right align-middle">
                           {item.discountPrice > 0 ? (
                              <span className="text-emerald-600 bg-emerald-50 px-2 py-1 rounded text-xs font-semibold">{formatMoney(item.discountPrice, item.currency)}</span>
                          ) : <span className="text-slate-300 text-xs">-</span>}
                        </td>
                        <td className="px-6 py-3 align-middle">
                           <div className="flex flex-col gap-1 text-xs text-slate-500">
                              <div className="flex items-center gap-1.5"><span className="w-14 text-slate-400">Từ:</span><span className="font-medium text-slate-600">{formatDate(item.validFrom)}</span></div>
                              <div className="flex items-center gap-1.5"><span className="w-14 text-slate-400">Đến:</span><span className="font-medium text-slate-600">{formatDate(item.validTo)}</span></div>
                           </div>
                        </td>
                        <td className="px-6 py-3 text-center align-middle">
                          <div className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium border ${item.status === 1 ? 'bg-emerald-50 text-emerald-700 border-emerald-100' : 'bg-slate-50 text-slate-500 border-slate-200'}`}>
                            <div className={`w-1.5 h-1.5 rounded-full ${item.status === 1 ? 'bg-emerald-500' : 'bg-slate-400'}`}></div>{item.status === 1 ? 'Active' : 'Hidden'}
                          </div>
                        </td>
                        <td className="px-6 py-3 text-right align-middle">
                          <div className="flex justify-end gap-1 opacity-0 group-hover:opacity-100 transition-all duration-200 transform translate-x-2 group-hover:translate-x-0">
                            <button onClick={() => handleEdit(item)} className="p-1.5 text-indigo-600 hover:bg-indigo-50 rounded transition-colors"><Edit2 size={16} /></button>
                            <button onClick={() => handleDelete(item.id)} className="p-1.5 text-rose-500 hover:bg-rose-50 rounded transition-colors"><Trash2 size={16} /></button>
                          </div>
                        </td>
                      </tr>
                    )
                  })
                )}
              </tbody>
            </table>
          </div>
          <div className="px-6 py-4 bg-slate-50 border-t border-slate-200 flex justify-between items-center text-xs text-slate-500">
             <span>Tổng số: <strong className="text-slate-700">{data.length}</strong> bản ghi</span>
          </div>
        </div>
      </div>

      {toast.show && (
        <div className={`fixed top-6 right-6 z-50 flex items-center gap-3 px-4 py-3 rounded-xl shadow-xl shadow-slate-200 animate-in slide-in-from-right-10 border ${toast.type === 'success' ? 'bg-white border-emerald-100 text-emerald-800' : 'bg-white border-rose-100 text-rose-800'}`}>
            {toast.type === 'success' ? <CheckCircle2 size={20} className="text-emerald-500"/> : <AlertCircle size={20} className="text-rose-500"/>}
            <span className="font-medium text-sm">{toast.message}</span>
            <button onClick={() => setToast({...toast, show: false})} className="ml-2 text-slate-400 hover:text-slate-600"><X size={16}/></button>
        </div>
      )}

      <PriceFormModal isOpen={isModalOpen} onClose={() => setIsModalOpen(false)} onSubmit={handleSubmit} initialData={editingItem} isSubmitting={isSubmitting} />
    </div>
  );
}