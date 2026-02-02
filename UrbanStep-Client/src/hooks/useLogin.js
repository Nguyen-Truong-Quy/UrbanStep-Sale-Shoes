import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../Context/AuthProvider';
import { loginApi } from '../api/auth';
import { googleLoginApi } from '../api/auth';

const useLogin = () => {
    const { setAuth } = useAuth();

    const navigate = useNavigate();
    
    const [isLoading, setIsLoading] = useState(false);

    const [error, setError] = useState('');

    const login = async (email, password) => {
        setIsLoading(true);
        setError('');
        
        try {
            // 1. Gọi API (đã tách ở Bước 1)
            const response = await loginApi(email, password);
            
            const data = response.data;

            // 2. Lưu vào Context
            setAuth({ 
                accessToken: data.accessToken, 
                role: data.role,
                user: data.email
            });

            // 3. Điều hướng (Logic nghiệp vụ)
            if (data.role === 'Admin') navigate('/admin-dashboard');
            else if (data.role === 'Customer') navigate('/home');
            else navigate('/');

        } catch (err) {
            // Xử lý lỗi tập trung
            if (!err?.response) {
                setError('Không có phản hồi từ Server');
            } else if (err.response?.status === 400 || err.response?.status === 404) {
                setError('Sai tài khoản hoặc mật khẩu');
            } else {
                setError('Đăng nhập thất bại');
            }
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

            setAuth({ 
                accessToken: data.accessToken, 
                role: data.role,
                user: data.email,
                avatar: data.avatar // Lưu thêm avatar từ backend
            });

            // Điều hướng dựa trên role
            if (data.role === 'Admin') navigate('/admin-dashboard');
            else navigate('/home');

        } catch (err) {
            setError(err.response?.data?.message || 'Google Login failed');
        } finally {
            setIsLoading(false);
        }
    };

    // Return ra những thứ Component cần dùng
    return { login,loginWithGoogle, isLoading, error };
};

export default useLogin;