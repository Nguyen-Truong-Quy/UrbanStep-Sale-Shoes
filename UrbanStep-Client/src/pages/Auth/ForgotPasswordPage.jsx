import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { motion } from 'framer-motion';
import useForgotPassword from '../../hooks/useForgotPassword';

// --- HOOK KIỂM TRA NGÀY/ĐÊM ---
const useDayNightCycle = () => {
  const [isDayTime, setIsDayTime] = useState(true);
  useEffect(() => {
    const checkTime = () => {
      const currentHour = new Date().getHours();
      setIsDayTime(currentHour >= 6 && currentHour < 18);
    };
    checkTime();
    const intervalId = setInterval(checkTime, 60000);
    return () => clearInterval(intervalId);
  }, []);
  return isDayTime;
};

  const MotionDiv = motion.div;

const ForgotPasswordPage = () => {
    const {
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
        setStep
    } = useForgotPassword();

    const isDayTime = useDayNightCycle();

    return (
        <MotionDiv
                    initial={{ opacity: 0, x: 100 }}   // Lúc mới vào: Mờ và nằm lệch sang phải 100px
                    animate={{ opacity: 1, x: 0 }}     // Lúc đã vào: Rõ nét và nằm đúng vị trí giữa (x: 0)
                    exit={{ opacity: 0, x: -100 }}     // Lúc chuyển trang khác: Mờ dần và trượt sang trái 100px
                    transition={{ duration: 0.8, ease: "easeInOut" }} // Thời gian trượt 0.4 giây
                  
                    className={`flex items-center justify-center min-h-screen p-4 sm:p-8 transition-colors duration-1000 ease-in-out ${isDayTime ? 'bg-slate-100' : 'bg-slate-900'}`}
        >
                <div className="relative flex w-full max-w-5xl overflow-hidden bg-white shadow-2xl rounded-3xl md:rounded-[2rem] min-h-[600px] animate-fade-in-up">
                
                {/* --- CỘT TRÁI: BANNER TÍM --- */}
                <div className="relative flex-col justify-center hidden w-1/2 p-12 overflow-hidden text-white bg-gradient-to-br from-purple-600 via-purple-500 to-indigo-800 md:flex">
                    
                    <div className="absolute z-20 top-8 left-8">
                      <Link to="/" className="font-medium text-purple-200 transition hover:text-white">
                        &lt; Back to Login
                      </Link>
                    </div>

                    <div className="absolute top-[-10%] left-[-10%] w-64 h-64 border-[30px] border-white/10 rounded-full pointer-events-none"></div>
                    <div className="absolute bottom-[-10%] right-[-5%] w-80 h-80 border-[40px] border-white/5 rounded-full pointer-events-none"></div>
                    <div className="absolute top-[40%] right-[10%] w-8 h-8 bg-white/20 rounded-full animate-pulse pointer-events-none"></div>
                    <div className="absolute bottom-[20%] left-[15%] w-4 h-4 bg-white/30 rounded-full pointer-events-none"></div>
                    
                    <div className="relative z-10 flex flex-col items-start">
                        <h1 className="mb-4 text-5xl font-extrabold tracking-tight drop-shadow-md">
                            Lost Password?
                        </h1>
                        <p className="text-lg leading-relaxed text-purple-100 drop-shadow">
                            Don't worry, it happens to the best of us. <br />
                            Follow the steps to securely recover your Urban Step account.
                        </p>
                    </div>
                </div>

                {/* --- CỘT PHẢI: FORM RECOVERY CÓ HIỆU ỨNG TRƯỢT --- */}
                <div className="flex flex-col justify-center w-full p-8 bg-white md:w-1/2 md:p-14">
                    
                    <h2 className="mb-2 text-4xl font-bold text-gray-800">Recovery</h2>
                    
                    {/* Hiệu ứng mờ dần (Fade) cho dòng chữ Subtitle */}
                    <div className="relative h-6 mb-8">
                        <p className={`absolute inset-0 text-sm font-medium tracking-widest text-purple-600 uppercase transition-opacity duration-500 ${step === 1 ? 'opacity-100' : 'opacity-0 pointer-events-none'}`}>
                            Step 1: Enter your email
                        </p>
                        <p className={`absolute inset-0 text-sm font-medium tracking-widest text-purple-600 uppercase transition-opacity duration-500 ${step === 2 ? 'opacity-100' : 'opacity-0 pointer-events-none'}`}>
                            Step 2: Verify OTP code
                        </p>
                        <p className={`absolute inset-0 text-sm font-medium tracking-widest text-purple-600 uppercase transition-opacity duration-500 ${step === 3 ? 'opacity-100' : 'opacity-0 pointer-events-none'}`}>
                            Step 3: Set new password
                        </p>
                    </div>

                    {/* Thông báo Lỗi & Thành công (Giữ cố định) */}
                    {error && (
                        <div className="p-3 mb-6 text-sm font-medium text-center text-red-600 bg-red-100 border border-red-200 rounded-lg animate-fade-in">
                            {error}
                        </div>
                    )}
                    {message && (
                        <div className="p-3 mb-6 text-sm font-medium text-center text-green-700 bg-green-100 border border-green-200 rounded-lg animate-fade-in">
                            {message}
                        </div>
                    )}

                    {/* --- KHU VỰC CHỨA CÁC SLIDE (Có overflow-hidden để cắt phần dư) --- */}
                    <div className="relative w-full overflow-hidden">
                        
                        {/* Thanh trượt (Slider Track): Dùng transform: translateX để kéo form chạy ngang */}
                        <div 
                            className="flex transition-transform duration-700 ease-in-out" 
                            style={{ transform: `translateX(-${(step - 1) * 100}%)` }}
                        >
                            
                            {/* --- BẢN SLIDE 1 --- */}
                            <div className="flex-shrink-0 w-full">
                                <form onSubmit={handleRequestOtp}>
                                    <div className="mb-8">
                                        <div className="relative">
                                            <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">✉️</span>
                                            <input
                                                type="email"
                                                value={email}
                                                onChange={(e) => setEmail(e.target.value)}
                                                className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none"
                                                placeholder="Enter your registered email"
                                                required
                                            />
                                        </div>
                                    </div>
                                    <button
                                        type="submit"
                                        disabled={isLoading}
                                        className="w-full py-4 font-bold text-white transition bg-purple-600 rounded-full shadow-lg hover:bg-purple-700 hover:shadow-purple-500/30 active:scale-95"
                                    >
                                        {isLoading ? 'Sending...' : 'Send OTP'}
                                    </button>
                                </form>
                            </div>

                            {/* --- BẢN SLIDE 2 --- */}
                            <div className="flex-shrink-0 w-full">
                                <form onSubmit={handleVerifyOtp}>
                                    <div className="mb-6">
                                        <div className="relative">
                                            <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">🔢</span>
                                            <input
                                                type="text"
                                                value={otp}
                                                onChange={(e) => setOtp(e.target.value)}
                                                className="w-full py-3.5 pl-12 pr-4 font-mono text-2xl tracking-widest text-center text-gray-700 transition bg-white border border-gray-300 rounded-full focus:outline-none focus:ring-2 focus:ring-purple-500"
                                                placeholder="000000"
                                                maxLength={6}
                                                required
                                            />
                                        </div>
                                    </div>
                                    <button
                                        type="submit"
                                        disabled={isLoading}
                                        className="w-full py-4 mb-4 font-bold text-white transition bg-purple-600 rounded-full shadow-lg hover:bg-purple-700 hover:shadow-purple-500/30 active:scale-95"
                                    >
                                        {isLoading ? 'Verifying...' : 'Verify Code'}
                                    </button>
                                    <button
                                        type="button"
                                        onClick={() => setStep(1)}
                                        className="w-full py-2 text-sm font-semibold text-gray-500 transition hover:text-gray-800"
                                    >
                                        ← Change Email
                                    </button>
                                </form>
                            </div>

                            {/* --- BẢN SLIDE 3 --- */}
                            <div className="flex-shrink-0 w-full">
                                <form onSubmit={handleResetPassword}>
                                    <div className="mb-4">
                                        <div className="relative">
                                            <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">🔒</span>
                                            <input
                                                type="password"
                                                value={newPassword}
                                                onChange={(e) => setNewPassword(e.target.value)}
                                                className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:outline-none focus:ring-2 focus:ring-purple-500"
                                                placeholder="New Password"
                                                required
                                            />
                                        </div>
                                    </div>
                                    <div className="mb-8">
                                        <div className="relative">
                                            <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">🔐</span>
                                            <input
                                                type="password"
                                                value={confirmPassword}
                                                onChange={(e) => setConfirmPassword(e.target.value)}
                                                className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:outline-none focus:ring-2 focus:ring-purple-500"
                                                placeholder="Confirm New Password"
                                                required
                                            />
                                        </div>
                                    </div>
                                    <button
                                        type="submit"
                                        disabled={isLoading}
                                        className="w-full py-4 font-bold text-white transition bg-purple-600 rounded-full shadow-lg hover:bg-purple-700 hover:shadow-purple-500/30 active:scale-95"
                                    >
                                        {isLoading ? 'Updating...' : 'Reset Password'}
                                    </button>
                                </form>
                            </div>

                        </div>
                    </div>

                    {/* Footer Link (CHỈ HIỆN TRÊN MOBILE vì PC đã có nút ở banner trái) */}
                    <div className="pt-6 mt-6 text-sm text-center border-t border-gray-100 md:hidden">
                        <Link to="/" className="font-semibold text-gray-500 transition hover:text-purple-600 hover:underline">
                            ← Back to Login
                        </Link>
                    </div>

                </div>
            </div>
        </MotionDiv>
    );
};

export default ForgotPasswordPage;