import axios from '../config/axios';
// 1. Gửi yêu cầu OTP (RequestOtpDto)
export const requestOtpApi = async (email) => {
    return await axios.post('/ForgetPassword/request-otp', { email });
};

// 2. Xác thực OTP (VerifyOtpDto)
export const verifyOtpApi = async (email, otp) => {
    return await axios.post('/ForgetPassword/verify-otp', { email, otp });
};

// 3. Đặt lại mật khẩu (Giả định bạn sẽ có API này sau)
export const resetPasswordApi = async (email, otp, newPassword) => {
    return await axios.post('/ForgetPassword/reset', { email, otp, newPassword });
};