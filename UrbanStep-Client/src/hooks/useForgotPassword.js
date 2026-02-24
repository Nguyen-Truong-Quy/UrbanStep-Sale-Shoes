import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { requestOtpApi, verifyOtpApi, resetPasswordApi } from '../api/resetPass';

const useForgotPassword = () => {
    const navigate = useNavigate();
    
    // Step 1: Input Email, Step 2: Input OTP, Step 3: New Password
    const [step, setStep] = useState(1);
    
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState('');
    const [message, setMessage] = useState(''); // Thông báo thành công (vd: Đã gửi mail)

    const [email, setEmail] = useState('');
    const [otp, setOtp] = useState('');
    const [newPassword, setNewPassword] = useState('');
    const [confirmPassword, setConfirmPassword] = useState('');

    // --- BƯỚC 1: GỬI OTP ---
    const handleRequestOtp = async (e) => {
        e.preventDefault();
        setIsLoading(true);
        setError('');
        setMessage('');

        try {
            await requestOtpApi(email);
            setMessage(`Mã OTP đã được gửi đến ${email}. Vui lòng kiểm tra hộp thư.`);
            setStep(2); // Chuyển sang bước nhập OTP
        } catch (err) {
            setError(err.response?.data?.message || "Không thể gửi OTP. Vui lòng thử lại.");
        } finally {
            setIsLoading(false);
        }
    };

    // --- BƯỚC 2: XÁC THỰC OTP ---
    const handleVerifyOtp = async (e) => {
        e.preventDefault();
        setIsLoading(true);
        setError('');

        try {
            // Gọi Backend VerifyOtpAsync
            await verifyOtpApi(email, otp);
            
            // Nếu thành công -> Chuyển sang bước đổi mật khẩu
            setMessage("Xác thực thành công! Vui lòng nhập mật khẩu mới.");
            setStep(3); 
        } catch (err) {
            setError(err.response?.data?.message || "Mã OTP không chính xác hoặc đã hết hạn.");
        } finally {
            setIsLoading(false);
        }
    };

    // --- BƯỚC 3: ĐẶT MẬT KHẨU MỚI ---
    const handleResetPassword = async (e) => {
        e.preventDefault();
        if (newPassword !== confirmPassword) {
            setError("Mật khẩu nhập lại không khớp.");
            return;
        }

        setIsLoading(true);
        setError('');

        try {
            // Gọi API Reset Password (cần bạn bổ sung Backend cho phần này)
            // Thường sẽ gửi kèm: email, otp (hoặc token), và mật khẩu mới
            await resetPasswordApi(email, otp, newPassword);
            
            alert("Đổi mật khẩu thành công! Vui lòng đăng nhập.");
            navigate('/login');
        } catch (err) {
            setError(err.response?.data?.message || "Lỗi đổi mật khẩu.");
        } finally {
            setIsLoading(false);
        }
    };

    return {
        step,
        email, setEmail,
        otp, setOtp,
        newPassword, setNewPassword,
        confirmPassword, setConfirmPassword,
        isLoading,
        error,
        message,
        handleRequestOtp,
        handleVerifyOtp,
        handleResetPassword,
        setStep // Để nút Back sử dụng
    };
};

export default useForgotPassword;