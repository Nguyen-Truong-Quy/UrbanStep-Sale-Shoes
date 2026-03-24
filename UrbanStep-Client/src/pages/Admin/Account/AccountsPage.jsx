import React, { useState } from 'react';
import useAccounts from '../../../hooks/useAccounts';

// --- COMPONENT MODAL NHỎ ĐỂ KHÓA/MỞ KHÓA ---
const ActionModal = ({ isOpen, onClose, onSubmit, title, isLocking }) => {
    const [reason, setReason] = useState('');
    const [date, setDate] = useState('');

    if (!isOpen) return null;

    const handleSubmit = () => {
        onSubmit(reason, date);
        setReason('');
        setDate('');
    };

    return (
       <div className="fixed inset-0 z-[1300] flex items-center justify-center bg-black bg-opacity-50">
            <div className="p-6 bg-white rounded-lg shadow-xl w-96 animate-fade-in-up">
                <h3 className={`text-lg font-bold mb-4 ${isLocking ? 'text-red-600' : 'text-green-600'}`}>
                    {title}
                </h3>
                
                {/* Nhập lý do */}
                <div className="mb-4">
                    <label className="block mb-1 text-sm font-medium text-gray-700">Lý do *</label>
                    <textarea 
                        className="w-full p-2 border rounded outline-none focus:ring-2 focus:ring-blue-500"
                        rows="3"
                        value={reason}
                        onChange={(e) => setReason(e.target.value)}
                        placeholder="Nhập lý do thực hiện..."
                    />
                </div>

                {/* Nếu là Khóa thì cần chọn ngày mở */}
                {isLocking && (
                    <div className="mb-6">
                        <label className="block mb-1 text-sm font-medium text-gray-700">Khóa đến ngày</label>
                        <input 
                            type="datetime-local"
                            className="w-full p-2 border rounded outline-none focus:ring-2 focus:ring-blue-500"
                            value={date}
                            onChange={(e) => setDate(e.target.value)}
                        />
                    </div>
                )}

                <div className="flex justify-end gap-2">
                    <button onClick={onClose} className="px-4 py-2 bg-gray-200 rounded hover:bg-gray-300">Hủy</button>
                    <button 
                        onClick={handleSubmit} 
                        disabled={!reason}
                        className={`px-4 py-2 text-white rounded ${isLocking ? 'bg-red-600 hover:bg-red-700' : 'bg-green-600 hover:bg-green-700'} disabled:opacity-50`}
                    >
                        Xác nhận
                    </button>
                </div>
            </div>
        </div>
    );
};

