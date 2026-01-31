import React, { useState } from 'react';
import useProvider from '../../../hooks/useProvider';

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
  Grid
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
  Business as BusinessIcon,
  Badge as BadgeIcon
} from '@mui/icons-material';

export default function ProviderManagement() {
  const { 
    providers, 
    loading, 
    error, 
    createProvider, 
    updateProvider, 
    deleteProvider 
  } = useProvider();

  // --- State UI ---
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isEditMode, setIsEditMode] = useState(false);
  
  // State Menu Dropdown
  const [anchorEl, setAnchorEl] = useState(null);
  const [selectedItemForMenu, setSelectedItemForMenu] = useState(null);
  const isMenuOpen = Boolean(anchorEl);

  // State Expand Row
  const [expandedRow, setExpandedRow] = useState(null);

  // State Form & Search
  const initialFormState = {
    providerName: '',
    providerID: null
  };
  const [formData, setFormData] = useState(initialFormState);
  const [searchTerm, setSearchTerm] = useState('');

  // ---------------- HANDLERS ----------------

  // Toggle Row Detail
  const handleToggleRow = (id) => {
    setExpandedRow(expandedRow === id ? null : id);
  };

  // Menu Handlers
  const handleMenuClick = (event, item) => {
    event.stopPropagation(); // Ngăn click row
    setAnchorEl(event.currentTarget);
    setSelectedItemForMenu(item);
  };

  const handleMenuClose = () => {
    setAnchorEl(null);
    setSelectedItemForMenu(null);
  };

  const handleEditFromMenu = () => {
    if (selectedItemForMenu) handleOpenEdit(selectedItemForMenu);
    handleMenuClose();
  };

  const handleDeleteFromMenu = () => {
    if (selectedItemForMenu) {
      handleDeleteClick(selectedItemForMenu.providerID);
    }
    handleMenuClose();
  };

  // Modal Handlers
  const handleOpenCreate = () => {
    setFormData(initialFormState);
    setIsEditMode(false);
    setIsModalOpen(true);
  };

  const handleOpenEdit = (item) => {
    setFormData({
      providerName: item.providerName,
      providerID: item.providerID
    });
    setIsEditMode(true);
    setIsModalOpen(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = { providerName: formData.providerName };

    let success = false;
    if (isEditMode) {
      success = await updateProvider(formData.providerID, payload);
    } else {
      success = await createProvider(payload);
    }

    if (success) {
      setIsModalOpen(false);
      setFormData(initialFormState);
    }
  };

  const handleDeleteClick = async (id) => {
    if (window.confirm('Bạn có chắc chắn muốn xóa nhà cung cấp này?')) {
      await deleteProvider(id);
    }
  };

  // Filter
  const filteredList = providers.filter(p => 
    p.providerName.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="p-6 bg-gray-50 min-h-screen font-sans">
      
      {/* HEADER */}
      <div className="flex justify-between items-center mb-6">
        <div>
          <h1 className="text-2xl font-bold text-gray-800">Nhà Cung Cấp</h1>
          <p className="text-sm text-gray-500">Quản lý đối tác cung ứng</p>
        </div>
        <button 
          onClick={handleOpenCreate}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded shadow transition"
        >
          <AddIcon fontSize="small" />
          <span className="font-medium">Thêm mới</span>
        </button>
      </div>

      {/* ERROR */}
      {error && (
        <div className="mb-4 p-4 bg-red-50 border border-red-200 text-red-700 rounded flex items-center gap-2">
          <WarningIcon color="error" />
          <span>{error}</span>
        </div>
      )}

      {/* SEARCH */}
      <div className="mb-6 bg-white p-2 rounded shadow-sm border border-gray-200 flex items-center">
        <SearchIcon className="text-gray-400 m-2" />
        <input 
          type="text"
          placeholder="Tìm kiếm nhà cung cấp..."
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
              <th className="p-4 w-10"></th>
              <th className="p-4 border-b">ID</th>
              <th className="p-4 border-b">Tên Nhà Cung Cấp</th>
              <th className="p-4 border-b text-center">Tác vụ</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-100">
            {loading ? (
              <tr><td colSpan="4" className="p-6 text-center text-gray-500">Đang tải dữ liệu...</td></tr>
            ) : filteredList.length === 0 ? (
              <tr><td colSpan="4" className="p-6 text-center text-gray-500">Không tìm thấy dữ liệu.</td></tr>
            ) : (
              filteredList.map((item) => (
                <React.Fragment key={item.providerID}>
                  {/* MAIN ROW */}
                  <tr 
                    onClick={() => handleToggleRow(item.providerID)}
                    className="hover:bg-blue-50 transition cursor-pointer"
                  >
                    <td className="p-4">
                      <IconButton size="small">
                        {expandedRow === item.providerID ? <KeyboardArrowUpIcon /> : <KeyboardArrowDownIcon />}
                      </IconButton>
                    </td>
                    <td className="p-4 text-gray-500 font-mono text-sm">#{item.providerID}</td>
                    <td className="p-4 font-semibold text-gray-800">
                        <div className="flex items-center gap-2">
                            <BusinessIcon fontSize="small" className="text-blue-500" />
                            {item.providerName}
                        </div>
                    </td>
                    <td className="p-4 text-center">
                      <IconButton onClick={(e) => handleMenuClick(e, item)} size="small">
                        <MoreVertIcon />
                      </IconButton>
                    </td>
                  </tr>

                  {/* DETAIL ROW */}
                  <tr>
                    <td colSpan={4} className="p-0 border-none">
                      <Collapse in={expandedRow === item.providerID} timeout="auto" unmountOnExit>
                        <Box sx={{ margin: 2, padding: 3, backgroundColor: '#f8fafc', borderRadius: 2, border: '1px dashed #cbd5e1' }}>
                          <Typography variant="subtitle2" gutterBottom className="text-blue-600 uppercase font-bold mb-3">
                            Thông tin chi tiết
                          </Typography>
                          <Grid container spacing={3}>
                            <Grid item xs={12}>
                              <div className="flex items-center gap-3 text-sm text-gray-600">
                                <BadgeIcon fontSize="small" />
                                <span className="font-semibold">System ID:</span> {item.providerID}
                                <span className="mx-2">|</span>
                                <BusinessIcon fontSize="small" />
                                <span className="font-semibold">Display Name:</span> {item.providerName}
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

      {/* MENU ACTION */}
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
          <ListItemText sx={{ color: 'error.main' }}>Xóa</ListItemText>
        </MenuItem>
      </Menu>

      {/* MODAL FORM */}
      {isModalOpen && (
        <div 
          className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 backdrop-blur-sm"
          onClick={(e) => e.target === e.currentTarget && setIsModalOpen(false)}
        >
          <div className="bg-white rounded-xl shadow-2xl w-full max-w-md animate-scale-in">
            <div className="flex justify-between items-center p-6 border-b">
              <h2 className="text-xl font-bold">{isEditMode ? 'Cập nhật' : 'Thêm mới'}</h2>
              <IconButton onClick={() => setIsModalOpen(false)}><CloseIcon /></IconButton>
            </div>
            
            <form onSubmit={handleSubmit} className="p-6 space-y-4">
              <div>
                <label className="block text-sm font-medium mb-1 text-gray-700">Tên Nhà Cung Cấp *</label>
                <input 
                  required 
                  type="text" 
                  className="w-full border border-gray-300 rounded-lg p-2.5 focus:ring-2 focus:ring-blue-500 outline-none transition"
                  value={formData.providerName} 
                  onChange={e => setFormData({...formData, providerName: e.target.value})} 
                  placeholder="Nhập tên nhà cung cấp..."
                />
              </div>

              <div className="flex justify-end gap-3 mt-6 pt-4 border-t">
                <button 
                  type="button" 
                  onClick={() => setIsModalOpen(false)} 
                  className="px-4 py-2 text-gray-600 hover:bg-gray-100 rounded-lg transition"
                >
                  Hủy
                </button>
                <button 
                  type="submit" 
                  disabled={loading} 
                  className="px-4 py-2 bg-blue-600 text-white hover:bg-blue-700 rounded-lg flex items-center gap-2 shadow-lg transition"
                >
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