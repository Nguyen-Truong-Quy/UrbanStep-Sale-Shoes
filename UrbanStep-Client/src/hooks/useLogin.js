import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../Context/AuthProvider';
import { loginApi } from '../api/auth';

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

    // Return ra những thứ Component cần dùng
    return { login, isLoading, error };
};

export default useLogin;