// --- COMPONENT CHÍNH ---
const AccountsPage = () => {
    const { 
        accounts, isLoading, error, 
        searchTerm, setSearchTerm, 
        selectedRole, setSelectedRole,
        lockAccount, unlockAccount 
    } = useAccounts();

    // State cho Modal
    const [modalConfig, setModalConfig] = useState({ isOpen: false, type: '', accountId: null });

    // Mở Modal Khóa
    const openLockModal = (id) => {
        setModalConfig({ isOpen: true, type: 'LOCK', accountId: id });
    };

    // Mở Modal Mở Khóa
    const openUnlockModal = (id) => {
        setModalConfig({ isOpen: true, type: 'UNLOCK', accountId: id });
    };

    // Xử lý Submit Modal
    const handleModalSubmit = async (reason, date) => {
        if (modalConfig.type === 'LOCK') {
            await lockAccount(modalConfig.accountId, reason, date);
        } else {
            await unlockAccount(modalConfig.accountId, reason);
        }
        setModalConfig({ ...modalConfig, isOpen: false });
    };

    if (isLoading) return <div className="p-10 text-center text-gray-500 animate-pulse">Đang tải danh sách tài khoản...</div>;
    if (error) return <div className="p-10 text-center text-red-500">{error}</div>;

    return (
        <div className="min-h-screen p-6 bg-gray-50">
            {/* Header */}
            <div className="mb-6">
                <h1 className="text-2xl font-bold text-gray-800">Quản lý Tài khoản</h1>
                <p className="text-sm text-gray-500">Quản lý quyền truy cập và trạng thái người dùng</p>
            </div>

            {/* Filter & Search */}
            <div className="flex flex-col items-center justify-between gap-4 p-4 bg-white border-b border-gray-100 shadow-sm rounded-t-xl md:flex-row">
                
                {/* Tabs Filter Role */}
                <div className="flex p-1 space-x-2 bg-gray-100 rounded-lg">
                    {[
                        { id: 0, label: 'Tất cả' },
                        { id: 1, label: 'Admin' }, 
                        { id: 2, label: 'Khách hàng' }       
                    ].map((tab) => (
                        <button
                            key={tab.id}
                            onClick={() => setSelectedRole(tab.id)}
                            className={`px-4 py-2 text-sm font-medium rounded-md transition-all ${
                                selectedRole === tab.id 
                                ? 'bg-white text-blue-600 shadow-sm' 
                                : 'text-gray-500 hover:text-gray-700'
                            }`}
                        >
                            {tab.label}
                        </button>
                    ))}
                </div>

                {/* Search */}
                <div className="relative w-full md:w-64">
                    <input
                        type="text"
                        className="w-full py-2 pl-10 pr-3 transition border rounded-lg outline-none bg-gray-50 focus:bg-white focus:ring-2 focus:ring-blue-500"
                        placeholder="Tìm theo Email, Tên..."
                        value={searchTerm}
                        onChange={(e) => setSearchTerm(e.target.value)}
                    />
                    <svg className="w-5 h-5 text-gray-400 absolute left-3 top-2.5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                    </svg>
                </div>
            </div>

            {/* Table */}
            <div className="overflow-hidden bg-white border border-t-0 border-gray-200 shadow-sm rounded-b-xl">
                <table className="min-w-full divide-y divide-gray-200">
                    <thead className="bg-gray-50">
                        <tr>
                            <th className="px-6 py-3 text-xs font-medium tracking-wider text-left text-gray-500 uppercase">ID</th>
                            <th className="px-6 py-3 text-xs font-medium tracking-wider text-left text-gray-500 uppercase">Tài khoản</th>
                            <th className="px-6 py-3 text-xs font-medium tracking-wider text-left text-gray-500 uppercase">Vai trò</th>
                            <th className="px-6 py-3 text-xs font-medium tracking-wider text-center text-gray-500 uppercase">Trạng thái</th>
                            <th className="px-6 py-3 text-xs font-medium tracking-wider text-center text-gray-500 uppercase">Hành động</th>
                        </tr>
                    </thead>
                    <tbody className="bg-white divide-y divide-gray-200">
                        {accounts.map((acc) => (
                            <tr key={acc.idAccount} className="hover:bg-gray-50">
                                <td className="px-6 py-4 text-sm text-gray-500 whitespace-nowrap">#{acc.idAccount}</td>
                                <td className="px-6 py-4 whitespace-nowrap">
                                    <div className="text-sm font-medium text-gray-900">{acc.email || acc.username}</div>
                                </td>
                                <td className="px-6 py-4 text-sm text-gray-600 whitespace-nowrap">
                                    {acc.tenRole || 'Customer'}
                                </td>
                                <td className="px-6 py-4 text-center whitespace-nowrap">
                                    {acc.isLocked ? (
                                        <span className="inline-flex px-2 text-xs font-semibold leading-5 text-red-800 bg-red-100 rounded-full">
                                            Đã khóa
                                        </span>
                                    ) : (
                                        <span className="inline-flex px-2 text-xs font-semibold leading-5 text-green-800 bg-green-100 rounded-full">
                                            Hoạt động
                                        </span>
                                    )}
                                </td>
                                <td className="px-6 py-4 text-sm font-medium text-center whitespace-nowrap">
                                    {acc.isLocked ?  (
                                        <button 
                                            onClick={() => openUnlockModal(acc.idAccount)}
                                            className="px-3 py-1 font-bold text-green-600 border border-green-200 rounded hover:text-green-900 hover:bg-green-50"
                                        >
                                            Mở khóa
                                        </button>
                                    ) : (
                                        <button 
                                            onClick={() => openLockModal(acc.idAccount)}
                                            className="px-3 py-1 font-bold text-red-600 border border-red-200 rounded hover:text-red-900 hover:bg-red-50"
                                        >
                                            Khóa
                                        </button>
                                    )}
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
                {accounts.length === 0 && (
                    <div className="p-10 text-center text-gray-500">Không tìm thấy tài khoản nào.</div>
                )}
            </div>

            {/* Modal Popup */}
            <ActionModal 
                isOpen={modalConfig.isOpen}
                onClose={() => setModalConfig({ ...modalConfig, isOpen: false })}
                onSubmit={handleModalSubmit}
                title={modalConfig.type === 'LOCK' ? 'Khóa Tài Khoản' : 'Mở Khóa Tài Khoản'}
                isLocking={modalConfig.type === 'LOCK'}
            />
        </div>
    );
};

export default AccountsPage;
