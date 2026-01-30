import React, { useState } from 'react';
import useProducts from '../../hooks/useProducts';

// --- MUI Components & Icons ---
import { 
  IconButton, 
  Menu, 
  MenuItem, 
  ListItemIcon, 
  ListItemText,
  Collapse,
  Box,
  Typography,
  Grid,
  Chip
} from '@mui/material';
import {
  Add as AddIcon,
  Search as SearchIcon,
  MoreVert as MoreVertIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  Close as CloseIcon,
  Save as SaveIcon,
  Warning as WarningIcon,
  KeyboardArrowDown as KeyboardArrowDownIcon,
  KeyboardArrowUp as KeyboardArrowUpIcon,
  Inventory as InventoryIcon,
  Store as StoreIcon,
  Description as DescriptionIcon,
  VpnKey as KeyIcon
} from '@mui/icons-material';

const PRODUCT_STATUS = {
  ACTIVE: 1,
  INACTIVE: 0
};

export default function ProductManagement() {
  const { 
    products, 
    loading, 
    error, 
    createProduct, 
    updateProduct, 
    deleteProduct 
  } = useProducts();

  // --- State quản lý Modal ---
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isEditMode, setIsEditMode] = useState(false);

  // --- State quản lý Dropdown Menu (Action) ---
  const [anchorEl, setAnchorEl] = useState(null);
  const [selectedProductForMenu, setSelectedProductForMenu] = useState(null);
  const isMenuOpen = Boolean(anchorEl);

  // --- State quản lý Expand Row (Chi tiết) ---
  const [expandedRow, setExpandedRow] = useState(null);

  // --- State Form & Search ---
  const initialFormState = {
    productName: '',
    shortDescription: '',
    sku: '',
    slug: '',
    status: PRODUCT_STATUS.ACTIVE,
    accessoriesID: '',
    providerID: '',
    productID: null,
    rowVersionBase64: ''
  };
  const [formData, setFormData] = useState(initialFormState);
  const [searchTerm, setSearchTerm] = useState('');

  // ---------------- HANDLERS ----------------

  // Xử lý Expand/Collapse Row
  const handleToggleRow = (productId) => {
    setExpandedRow(expandedRow === productId ? null : productId);
  };

  // Xử lý Menu Action
  const handleMenuClick = (event, product) => {
    event.stopPropagation(); // Ngăn chặn sự kiện click lan ra row (để không bị toggle row khi bấm menu)
    setAnchorEl(event.currentTarget);
    setSelectedProductForMenu(product);
  };

  const handleMenuClose = () => {
    setAnchorEl(null);
    setSelectedProductForMenu(null);
  };

  const handleEditFromMenu = () => {
    if (selectedProductForMenu) handleOpenEdit(selectedProductForMenu);
    handleMenuClose();
  };

  const handleDeleteFromMenu = () => {
    if (selectedProductForMenu) {
      handleDeleteClick(selectedProductForMenu.productID, selectedProductForMenu.rowVersionBase64);
    }
    handleMenuClose();
  };

  // Xử lý Modal & Form
  const handleOpenCreate = () => {
    setFormData(initialFormState);
    setIsEditMode(false);
    setIsModalOpen(true);
  };

  const handleOpenEdit = (product) => {
    setFormData({
      productName: product.productName,
      shortDescription: product.shortDescription,
      sku: product.sku || '',
      slug: product.slug,
      status: product.status,
      accessoriesID: product.accessoriesID,
      providerID: product.providerID,
      productID: product.productID,
      rowVersionBase64: product.rowVersionBase64
    });
    setIsEditMode(true);
    setIsModalOpen(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = {
      ...formData,
      accessoriesID: Number(formData.accessoriesID),
      providerID: Number(formData.providerID),
      status: Number(formData.status)
    };

    const success = isEditMode ? await updateProduct(payload) : await createProduct(payload);
    if (success) {
      setIsModalOpen(false);
      setFormData(initialFormState);
    }
  };

  const handleDeleteClick = async (id, rowVersion) => {
    if (window.confirm('Bạn có chắc chắn muốn xóa sản phẩm này?')) {
      await deleteProduct(id, rowVersion);
    }
  };

  // Filter
  const filteredProducts = products.filter(p => 
    p.productName.toLowerCase().includes(searchTerm.toLowerCase()) ||
    p.sku?.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="p-6 bg-gray-50 min-h-screen font-sans">
      
      {/* HEADER */}
      <div className="flex justify-between items-center mb-6">
        <div>
          <h1 className="text-2xl font-bold text-gray-800">Quản lý Sản phẩm</h1>
          <p className="text-sm text-gray-500">Hệ thống quản trị UrbanStep</p>
        </div>
        <button 
          onClick={handleOpenCreate}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded shadow transition"
        >
          <AddIcon fontSize="small" />
          <span className="font-medium">Thêm mới</span>
        </button>
      </div>

      {/* SEARCH */}
      <div className="mb-6 bg-white p-2 rounded shadow-sm border border-gray-200 flex items-center">
        <SearchIcon className="text-gray-400 m-2" />
        <input 
          type="text"
          placeholder="Tìm kiếm..."
          className="w-full p-2 outline-none text-gray-700"
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
        />
      </div>

      {/* TABLE */}
      <div className="bg-white rounded shadow border border-gray-200 overflow-hidden">
        <table className="w-full text-left border-collapse">
          <thead className="bg-gray-100 text-gray-600 uppercase text-xs font-bold">
            <tr>
              <th className="p-4 w-10"></th> {/* Cột mũi tên */}
              <th className="p-4 border-b">ID</th>
              <th className="p-4 border-b">Tên Sản Phẩm</th>
              <th className="p-4 border-b">SKU</th>
              <th className="p-4 border-b">Trạng thái</th>
              <th className="p-4 border-b text-center">Tác vụ</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-100">
            {loading ? (
              <tr><td colSpan="6" className="p-6 text-center text-gray-500">Đang tải dữ liệu...</td></tr>
            ) : filteredProducts.length === 0 ? (
              <tr><td colSpan="6" className="p-6 text-center text-gray-500">Không có dữ liệu.</td></tr>
            ) : (
              filteredProducts.map((item) => (
                <React.Fragment key={item.productID}>
                  {/* --- ROW CHÍNH --- */}
                  <tr 
                    onClick={() => handleToggleRow(item.productID)}
                    className="hover:bg-blue-50 transition cursor-pointer"
                  >
                    <td className="p-4">
                      <IconButton size="small">
                        {expandedRow === item.productID ? <KeyboardArrowUpIcon /> : <KeyboardArrowDownIcon />}
                      </IconButton>
                    </td>
                    <td className="p-4 text-gray-500 font-mono text-sm">#{item.productID}</td>
                    <td className="p-4 font-semibold text-gray-800">{item.productName}</td>
                    <td className="p-4 text-sm font-mono">{item.sku || '---'}</td>
                    <td className="p-4">
                      <Chip 
                        label={item.status === PRODUCT_STATUS.ACTIVE ? 'Active' : 'Inactive'}
                        color={item.status === PRODUCT_STATUS.ACTIVE ? 'success' : 'error'}
                        size="small"
                        variant="outlined"
                      />
                    </td>
                    <td className="p-4 text-center">
                      <IconButton onClick={(e) => handleMenuClick(e, item)} size="small">
                        <MoreVertIcon />
                      </IconButton>
                    </td>
                  </tr>

                  {/* --- ROW CHI TIẾT (COLLAPSE) --- */}
                  <tr>
                    <td colSpan={6} className="p-0 border-none">
                      <Collapse in={expandedRow === item.productID} timeout="auto" unmountOnExit>
                        <Box sx={{ margin: 2, padding: 3, backgroundColor: '#f8fafc', borderRadius: 2, border: '1px dashed #cbd5e1' }}>
                          <Typography variant="subtitle2" gutterBottom component="div" className="text-blue-600 uppercase font-bold mb-3">
                            Chi tiết sản phẩm
                          </Typography>
                          
                          <Grid container spacing={3}>
                            {/* Cột 1: Thông tin kỹ thuật */}
                            <Grid item xs={12} md={6}>
                              <div className="space-y-3 text-sm text-gray-600">
                                <div className="flex items-center gap-2">
                                  <KeyIcon fontSize="small" className="text-gray-400"/>
                                  <span className="font-semibold">Slug:</span> {item.slug}
                                </div>
                                <div className="flex items-center gap-2">
                                  <InventoryIcon fontSize="small" className="text-gray-400"/>
                                  <span className="font-semibold">Accessories ID:</span> {item.accessoriesID}
                                </div>
                                <div className="flex items-center gap-2">
                                  <StoreIcon fontSize="small" className="text-gray-400"/>
                                  <span className="font-semibold">Provider ID:</span> {item.providerID}
                                </div>
                              </div>
                            </Grid>

                            {/* Cột 2: Mô tả */}
                            <Grid item xs={12} md={6}>
                              <div className="flex gap-2">
                                <DescriptionIcon fontSize="small" className="text-gray-400 mt-1"/>
                                <div>
                                  <span className="font-semibold text-sm text-gray-600 block mb-1">Mô tả ngắn:</span>
                                  <p className="text-gray-500 italic text-sm leading-relaxed bg-white p-2 rounded border border-gray-100">
                                    {item.shortDescription || "Chưa có mô tả"}
                                  </p>
                                </div>
                              </div>
                            </Grid>
                          </Grid>
                        </Box>
                      </Collapse>
                    </td>
                  </tr>
                </React.Fragment>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* --- MENU ACTION (EDIT/DELETE) --- */}
      <Menu
        anchorEl={anchorEl}
        open={isMenuOpen}
        onClose={handleMenuClose}
        PaperProps={{ style: { boxShadow: '0px 4px 20px rgba(0,0,0,0.1)' } }}
      >
        <MenuItem onClick={handleEditFromMenu}>
          <ListItemIcon><EditIcon fontSize="small" /></ListItemIcon>
          <ListItemText>Chỉnh sửa</ListItemText>
        </MenuItem>
        <MenuItem onClick={handleDeleteFromMenu}>
          <ListItemIcon><DeleteIcon fontSize="small" color="error" /></ListItemIcon>
          <ListItemText sx={{ color: 'error.main' }}>Xóa sản phẩm</ListItemText>
        </MenuItem>
      </Menu>

      {/* --- MODAL FORM --- */}
      {isModalOpen && (
        <div 
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 backdrop-blur-sm"
          onClick={(e) => e.target === e.currentTarget && setIsModalOpen(false)}
        >
          <div className="bg-white rounded-xl shadow-2xl w-full max-w-2xl max-h-[90vh] overflow-y-auto">
            <div className="flex justify-between items-center p-6 border-b sticky top-0 bg-white z-10">
              <h2 className="text-xl font-bold">{isEditMode ? 'Cập nhật' : 'Thêm mới'}</h2>
              <IconButton onClick={() => setIsModalOpen(false)}><CloseIcon /></IconButton>
            </div>
            
            <form onSubmit={handleSubmit} className="p-6 space-y-4">
               {/* FORM INPUTS (GIỮ NGUYÊN NHƯ CŨ) */}
               <div className="grid grid-cols-2 gap-4">
                  <div className="col-span-2">
                     <label className="block text-sm font-medium mb-1">Tên sản phẩm *</label>
                     <input required className="w-full border rounded p-2 outline-blue-500"
                        value={formData.productName} onChange={e => setFormData({...formData, productName: e.target.value})} />
                  </div>
                  <div>
                     <label className="block text-sm font-medium mb-1">SKU</label>
                     <input className="w-full border rounded p-2 outline-blue-500"
                        value={formData.sku} onChange={e => setFormData({...formData, sku: e.target.value})} />
                  </div>
                  <div>
                     <label className="block text-sm font-medium mb-1">Slug *</label>
                     <input required className="w-full border rounded p-2 outline-blue-500"
                        value={formData.slug} onChange={e => setFormData({...formData, slug: e.target.value})} />
                  </div>
                  <div>
                     <label className="block text-sm font-medium mb-1">Accessories ID *</label>
                     <input required type="number" className="w-full border rounded p-2 outline-blue-500"
                        value={formData.accessoriesID} onChange={e => setFormData({...formData, accessoriesID: e.target.value})} />
                  </div>
                  <div>
                     <label className="block text-sm font-medium mb-1">Provider ID *</label>
                     <input required type="number" className="w-full border rounded p-2 outline-blue-500"
                        value={formData.providerID} onChange={e => setFormData({...formData, providerID: e.target.value})} />
                  </div>
                  <div className="col-span-2">
                     <label className="block text-sm font-medium mb-1">Trạng thái</label>
                     <select className="w-full border rounded p-2 outline-blue-500 bg-white"
                        value={formData.status} onChange={e => setFormData({...formData, status: Number(e.target.value)})}>
                        <option value={PRODUCT_STATUS.ACTIVE}>Active</option>
                        <option value={PRODUCT_STATUS.INACTIVE}>Inactive</option>
                     </select>
                  </div>
                  <div className="col-span-2">
                     <label className="block text-sm font-medium mb-1">Mô tả ngắn</label>
                     <textarea rows={3} className="w-full border rounded p-2 outline-blue-500 resize-none"
                        value={formData.shortDescription} onChange={e => setFormData({...formData, shortDescription: e.target.value})} />
                  </div>
               </div>

               <div className="flex justify-end gap-3 mt-6 pt-4 border-t">
                  <button type="button" onClick={() => setIsModalOpen(false)} className="px-4 py-2 text-gray-600 hover:bg-gray-100 rounded">Hủy</button>
                  <button type="submit" disabled={loading} className="px-4 py-2 bg-blue-600 text-white hover:bg-blue-700 rounded flex items-center gap-2">
                     <SaveIcon fontSize="small"/> {loading ? 'Đang lưu...' : 'Lưu lại'}
                  </button>
               </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}