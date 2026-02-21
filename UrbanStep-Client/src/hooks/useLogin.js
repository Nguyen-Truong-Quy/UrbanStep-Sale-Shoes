import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../Context/AuthProvider';
import { loginApi, googleLoginApi, facebookLoginAPI } from '../api/auth';

const useLogin = () => {
    const { setAuth } = useAuth();
    const navigate = useNavigate();
    
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState('');

    // --- HÀM XỬ LÝ CHUNG CHO CẢ 3 PHƯƠNG THỨC ---
    const handleAuthSuccess = (data) => {
        setAuth({ 
            accessToken: data.accessToken, 
            accountId: data.accountId,
            role: data.roleName || data.role, 
            // Ưu tiên lấy identifier (từ DTO mới), nếu không có thì lấy username, không có nữa thì lấy email (Google/FB)
            user: data.identifier || data.userName || data.username || data.email,
            avatar: data.avatar 
        });

        // Điều hướng dựa trên Role
        const userRole = data.roleName || data.role;
        if (userRole === 'Admin') {
            navigate('/admin-dashboard');
        } else if (userRole === 'Customer') {
            navigate('/home');
        } else {
            navigate('/');
        }
    };

    // Hàm báo lỗi chung
    const handleError = (err, defaultMsg) => {
        if (!err?.response) {
            setError('Không có phản hồi từ Server');
        } else {
            setError(err.response?.data?.message || defaultMsg);
        }
    };

    // 1. LOCAL LOGIN
    const login = async (identifier, password) => {
        setIsLoading(true);
        setError('');
        try {
            // Đảm bảo trong auth.js, loginApi gửi đúng body có trường 'identifier'
            const response = await loginApi(identifier, password);
            handleAuthSuccess(response.data);
        } catch (err) {
            handleError(err, 'Sai tài khoản hoặc mật khẩu');
        } finally {
            setIsLoading(false);
        }
    };

    // 2. GOOGLE LOGIN
    const loginWithGoogle = async (idToken) => {
        setIsLoading(true);
        setError('');
        try {
            const response = await googleLoginApi(idToken);
            handleAuthSuccess(response.data);
        } catch (err) {
            handleError(err, 'Đăng nhập Google thất bại');
        } finally {
            setIsLoading(false);
        }
    };

    // 3. FACEBOOK LOGIN
    const loginWithFacebook = async (accessToken) => {
        setIsLoading(true);
        setError('');
        try {
            const response = await facebookLoginAPI(accessToken);
            handleAuthSuccess(response.data);
        } catch (err) {
            handleError(err, 'Đăng nhập Facebook thất bại');
        } finally {
            setIsLoading(false);
        }
    };

    return { 
        login, 
        loginWithGoogle, 
        loginWithFacebook, 
        isLoading, 
        error, 
        setError 
    };
};

export default useLogin;