import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { GoogleOAuthProvider, GoogleLogin } from '@react-oauth/google';
import FacebookLogin from '@greatsumini/react-facebook-login';
import FacebookIcon from '@mui/icons-material/Facebook';
import useLogin from '../../hooks/useLogin';
import { motion } from 'framer-motion';
import useAutoLogin from '../../hooks/useAutoLogin';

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

const LoginPage = () => {
  const isChecking = useAutoLogin();
  const { login, loginWithGoogle, loginWithFacebook, isLoading, error, setError } = useLogin();
  
  // Lấy trạng thái sáng/tối
  const isDayTime = useDayNightCycle();

  const MotionDiv = motion.div;

  const [view, setView] = useState('select');
  const [identifier, setIdentifier] = useState('');
  const [password, setPassword] = useState('');

  const handleLocalSubmit = (e) => {
    e.preventDefault();
    login(identifier, password);
  };

  if (isChecking) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-white">
        
        {/* 1. GIF MONSTER (Thêm hiệu ứng trồi lên nhẹ nhàng) */}
        <motion.div
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.8 }}
          className="mb-8"
        >
          <img 
            src="https://media2.giphy.com/media/3dq2yI4XRZs3Y1ti8p/source.gif" 
            alt="Loading..." 
            className="w-48 h-auto drop-shadow-xl"
          />
        </motion.div>

        {/* 2. THANH LOADING CHẠM RÃI (10 GIÂY) */}
        <div className="w-72 h-1.5 bg-purple-50 rounded-full overflow-hidden relative mb-6 shadow-inner">
          <motion.div 
            className="absolute top-0 left-0 h-full rounded-full bg-gradient-to-r from-purple-400 via-purple-600 to-indigo-500"
            initial={{ width: "0%" }}
            animate={{ width: "100%" }}
            transition={{ 
              duration: 5, // Đã đổi thành 10 giây theo ý bạn
              repeat: Infinity, 
              ease: "linear" // Dùng linear để thanh chạy đều, không bị khựng hay nhanh dần
            }}
          />
        </div>

        {/* 3. CHỮ THÔNG BÁO TINH TẾ */}
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: [0.3, 1, 0.3] }}
          transition={{ duration: 3, repeat: Infinity }}
          className="flex flex-col items-center gap-1"
        >
          <p className="text-[10px] font-black text-purple-400 uppercase tracking-[0.5em] pl-[0.5em]">
            Checking authentication
          </p>
          <p className="text-[9px] text-slate-300 italic font-medium">
            Please wait a moment while we secure your session...
          </p>
        </motion.div>
      </div>
    );
  }

  return (
    <GoogleOAuthProvider clientId="491918035731-072h34d4osct6ge274f0l6sh95pjb56s.apps.googleusercontent.com" hl="en">
        <MotionDiv
            initial={{ opacity: 0, x: 100 }}   // Lúc mới vào: Mờ và nằm lệch sang phải 100px
            animate={{ opacity: 1, x: 0 }}     // Lúc đã vào: Rõ nét và nằm đúng vị trí giữa (x: 0)
            exit={{ opacity: 0, x: -100 }}     // Lúc chuyển trang khác: Mờ dần và trượt sang trái 100px
            transition={{ duration: 0.8, ease: "easeInOut" }} // Thời gian trượt 0.4 giây
          
            className={`flex items-center justify-center min-h-screen p-4 sm:p-8 transition-colors duration-1000 ease-in-out ${isDayTime ? 'bg-slate-100' : 'bg-slate-900'}`}
        >
            
        {/* KHỐI CARD CHÍNH:
                  - Luôn luôn bo tròn (rounded-3xl) và có bóng đổ (shadow-2xl) trên mọi thiết bị
                */}
                <div className="relative flex w-full max-w-5xl overflow-hidden bg-white shadow-2xl rounded-3xl md:rounded-[2rem] min-h-[600px] animate-fade-in-up">
                  
                  {/* --- CỘT TRÁI: BANNER TÍM (Vẫn chỉ hiện trên màn hình PC - md:flex) --- */}
                  <div className="relative flex-col justify-center hidden w-1/2 p-12 overflow-hidden text-white bg-gradient-to-br from-purple-600 via-purple-500 to-indigo-800 md:flex">
                    
                    {/* CÁC HỌA TIẾT TRANG TRÍ CSS */}
                    <div className="absolute top-[-10%] left-[-10%] w-64 h-64 border-[30px] border-white/10 rounded-full"></div>
                    <div className="absolute bottom-[-10%] right-[-5%] w-80 h-80 border-[40px] border-white/5 rounded-full"></div>
                    <div className="absolute top-[40%] right-[10%] w-8 h-8 bg-white/20 rounded-full animate-pulse"></div>
                    <div className="absolute bottom-[20%] left-[15%] w-4 h-4 bg-white/30 rounded-full"></div>
                    
                    <div className="relative z-10">
                      <h1 className="mb-4 text-5xl font-extrabold tracking-tight drop-shadow-md">
                        {isDayTime ? "Good Morning!" : "Good Evening!"}
                      </h1>
                      <p className="text-lg leading-relaxed text-purple-100 drop-shadow">
                        Welcome to Modern Shoes Shop <br />
                        Sign in to access your existing account and discover new collections.
                      </p>
                    </div>
                  </div>

                  {/* --- CỘT PHẢI: FORM ĐĂNG NHẬP (Luôn màu trắng để dễ đọc) --- */}
                  <div className="flex flex-col justify-center w-full p-8 bg-white md:w-1/2 md:p-14">
                    <h2 className="mb-8 text-4xl font-bold text-gray-800">Sign In</h2>
                    
                    {error && (
                      <div className="p-3 mb-6 text-sm font-medium text-center text-red-600 bg-red-100 border border-red-200 rounded-lg">
                        {error}
                      </div>
                    )}

                    {/* VIEW 1: CHỌN PHƯƠNG THỨC */}
                    {view === 'select' && (
                      <div className="space-y-4 animate-fade-in">
                        <button
                          onClick={() => setView('local')} 
                          className="flex items-center justify-center w-full py-3.5 font-semibold text-gray-700 transition bg-white border-2 border-gray-200 rounded-full hover:bg-gray-50 hover:border-purple-400 group"
                        >
                          <span className="mr-2 text-xl">👤</span> Continue with Username / Email
                        </button>

                        <div className="relative flex items-center py-4">
                          <div className="flex-grow border-t border-gray-200"></div>
                          <span className="flex-shrink mx-4 text-xs tracking-wider text-gray-400 uppercase">or social</span>
                          <div className="flex-grow border-t border-gray-200"></div>
                        </div>

                        <div className="flex justify-center w-full">
                          <GoogleLogin
                              onSuccess={(res) => loginWithGoogle(res.credential)}
                              onError={() => console.log('Google Login Failed')}
                              useOneTap={false} theme="outline" shape="pill" width="300" text='Continue with google' locale="en" logo_alignment="center"
                            />
                        </div>

                        <div className="flex justify-center w-full mt-3">
                          <FacebookLogin
                            appId="25020990954241141" // Thay APP ID của bạn vào đây
                            onSuccess={(response) => loginWithFacebook(response.accessToken)}
                            onFail={(error) => console.log('Login Failed!', error)}
                            render={({ onClick }) => (
                              <button 
                                onClick={onClick}
                                disabled={isLoading}
                                className="flex items-center justify-center w-[300px] h-[40px] text-sm font-medium text-[#3c4043] transition bg-white border border-[#dadce0] rounded-full hover:bg-gray-50"
                              >
                                <span className="flex items-center gap-2">
                                  <FacebookIcon className="text-[#1877F2]" fontSize="small" />
                                  <span className="font-roboto">Đăng nhập với facebook</span>
                                </span>
                              </button>
                            )}
                          />
                        </div>
                      </div>
                    )}

                    {/* VIEW 2: FORM NHẬP LOCAL */}
                    {view === 'local' && (
                      <form onSubmit={handleLocalSubmit} className="animate-fade-in">
                        <div className="mb-5">
                          <div className="relative">
                            <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">👤</span>
                            <input
                              className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none"
                              type="text" 
                              value={identifier}
                              onChange={(e) => setIdentifier(e.target.value)} 
                              placeholder="Username or email"
                              required
                              autoFocus
                            />
                          </div>
                        </div>
                        
                        <div className="mb-4">
                          <div className="relative">
                            <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">🔒</span>
                            <input
                              className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none"
                              type="password" 
                              value={password}
                              onChange={(e) => setPassword(e.target.value)} 
                              placeholder="Password"
                              required
                            />
                          </div>
                        </div>

                        <div className="flex items-center justify-between mb-8 text-sm">
                          <label className="flex items-center text-gray-600 cursor-pointer">
                            <input type="checkbox" className="w-4 h-4 mr-2 text-purple-600 border-gray-300 rounded focus:ring-purple-500" />
                            Remember me
                          </label>
                          <Link to="/forgot-password" className="font-medium text-gray-500 transition hover:text-purple-700 hover:underline">
                            Forgot password?
                          </Link>
                        </div>

                        <button
                          className="w-full py-4 mb-4 font-bold text-white transition bg-purple-600 rounded-full shadow-lg hover:bg-purple-700 hover:shadow-purple-500/30 active:scale-95"
                          type="submit" 
                          disabled={isLoading}
                        >
                          {isLoading ? 'Processing...' : 'Sign In'}
                        </button>

                        <button
                          type="button"
                          onClick={() => { setView('select'); setError(''); }}
                          className="w-full py-2 text-sm font-semibold text-gray-500 transition hover:text-gray-800"
                        >
                          ← Back to methods
                        </button>
                      </form>
                    )}

                    {/* Nút tạo tài khoản mới */}
                    <div className="pt-6 mt-6 text-sm text-center border-t border-gray-100">
                      <span className="text-gray-500">New here? </span>
                      <Link to="/register" className="font-semibold text-purple-600 hover:underline">
                        Create an Account
                      </Link>
                    </div>
                  </div>
                </div>
        </MotionDiv>
    </GoogleOAuthProvider>
  );
};

export default LoginPage;


