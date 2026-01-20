// src/hooks/useAccounts.js
import { useState, useEffect } from 'react';

// Import named export (có dấu ngoặc nhọn) để khớp với file api
import { 
    getAllAccounts, 
    createAccount, 
    updateAccount, 
    deleteAccount 
} from '../api/accounts';

export default function useAccounts() {
    const [accounts, setAccounts] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    // Load danh sách lúc đầu
    useEffect(() => {
        fetchAccounts();
    }, []);

    const fetchAccounts = async () => {
        setLoading(true);
        try {
            const data = await getAllAccounts();
            setAccounts(data);
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    };

    // Hàm xử lý thêm mới (Gọi hàm createAccount từ API)
    const handleCreateAccount = async (newAccountData) => {
        setLoading(true);
        try {
            // Gọi API
            const createdAccount = await createAccount(newAccountData);
            
            // Cập nhật state (thêm vào list hiện tại mà không cần load lại trang)
            setAccounts((prev) => [...prev, createdAccount]);
            return true; // Trả về true nếu thành công
        } catch (err) {
            setError(err.message);
            return false;
        } finally {
            setLoading(false);
        }
    };

    // ... Các hàm update, delete tương tự

    return { 
        accounts, 
        loading, 
        error, 
        createAccount: handleCreateAccount, // Export hàm này ra để component dùng
        refresh: fetchAccounts
    };
}