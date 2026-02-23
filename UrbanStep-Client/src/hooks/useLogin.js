import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../Context/AuthProvider';
import { loginApi, googleLoginApi, facebookLoginAPI } from '../api/auth';

const useLogin = () => {
    const { setAuth } = useAuth();
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState('');

  const finalizeLogin = (data) => {
    const userRole = data.roleName || data.role;
    
    setAuth({
        accessToken: data.accessToken,
        role: userRole,
        user: data.username || data.email,
        accountId: data.accountId,
        avatar: data.avatar // Cập nhật avatar vào đây
    });

    if (userRole === 'Admin') {
        navigate('/admin-dashboard');
        // XÓA DÒNG "avatar: data.avatar" Ở ĐÂY - NÓ ĐANG GÂY LỖI CÚ PHÁP
    } else if (userRole === 'Customer') {
        navigate('/home'); 
    } else {
        navigate('/');
    }
};

    const handleError = (err) => {
        console.error("Full Error Object:", err); 
        if (!err?.response) {
            setError('Không có phản hồi từ Server (Kiểm tra lại Backend)');
        } else {
            // Log mã lỗi (401, 500, v.v.) để dễ debug
            console.log("Status:", err.response.status);
            setError(err.response?.data?.message || 'Đăng nhập thất bại');
        }
    };

    const login = async (userName, password) => {
        setIsLoading(true);
        setError('');
        try {
            const response = await loginApi(userName, password);
            finalizeLogin(response.data);
        } catch (err) {
            handleError(err);
        } finally {
            setIsLoading(false);
        }
    };

   const loginWithGoogle = async (idToken) => {
        setIsLoading(true);
        setError('');
        try {
            const response = await googleLoginApi(idToken);
            const data = response.data;
            // SỬA TÊN HÀM Ở ĐÂY: Thay handleAuthEmailSuccess bằng finalizeLogin
            finalizeLogin(data); 
        } catch (err) {
            handleError(err);
        } finally {
            setIsLoading(false);
        }
    };

    const loginWithFacebook = async (accessToken) => {
        setIsLoading(true);
        setError('');
        try {
            const response = await facebookLoginAPI(accessToken);
            finalizeLogin(response.data);
        } catch (err) {
            handleError(err);
        } finally {
            setIsLoading(false);
        }
    };

    return { login, loginWithGoogle, loginWithFacebook, isLoading, error };
};

export default useLogin;