import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import useRefreshToken from './useRefreshToken';
import { useAuth } from '../Context/AuthProvider';

const useAutoLogin = () => {
    const [isLoading, setIsLoading] = useState(true);
    const refresh = useRefreshToken();
    const { auth } = useAuth();
    const navigate = useNavigate();

    useEffect(() => {
        const checkLogin = async () => {
            try {
                // 1. Nếu đã có token trong RAM (Context) thì không cần check nữa
                if (auth?.accessToken) {
                    navigateBasedOnRole(auth.role);
                    return; 
                }

                // 2. Nếu chưa có, thử gọi API refresh (Gửi Cookie đi)

                const data = await refresh(); 
            
                if (data && data.role) {
                     navigateBasedOnRole(data.role);
                }

            } catch (error) {
                // 3. Nếu lỗi (Cookie hết hạn/không có) -> Không làm gì cả
                console.log("Không thể tự động đăng nhập:", error);
            } finally {
                // 4. Luôn tắt loading dù thành công hay thất bại
                setIsLoading(false);
            }
        };

        checkLogin();
    }, []);

    // Hàm phụ để điều hướng
    const navigateBasedOnRole = (role) => {
        if (role === 'Admin') navigate('/admin-dashboard');
        else if (role === 'Customer') navigate('/home');
        else navigate('/');
    };

    return isLoading; // Hook này chỉ trả về trạng thái: Có đang check không?
};

export default useAutoLogin;