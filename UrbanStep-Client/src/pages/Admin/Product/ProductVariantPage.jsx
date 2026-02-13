import React, { useEffect, useState } from "react";
import useProductVariants from "../../../hooks/useProductVariants";
import { useSearchParams, useNavigate } from 'react-router-dom';

// Import Sidebar
import Sidebar from "../../../components/Sidebar";

// Import UI Components
import { Box, IconButton, Tooltip } from '@mui/material'; // Import thêm Tooltip cho đẹp
import { AttachMoney as PriceIcon } from '@mui/icons-material';
// Import Icons
import { 
  Edit as EditIcon, 
  Delete as DeleteIcon, 
  AutoFixHigh as MagicIcon,
  Save as SaveIcon,
  Close as CloseIcon,
  Add as AddIcon,
  Menu as MenuIcon,
  ArrowBack as ArrowBackIcon,
  Image as ImageIcon // 1. IMPORT ICON HÌNH ẢNH
} from '@mui/icons-material';

const ProductVariantPage = () => {
  // ... (Giữ nguyên toàn bộ logic state, hooks, functions cũ của bạn) ...
  const [isMobileOpen, setIsMobileOpen] = useState(false);
  const [activeTab, setActiveTab] = useState("products");
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const urlProductId = searchParams.get('productId');
  const [currentProductId, setCurrentProductId] = useState(Number(urlProductId) || 0);

  const {
    variants, loading, error, fetchVariants,
    createVariant, updateVariant, deleteVariant,
  } = useProductVariants();

  const [formData, setFormData] = useState({
    id: 0,
    productId: currentProductId,
    sku: "",
    variantName: "",
    quantity: 0,
    status: 1,
  });

  const [isEditMode, setIsEditMode] = useState(false);
  const [formError, setFormError] = useState("");

  useEffect(() => {
    if (currentProductId) {
      fetchVariants(currentProductId);
      setFormData(prev => ({...prev, productId: currentProductId}));
    }
  }, [currentProductId, fetchVariants]);

  const handleAutoSKU = () => {
    const randomStr = Math.random().toString(36).substring(2, 10).toUpperCase();
    const autoSku = `SKU-${randomStr}`;
    setFormData(prev => ({ ...prev, sku: autoSku }));
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: name === "quantity" || name === "status" ? parseInt(value) : value,
    }));
    if (name === "variantName") setFormError("");
  };

  const checkDuplicateName = (name, currentId) => {
    const isExist = variants.some(v => 
      v.variantName.trim().toLowerCase() === name.trim().toLowerCase() && 
      v.id !== currentId
    );
    return isExist;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setFormError("");

    if (!formData.sku) {
        setFormError("Vui lòng bấm nút cây đũa thần để tạo mã SKU!");
        return;
    }

    if (checkDuplicateName(formData.variantName, formData.id)) {
        setFormError("Tên biến thể này đã tồn tại cho sản phẩm này! Vui lòng đặt tên khác.");
        return;
    }

    const payload = { ...formData, productId: currentProductId };

    let result;
    if (isEditMode) {
      result = await updateVariant(formData.id, payload);
    } else {
      result = await createVariant(payload);
    }

    if (result && result.success) {
        resetForm();
    }
  };

  const handleEdit = (variant) => {
    setFormData({
      id: variant.id,
      productId: variant.productId,
      sku: variant.sku,
      variantName: variant.variantName,
      quantity: variant.quantity,
      status: variant.status,
    });
    setFormError("");
    setIsEditMode(true);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const resetForm = () => {
    setFormData({
      id: 0,
      productId: currentProductId,
      sku: "",
      variantName: "",
      quantity: 0,
      status: 1,
    });
    setFormError("");
    setIsEditMode(false);
  };

  const handleGoBack = () => {
    navigate(-1);
  };

  return (
    <div className="flex min-h-screen bg-gray-50 font-sans">
      <Sidebar 
        activeTab={activeTab} 
        onSelectTab={setActiveTab} 
        isMobileOpen={isMobileOpen}
        setIsMobileOpen={setIsMobileOpen}
      />

      <main className="flex-1 w-full transition-all duration-300">
        <Box sx={{ display: { xs: 'block', lg: 'none' }, p: 2, pb: 0 }}>
            <IconButton onClick={() => setIsMobileOpen(true)}>
                <MenuIcon />
            </IconButton>
        </Box>

        <div className="p-6">
            <div className="max-w-6xl mx-auto">
                <div className="mb-4">
                    <button 
                        onClick={handleGoBack}
                        className="flex items-center text-gray-500 hover:text-indigo-600 transition-colors font-medium text-sm group"
                    >
                        <ArrowBackIcon fontSize="small" className="mr-1 group-hover:-translate-x-1 transition-transform" />
                        Quay lại danh sách sản phẩm
                    </button>
                </div>

                <div className="flex justify-between items-center mb-8">
                    <div>
                        <h1 className="text-3xl font-bold text-gray-800 tracking-tight">
                            Biến thể sản phẩm
                        </h1>
                        <p className="text-gray-500 mt-1">Quản lý các phiên bản (Size, Màu sắc) cho Product ID: <span className="font-mono font-bold text-indigo-600">#{currentProductId}</span></p>
                    </div>
                </div>

                {(error || formError) && (
                    <div className="bg-red-50 border-l-4 border-red-500 p-4 mb-6 rounded-r shadow-sm animate-fade-in">
                        <div className="flex">
                            <div className="ml-3">
                                <p className="text-sm text-red-700 font-medium">
                                    {formError ? formError : `Lỗi hệ thống: ${error}`}
                                </p>
                            </div>
                        </div>
                    </div>
                )}

                <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
                    
                    {/* --- LEFT COLUMN: FORM --- */}
                    <div className="lg:col-span-1">
                        {/* (Giữ nguyên Form code của bạn) */}
                        <div className="bg-white rounded-2xl shadow-xl border border-gray-100 overflow-hidden sticky top-6">
                            <div className={`p-4 border-b ${isEditMode ? 'bg-amber-50 border-amber-100' : 'bg-indigo-50 border-indigo-100'}`}>
                                <h3 className={`font-bold text-lg flex items-center gap-2 ${isEditMode ? 'text-amber-700' : 'text-indigo-700'}`}>
                                    {isEditMode ? <EditIcon fontSize="small"/> : <AddIcon fontSize="small"/>}
                                    {isEditMode ? "Cập nhật Biến thể" : "Thêm mới Biến thể"}
                                </h3>
                            </div>

                            <form onSubmit={handleSubmit} className="p-6 space-y-5">
                                <div className="group">
                                    <label className="block text-sm font-semibold text-gray-700 mb-2">Mã SKU <span className="text-red-500">*</span></label>
                                    <div className="flex gap-2">
                                        <input
                                            type="text"
                                            name="sku"
                                            value={formData.sku}
                                            readOnly={true} 
                                            placeholder="Bấm nút bên cạnh để tạo mã ->"
                                            className="w-full px-4 py-2 rounded-lg border border-gray-300 bg-gray-100 text-gray-500 cursor-not-allowed focus:outline-none"
                                        />
                                        <button 
                                            type="button" 
                                            onClick={handleAutoSKU}
                                            className="p-2 bg-indigo-50 hover:bg-indigo-100 text-indigo-600 rounded-lg border border-indigo-200 transition-all duration-300 transform active:scale-95 hover:rotate-12"
                                        >
                                            <MagicIcon fontSize="small" />
                                        </button>
                                    </div>
                                    <p className="text-xs text-gray-400 mt-1 italic">Mã SKU được tạo tự động để đảm bảo duy nhất.</p>
                                </div>

                                <div>
                                    <label className="block text-sm font-semibold text-gray-700 mb-2">Tên biến thể <span className="text-red-500">*</span></label>
                                    <input
                                        type="text"
                                        name="variantName"
                                        value={formData.variantName}
                                        onChange={handleChange}
                                        required
                                        placeholder="VD: Đỏ - Size 42"
                                        className={`w-full px-4 py-2 rounded-lg border ${formError && formError.includes("Tên") ? 'border-red-500 focus:ring-red-500' : 'border-gray-300 focus:ring-indigo-500'} focus:ring-2 focus:border-transparent outline-none transition-all duration-200`}
                                    />
                                </div>

                                <div className="grid grid-cols-2 gap-4">
                                    <div>
                                        <label className="block text-sm font-semibold text-gray-700 mb-2">Số lượng</label>
                                        <input
                                            type="number"
                                            name="quantity"
                                            value={formData.quantity}
                                            onChange={handleChange}
                                            min="0"
                                            className="w-full px-4 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-indigo-500 focus:border-transparent outline-none transition-all duration-200"
                                        />
                                    </div>
                                    <div>
                                        <label className="block text-sm font-semibold text-gray-700 mb-2">Trạng thái</label>
                                        <select 
                                            name="status" 
                                            value={formData.status} 
                                            onChange={handleChange}
                                            className="w-full px-4 py-2 rounded-lg border border-gray-300 focus:ring-2 focus:ring-indigo-500 focus:border-transparent outline-none transition-all duration-200 bg-white"
                                        >
                                            <option value={1}>Hoạt động</option>
                                            <option value={0}>Ngừng hoạt động</option>
                                        </select>
                                    </div>
                                </div>

                                <div className="pt-4 flex gap-3">
                                    <button 
                                        type="submit" 
                                        disabled={loading}
                                        className={`flex-1 py-2.5 px-4 rounded-lg text-white font-medium shadow-md transition-all duration-300 transform hover:-translate-y-0.5 hover:shadow-lg flex items-center justify-center gap-2
                                            ${loading ? 'bg-gray-400 cursor-not-allowed' : isEditMode ? 'bg-amber-500 hover:bg-amber-600' : 'bg-indigo-600 hover:bg-indigo-700'}`}
                                    >
                                        {loading ? "Đang xử lý..." : (
                                            <>
                                                <SaveIcon fontSize="small" />
                                                {isEditMode ? "Lưu thay đổi" : "Thêm mới"}
                                            </>
                                        )}
                                    </button>
                                    
                                    {isEditMode && (
                                        <button 
                                            type="button" 
                                            onClick={resetForm}
                                            className="px-4 py-2.5 rounded-lg border border-gray-300 text-gray-700 hover:bg-gray-50 hover:text-red-500 transition-colors duration-200"
                                        >
                                            <CloseIcon />
                                        </button>
                                    )}
                                </div>
                            </form>
                        </div>
                    </div>

                    {/* --- RIGHT COLUMN: TABLE LIST --- */}
                    <div className="lg:col-span-2">
                        <div className="bg-white rounded-2xl shadow-xl border border-gray-100 overflow-hidden">
                            <div className="overflow-x-auto">
                                <table className="w-full text-left border-collapse">
                                    <thead>
                                        <tr className="bg-gray-50 border-b border-gray-200 text-xs uppercase text-gray-500 font-bold tracking-wider">
                                            <th className="p-4">SKU</th>
                                            <th className="p-4">Tên biến thể</th>
                                            <th className="p-4 text-center">Tồn kho</th>
                                            <th className="p-4 text-center">Trạng thái</th>
                                            <th className="p-4 text-right">Hành động</th>
                                        </tr>
                                    </thead>
                                    <tbody className="divide-y divide-gray-100">
                                        {loading && variants.length === 0 ? (
                                            <tr><td colSpan="5" className="p-8 text-center text-gray-400">Đang tải dữ liệu...</td></tr>
                                        ) : variants.length === 0 ? (
                                            <tr><td colSpan="5" className="p-8 text-center text-gray-400 italic">Chưa có biến thể nào.</td></tr>
                                        ) : (
                                            variants.map((v) => (
                                                <tr 
                                                    key={v.id} 
                                                    className="group hover:bg-indigo-50/40 transition-colors duration-200"
                                                >
                                                    <td className="p-4 font-mono text-sm font-medium text-gray-600">{v.sku}</td>
                                                    <td className="p-4 font-medium text-gray-800">{v.variantName}</td>
                                                    <td className="p-4 text-center">
                                                        <span className={`px-2 py-1 rounded-full text-xs font-bold ${v.quantity > 0 ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                                                            {v.quantity}
                                                        </span>
                                                    </td>
                                                    <td className="p-4 text-center">
                                                        <span className={`px-3 py-1 inline-flex text-xs leading-5 font-semibold rounded-full ${
                                                            v.status === 1 
                                                            ? 'bg-green-100 text-green-800' 
                                                            : 'bg-gray-100 text-gray-500'
                                                        }`}>
                                                            {v.status === 1 ? 'Hoạt động' : 'Ngừng hoạt động'}
                                                        </span>
                                                    </td>
                                                    
                                                    {/* --- CỘT ACTIONS: THÊM NÚT QUẢN LÝ ẢNH --- */}
                                                    <td className="p-4 text-right">
                                                        {/* Container Action Buttons */}
                                                        <div className="flex justify-end gap-2 opacity-0 group-hover:opacity-100 transition-all duration-300 transform translate-x-4 group-hover:translate-x-0">
                                                            
                                                            {/* 2. NÚT QUẢN LÝ ẢNH (MỚI) */}
                                                            <Tooltip title="Quản lý ảnh biến thể" arrow>
                                                                <button 
                                                                    onClick={() => navigate(`/variants/${v.id}/images`)}
                                                                    className="p-2 bg-white text-teal-600 rounded-lg shadow-sm border border-gray-200 hover:bg-teal-600 hover:text-white hover:border-teal-600 transition-all duration-200 hover:scale-110 active:scale-95"
                                                                >
                                                                    <ImageIcon fontSize="small" />
                                                                </button>
                                                            </Tooltip>

                                                       
                                                            {/* 3. NÚT CHỈNH SỬA GIÁ (MỚI THÊM VÀO ĐÂY) */}
                                                            <Tooltip title="Thiết lập giá" arrow>
                                                                <button 
                                                                    onClick={() => navigate(`/variants/${v.id}/price-manager`)}
                                                                    className="p-2 bg-white text-amber-600 rounded-lg shadow-sm border border-gray-200 hover:bg-amber-600 hover:text-white hover:border-amber-600 transition-all duration-200 hover:scale-110 active:scale-95"
                                                                >
                                                                    {/* Nhớ import PriceIcon từ AttachMoney trước nhé */}
                                                                    <PriceIcon fontSize="small" />
                                                                </button>
                                                            </Tooltip>

                                                            {/* Nút Chỉnh Sửa */}
                                                            <Tooltip title="Chỉnh sửa thông tin" arrow>
                                                                <button 
                                                                    onClick={() => handleEdit(v)}
                                                                    className="p-2 bg-white text-indigo-600 rounded-lg shadow-sm border border-gray-200 hover:bg-indigo-600 hover:text-white hover:border-indigo-600 transition-all duration-200 hover:scale-110 active:scale-95"
                                                                >
                                                                    <EditIcon fontSize="small" />
                                                                </button>
                                                            </Tooltip>
                                                            
                                                            {/* Nút Xóa */}
                                                            <Tooltip title="Xóa biến thể" arrow>
                                                                <button 
                                                                    onClick={() => deleteVariant(v.id, currentProductId)}
                                                                    className="p-2 bg-white text-red-500 rounded-lg shadow-sm border border-gray-200 hover:bg-red-500 hover:text-white hover:border-red-500 transition-all duration-200 hover:scale-110 active:scale-95"
                                                                >
                                                                    <DeleteIcon fontSize="small" />
                                                                </button>
                                                            </Tooltip>
                                                        </div>
                                                    </td>
                                                </tr>
                                            ))
                                        )}
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
      </main>
    </div>
  );
};

export default ProductVariantPage;