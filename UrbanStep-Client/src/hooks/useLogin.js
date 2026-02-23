import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../Context/AuthProvider';
import { loginApi, googleLoginApi, facebookLoginAPI } from '../api/auth';
const useLogin = () => {
    const { setAuth } = useAuth();

    const navigate = useNavigate();
    
    const [isLoading, setIsLoading] = useState(false);

    const [error, setError] = useState('');

    // --- Xử lý kết quả trả về chung ---
    const handleAuthEmailSuccess = (data) => {
        setAuth({ 
            accessToken: data.accessToken, 
            role: data.roleName || data.role, // Backend trả về RoleName hoặc role
            user: data.email,
            avatar: data.avatar 
        });

        if (data.roleName === 'Admin' || data.role === 'Admin') navigate('/admin-dashboard');
        else navigate('/home');
    };

    const handleAuthLocalSuccess = (data) => {
        setAuth({ 
            accessToken: data.accessToken, 
            role: data.roleName || data.role, // Backend trả về RoleName hoặc role
            user: data.username,
        });

        if (data.roleName === 'Admin' || data.role === 'Admin') navigate('/admin-dashboard');
        else navigate('/home');
    };

    // 1. LOCAL LOGIN
    const login = async (userName, password) => {
        setIsLoading(true);
        setError('');
        try {
            const response = await loginApi(userName, password);
            handleAuthLocalSuccess(response.data);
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
            // GoogleLogin_UC cần thông tin từ idToken (hoặc DTO từ backend parse ra)
            const response = await googleLoginApi(idToken);
            handleAuthEmailSuccess(response.data);
        } catch (err) {
            handleError(err);
        } finally {
            setIsLoading(false);
        }
    };
    // Hàm báo lỗi chung
    const handleError = (err) => {
        if (!err?.response) {
            setError('Không có phản hồi từ Server');
        } else {
            setError(err.response?.data?.message || 'Đăng nhập thất bại');
        }
    };
    const loginWithFacebook = async (accessToken) => {
        setIsLoading(true);
        setError(null);
        try {
            console.log("Đang gửi token xuống Backend...", accessToken);
            const response = await facebookLoginAPI(accessToken);
            
            console.log("Backend trả về:", response.data);
            const data = response.data;
            
            // 1. Lưu thông tin User
            setAuth({ 
                accessToken: data.accessToken, 
                role: data.role, 
                accountId: data.accountId,
                avatar: data.avatar 
            });
            
            console.log("Đang chuyển hướng theo Role:", data.role);

            // 2. SỬA LẠI ĐOẠN NÀY: Kiểm tra Role để điều hướng đúng
            if (data.role === 'Admin') {
                navigate('/admin-dashboard');
            } else if (data.role === 'Customer') {
                navigate('/home');
            } else {
                navigate('/');
            }
            console.clear();
        } catch (err) {
            console.error("Lỗi:", err);
            setError(err.response?.data?.message || "Đăng nhập Facebook thất bại.");
        } finally {
            setIsLoading(false);
        }
    };
    // Return ra những thứ Component cần dùng
    return { login,loginWithGoogle,loginWithFacebook, isLoading, error };
};


export default useLogin;