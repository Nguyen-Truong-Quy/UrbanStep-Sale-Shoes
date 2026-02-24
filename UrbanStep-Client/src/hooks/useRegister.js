import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { registerApi } from '../api/auth';

const useRegister = () => {
    const navigate = useNavigate();
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState('');
    
    // Quản lý Step (1: Tài khoản, 2: Cá nhân)
    const [step, setStep] = useState(1);

    // Form Data tổng hợp
    const [formData, setFormData] = useState({
        accountName: '',
        password: '',
        email: '',
        confirmPassword: '',
        userName: '', // Map với Customer Name
        phone: '',
        address: '',
        date: '' // Ngày sinh
    });

    const handleChange = (e) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    // Chuyển sang bước 2 (Validate sơ bộ)
    const nextStep = () => {
        setError('');
        if (!formData.accountName || !formData.email || !formData.password || !formData.confirmPassword) {
            setError('Vui lòng điền đầy đủ thông tin tài khoản');
            return;
        }
        
        // Validate định dạng Email cơ bản (Optional)
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (!emailRegex.test(formData.email)) {
            setError('Email không hợp lệ');
            return;
        }

        // Kiểm tra Username có dấu cách không (UX tốt)
        if (formData.accountName.includes(' ')) {
             setError('Username không được chứa khoảng trắng');
             return;
        }
        if (formData.password !== formData.confirmPassword) {
            setError('Mật khẩu nhập lại không khớp');
            return;
        }
        setStep(2);
    };

    const prevStep = () => setStep(1);

    // Gửi dữ liệu lên Server
    const register = async () => {
        setIsLoading(true);
        setError('');
        try {
            // Chuẩn bị payload đúng với DTO Backend
            const payload = {
                // 1. userName: Tên đăng nhập (lấy từ Step 1)
                userName: formData.accountName.trim(), 

                // 2. password: Mật khẩu
                password: formData.password,
                
                //3.Email: Email khách hàng
                email: formData.email.trim(),

                // 4. customerName: Tên hiển thị (lấy từ Step 2 - Full Name)
                customerName: formData.userName.trim(), 

                // 5. Các trường phụ
                address: formData.address,
                phone: formData.phone,
                description_User: "New User", 
                date: formData.date ? new Date(formData.date).toISOString() : new Date().toISOString()
            };

            await registerApi(payload);
            
            // Thành công -> Chuyển về Login
            alert("Đăng ký thành công! Vui lòng đăng nhập.");
            navigate('/'); 

        } catch (err) {
            if (err.response?.data?.message) {
                setError(err.response.data.message); // Lỗi từ Backend (ValidationException)
            } else {
                setError('Đăng ký thất bại. Vui lòng thử lại.');
            }
        } finally {
            setIsLoading(false);
        }
    };

    return { step, formData, error, isLoading, handleChange, nextStep, prevStep, register };
};

export default useRegister;