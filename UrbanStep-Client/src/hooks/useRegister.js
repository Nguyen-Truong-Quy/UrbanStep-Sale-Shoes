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
        email: '',
        password: '',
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
        if (!formData.email || !formData.password || !formData.confirmPassword) {
            setError('Vui lòng điền đầy đủ thông tin tài khoản');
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
                UserName: formData.userName,
                Email: formData.email,
                Password: formData.password,
                address: formData.address,
                phone: formData.phone,
                Date: formData.date ? new Date(formData.date).toISOString() : null,
                Description_User: "New User Registration" // Mặc định hoặc cho nhập thêm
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

    return { 
        step, 
        formData, 
        error, 
        isLoading, 
        handleChange, 
        nextStep, 
        prevStep, 
        register 
    };
};

export default useRegister;