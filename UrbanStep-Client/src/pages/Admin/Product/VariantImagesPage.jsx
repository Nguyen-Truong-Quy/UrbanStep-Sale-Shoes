import React, { useEffect, useState, useMemo } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import useVariantImages from '../../../hooks/useVariantImages';
import Sidebar from '../../../components/Sidebar';

// MUI Components
import { 
    Box, IconButton, Typography, Button, TextField, 
    Card, CardMedia, CardContent, Grid, CircularProgress, Tooltip, Fade 
} from '@mui/material';

// Icons
import { 
    ArrowBack as ArrowBackIcon, 
    AttachMoney as PriceIcon,
    CloudUpload as UploadIcon, 
    Delete as DeleteIcon,
    Menu as MenuIcon,
    Image as ImageIcon,
    Tune as OptionValueIcon,
    Sort as SortIcon,
    Description as DescriptionIcon
} from '@mui/icons-material';

// Cấu hình URL hiển thị ảnh
const API_HOST = 'http://localhost:5000/'; 

const VariantImagesPage = () => {
    // 1. Hooks & State
    const { variantId } = useParams();
    const navigate = useNavigate();
    const [isMobileOpen, setIsMobileOpen] = useState(false);
    const [activeTab, setActiveTab] = useState("products");
    
    const { images, loading, error, fetchImages, uploadImage, removeImage } = useVariantImages();

    // Form Local State
    const [selectedFile, setSelectedFile] = useState(null);
    const [previewUrl, setPreviewUrl] = useState("");
    const [sortOrder, setSortOrder] = useState(1);
    const [description, setDescription] = useState("");

    // 2. Effects
    // Load dữ liệu
    useEffect(() => {
        if (variantId) fetchImages(variantId);
    }, [variantId, fetchImages]);

    // LOGIC: Auto-Increment Sort Order
    // Khi danh sách ảnh thay đổi, tự động set sortOrder = max(sortOrder hiện tại) + 1
    useEffect(() => {
        if (images && images.length > 0) {
            const maxSort = Math.max(...images.map(img => img.sortOrder));
            setSortOrder(maxSort + 1);
        } else {
            setSortOrder(1);
        }
    }, [images]);

    // 3. Handlers
    // Xử lý chọn file
    const handleFileChange = (e) => {
        const file = e.target.files[0];
        if (file) {
            setSelectedFile(file);
            setPreviewUrl(URL.createObjectURL(file));

            // LOGIC: Auto Description từ tên file (nếu đang trống)
            if (!description) {
                // Bỏ đuôi file (.jpg, .png) để lấy tên đẹp hơn
                const fileName = file.name.replace(/\.[^/.]+$/, "");
                setDescription(fileName);
            }
        }
    };

    // Xử lý Submit Form
    const handleUpload = async () => {
        if (!selectedFile) return;

        // LOGIC: Nếu description vẫn trống khi bấm Upload, tự động sinh
        const finalDescription = description.trim() === "" 
            ? `Ảnh biến thể - ${new Date().toLocaleString('vi-VN')}` 
            : description;

        const payload = {
            variantId: parseInt(variantId),
            imageFile: selectedFile,
            sortOrder: sortOrder,
            descriptionImg: finalDescription
        };

        const result = await uploadImage(payload);
        if (result.success) {
            resetForm();
        }
    };

    const resetForm = () => {
        setSelectedFile(null);
        setPreviewUrl("");
        setDescription("");
        // Sort order sẽ tự nhảy nhờ useEffect bên trên
    };

    return (
        <div className="flex min-h-screen bg-gray-50 font-sans">
            <Sidebar 
              activeTab={activeTab}
              onSelectTab={setActiveTab}
              isMobileOpen={isMobileOpen}
              setIsMobileOpen={setIsMobileOpen}
              basePath="/admin-dashboard"
            />

            <main className="flex-1 w-full p-6 transition-all duration-300">
                {/* Mobile Menu */}
                <Box sx={{ display: { xs: 'block', lg: 'none' }, mb: 2 }}>
                    <IconButton onClick={() => setIsMobileOpen(true)}>
                        <MenuIcon />
                    </IconButton>
                </Box>

                <div className="max-w-7xl mx-auto">
                    {/* Header Section */}
                    <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center mb-8 gap-4">
                        <div>
                            <button 
                                onClick={() => navigate(-1)}
                                className="flex items-center text-gray-500 hover:text-indigo-600 mb-2 transition-colors font-medium text-sm group"
                            >
                                <ArrowBackIcon fontSize="small" className="mr-1 group-hover:-translate-x-1 transition-transform" />
                                Quay lại danh sách
                            </button>
                            <h1 className="text-3xl font-extrabold text-gray-800 tracking-tight">
                                Quản lý thư viện ảnh
                            </h1>
                            <p className="text-gray-500 mt-1">
                                Upload và sắp xếp ảnh cho Biến thể <span className="font-mono font-bold text-indigo-600 bg-indigo-50 px-2 py-0.5 rounded">#{variantId}</span>
                            </p>
                        </div>
                        <div className="flex flex-wrap gap-2">
                            <button
                                type="button"
                                onClick={() => navigate(`/variants/${variantId}/price-manager`)}
                                className="inline-flex items-center gap-2 rounded-lg border border-amber-200 bg-white px-3 py-2 text-sm font-semibold text-amber-700 hover:bg-amber-50 transition"
                            >
                                <PriceIcon sx={{ fontSize: 18 }} />
                                Giá
                            </button>
                            <button
                                type="button"
                                onClick={() => navigate(`/variants/${variantId}/option-values`)}
                                className="inline-flex items-center gap-2 rounded-lg border border-cyan-200 bg-white px-3 py-2 text-sm font-semibold text-cyan-700 hover:bg-cyan-50 transition"
                            >
                                <OptionValueIcon sx={{ fontSize: 18 }} />
                                OptionValue
                            </button>
                        </div>
                    </div>

                    {error && (
                        <Fade in={true}>
                            <div className="bg-red-50 border-l-4 border-red-500 p-4 mb-6 rounded-r shadow-sm">
                                <p className="text-red-700 font-medium">{error}</p>
                            </div>
                        </Fade>
                    )}

                    <div className="grid grid-cols-1 xl:grid-cols-3 gap-8">
                        
                        {/* --- LEFT COLUMN: UPLOAD FORM --- */}
                        <div className="xl:col-span-1">
                            <div className="bg-white p-6 rounded-2xl shadow-xl border border-gray-100 sticky top-6 transition-all hover:shadow-2xl">
                                <div className="flex items-center gap-2 mb-6 pb-4 border-b border-gray-100">
                                    <div className="p-2 bg-indigo-100 text-indigo-600 rounded-lg">
                                        <UploadIcon />
                                    </div>
                                    <h3 className="font-bold text-lg text-gray-800">Thêm ảnh mới</h3>
                                </div>
                                
                                <div className="space-y-5">
                                    {/* Khu vực Drag & Drop giả lập */}
                                    <div className="relative group">
                                        <div className={`border-2 border-dashed rounded-xl p-6 text-center transition-all duration-300 cursor-pointer
                                            ${previewUrl ? 'border-indigo-300 bg-indigo-50/30' : 'border-gray-300 hover:border-indigo-400 hover:bg-gray-50'}`}
                                        >
                                            <input 
                                                type="file" 
                                                className="absolute inset-0 w-full h-full opacity-0 cursor-pointer z-10" 
                                                accept="image/*" 
                                                onChange={handleFileChange} 
                                            />
                                            
                                            {previewUrl ? (
                                                <div className="relative">
                                                    <img src={previewUrl} alt="Preview" className="h-48 mx-auto object-contain rounded-lg shadow-sm" />
                                                    <div className="absolute inset-0 flex items-center justify-center bg-black/40 opacity-0 group-hover:opacity-100 transition-opacity rounded-lg">
                                                        <span className="text-white text-sm font-medium">Click để đổi ảnh</span>
                                                    </div>
                                                </div>
                                            ) : (
                                                <div className="py-6">
                                                    <div className="mx-auto w-12 h-12 bg-indigo-50 text-indigo-500 rounded-full flex items-center justify-center mb-3 group-hover:scale-110 transition-transform">
                                                        <ImageIcon />
                                                    </div>
                                                    <p className="text-sm font-medium text-gray-700">Click hoặc kéo thả ảnh vào đây</p>
                                                    <p className="text-xs text-gray-400 mt-1">Hỗ trợ: JPG, PNG, WEBP</p>
                                                </div>
                                            )}
                                        </div>
                                    </div>

                                    {/* Sort Order Input */}
                                    <div className="flex items-end gap-3">
                                        <SortIcon className="text-gray-400 mb-2" />
                                        <TextField 
                                            label="Thứ tự hiển thị" 
                                            type="number" 
                                            fullWidth variant="standard"
                                            value={sortOrder}
                                            onChange={(e) => setSortOrder(parseInt(e.target.value) || 0)}
                                            helperText="Tự động tăng, có thể sửa"
                                        />
                                    </div>

                                    {/* Description Input */}
                                    <div className="flex items-end gap-3">
                                        <DescriptionIcon className="text-gray-400 mb-2" />
                                        <TextField 
                                            label="Mô tả / Alt text" 
                                            fullWidth variant="standard"
                                            multiline maxRows={3}
                                            value={description}
                                            onChange={(e) => setDescription(e.target.value)}
                                            placeholder="Để trống sẽ tự sinh theo tên file"
                                        />
                                    </div>

                                    <Button 
                                        variant="contained" 
                                        fullWidth 
                                        onClick={handleUpload}
                                        disabled={loading || !selectedFile}
                                        className={`${loading || !selectedFile ? 'bg-gray-300' : 'bg-gradient-to-r from-indigo-600 to-violet-600 hover:from-indigo-700 hover:to-violet-700 shadow-lg hover:shadow-indigo-500/30'} py-3 rounded-xl font-bold transition-all transform active:scale-95`}
                                        size="large"
                                    >
                                        {loading ? <CircularProgress size={24} color="inherit"/> : "Tải lên ngay"}
                                    </Button>
                                </div>
                            </div>
                        </div>

                        {/* --- RIGHT COLUMN: GALLERY --- */}
                        <div className="xl:col-span-2">
                            <div className="bg-white rounded-2xl shadow-xl border border-gray-100 p-6 min-h-[600px]">
                                <div className="flex justify-between items-center mb-6">
                                    <h3 className="font-bold text-lg text-gray-800 flex items-center gap-2">
                                        <ImageIcon className="text-teal-500"/>
                                        Danh sách ảnh
                                        <span className="bg-gray-100 text-gray-600 text-xs px-2 py-1 rounded-full">{images.length}</span>
                                    </h3>
                                </div>

                                {loading && images.length === 0 ? (
                                    <div className="flex flex-col items-center justify-center h-64">
                                        <CircularProgress size={40} className="text-indigo-600 mb-4"/>
                                        <p className="text-gray-400">Đang tải thư viện...</p>
                                    </div>
                                ) : (
                                    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
                                        {images.map((img) => {
                                            const imageUrl = img.url.startsWith('http') ? img.url : `${API_HOST}${img.url}`;
                                            return (
                                                <div key={img.id} className="group relative bg-gray-50 rounded-xl overflow-hidden shadow-sm border border-gray-200 hover:shadow-xl hover:border-indigo-200 transition-all duration-300">
                                                    
                                                    {/* Image Container with Zoom Effect */}
                                                    <div className="h-48 overflow-hidden relative cursor-pointer">
                                                        <img 
                                                            src={imageUrl} 
                                                            alt={img.descriptionImg}
                                                            className="w-full h-full object-cover transform group-hover:scale-110 transition-transform duration-500"
                                                            onError={(e) => { e.target.src = 'https://via.placeholder.com/400x300?text=Error'; }}
                                                        />
                                                        {/* Gradient overlay on hover */}
                                                        <div className="absolute inset-0 bg-gradient-to-t from-black/60 to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-300 flex flex-col justify-end p-4">
                                                            <p className="text-white text-sm font-medium truncate">{img.descriptionImg || "Không có tên"}</p>
                                                        </div>
                                                    </div>

                                                    {/* Sort Badge */}
                                                    <div className="absolute top-3 left-3 bg-white/90 backdrop-blur-sm px-2 py-1 rounded-md shadow-sm border border-gray-100">
                                                        <span className="text-xs font-bold text-gray-700 flex items-center gap-1">
                                                            <SortIcon style={{ fontSize: 12 }} /> {img.sortOrder}
                                                        </span>
                                                    </div>

                                                    {/* Delete Button (Floating) */}
                                                    <div className="absolute top-3 right-3 opacity-0 group-hover:opacity-100 transform translate-y-[-10px] group-hover:translate-y-0 transition-all duration-300">
                                                        <Tooltip title="Xóa ảnh" arrow placement="left">
                                                            <IconButton 
                                                                size="small"
                                                                className="bg-white hover:bg-red-50 text-red-500 shadow-md hover:text-red-600"
                                                                onClick={() => removeImage(img.id, variantId)}
                                                            >
                                                                <DeleteIcon fontSize="small" />
                                                            </IconButton>
                                                        </Tooltip>
                                                    </div>

                                                    {/* Info Footer */}
                                                    <div className="p-3 bg-white border-t border-gray-100">
                                                        <p className="text-xs text-gray-400 truncate font-mono">
                                                            {img.url.split('/').pop()} {/* Hiển thị tên file gốc */}
                                                        </p>
                                                    </div>
                                                </div>
                                            );
                                        })}
                                        
                                        {!loading && images.length === 0 && (
                                            <div className="col-span-full py-16 text-center rounded-2xl border-2 border-dashed border-gray-200 bg-gray-50/50">
                                                <ImageIcon style={{ fontSize: 60 }} className="text-gray-300 mb-3" />
                                                <p className="text-gray-500 font-medium">Chưa có ảnh nào.</p>
                                                <p className="text-gray-400 text-sm">Hãy tải lên ảnh đầu tiên ở form bên trái.</p>
                                            </div>
                                        )}
                                    </div>
                                )}
                            </div>
                        </div>
                    </div>
                </div>
            </main>
        </div>
    );
};
export default VariantImagesPage;
