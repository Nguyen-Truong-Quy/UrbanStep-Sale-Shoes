import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { GoogleOAuthProvider, GoogleLogin } from '@react-oauth/google';

// 1. Dùng thư viện mới này để fix lỗi React 19 và lỗi HTTP
import FacebookLogin from '@greatsumini/react-facebook-login'; 

import useLogin from '../../hooks/useLogin';
import useAutoLogin from '../../hooks/useAutoLogin';
import FacebookIcon from '@mui/icons-material/Facebook';

const LoginPage = () => {
  const isChecking = useAutoLogin();
  
  const { login, loginWithGoogle, loginWithFacebook, isLoading, error,setError } = useLogin(); 

  
  // State quản lý màn hình: 'select' (chọn phương thức) hoặc 'email' (nhập form)
  const [view, setView] = useState('select'); 

  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');

  // Xử lý Local Login
  const handleLocalSubmit = (e) => {
    e.preventDefault();
    login(userName, password);
  };

  if (isChecking) {
    return (
      <div className="flex items-center justify-center min-h-screen bg-gray-100">
        <p className="font-bold text-gray-500 animate-pulse">Checking authentication...</p>
      </div>
    );
  }
  return (
    <GoogleOAuthProvider clientId="491918035731-072h34d4osct6ge274f0l6sh95pjb56s.apps.googleusercontent.com">
      <div className="flex items-center justify-center min-h-screen bg-gradient-to-br from-fuchsia-600 to-blue-600">
        <div className="w-full max-w-sm p-8 transition-all duration-300 bg-white shadow-2xl rounded-2xl">
          
          <h2 className="mb-2 text-3xl font-bold tracking-widest text-center text-gray-800">URBAN STEP</h2>
          <p className="mb-8 text-sm text-center text-gray-500">Welcome Back</p>

          {error && (
            <div className="p-3 mb-4 text-sm font-medium text-center text-red-600 bg-red-100 border border-red-200 rounded-lg">
              {error}
            </div>
          )}

          {/* --- VIEW 1: CHỌN PHƯƠNG THỨC --- */}
          {view === 'select' && (
            <div className="space-y-4 animate-fade-in">
              {/* SỬA 2: Đổi text hiển thị nút này */}
              <button
                onClick={() => setView('local')} // Đổi tên view thành 'local' cho dễ hiểu
                className="relative flex items-center justify-center w-full py-3 font-semibold text-gray-700 transition bg-gray-100 rounded-lg hover:bg-gray-200 group"
              >
                {/* Icon User thay vì Email */}
                <span className="mr-2">👤</span> Login with Username
              </button>

              <div className="relative flex items-center py-2">
                <div className="flex-grow border-t border-gray-200"></div>
                <span className="flex-shrink mx-4 text-xs text-gray-400 uppercase">or social</span>
                <div className="flex-grow border-t border-gray-200"></div>
              </div>

              {/* Nút Google Login giữ nguyên */}
              <div className="flex justify-center w-full">
                 <GoogleLogin
                    onSuccess={(credentialResponse) => {
                      loginWithGoogle(credentialResponse.credential);
                    }}
                    onError={() => console.log('Google Login Failed')}
                    useOneTap={false} 
                    theme="outline"
                    shape="pill"
                    width="320" 
                    text="continue_with"
                  />
              </div>
            </div>
          )}

          {/* --- VIEW 2: FORM USERNAME/PASSWORD --- */}
          {view === 'local' && ( // Sửa điều kiện view
            <form onSubmit={handleLocalSubmit} className="animate-fade-in-up">
              <div className="mb-4">
                {/* SỬA 3: Label Username */}
                <label className="block mb-1 text-xs font-bold text-gray-500 uppercase">Username</label>
                <input
                  // SỬA 4: Type="text" để nhập được tên bất kỳ (không bắt buộc định dạng email)
                  className="w-full p-3 transition border border-gray-200 rounded-lg bg-gray-50 focus:ring-2 focus:ring-fuchsia-500 focus:outline-none"
                  type="text" 
                  value={userName}
                  onChange={(e) => setUserName(e.target.value)} 
                  placeholder="Enter your username"
                  required
                  autoFocus
                />
              </div>
              
              <div className="mb-6">
                <label className="block mb-1 text-xs font-bold text-gray-500 uppercase">Password</label>
                <input
                  className="w-full p-3 transition border border-gray-200 rounded-lg bg-gray-50 focus:ring-2 focus:ring-fuchsia-500 focus:outline-none"
                  type="password" 
                  value={password}
                  onChange={(e) => setPassword(e.target.value)} 
                  placeholder="••••••••"
                  required
                />
              </div>

          {/* Divider */}
          <div className="relative flex items-center py-5">
            <div className="flex-grow border-t border-gray-300"></div>
            <span className="flex-shrink mx-4 text-gray-400 text-sm">OR</span>
            <div className="flex-grow border-t border-gray-300"></div>
          </div>

          <div className="flex flex-col gap-3">
            {/* GOOGLE LOGIN */}
            <div className="flex justify-center w-full">
              <GoogleLogin
                onSuccess={(credentialResponse) => {
                  loginWithGoogle(credentialResponse.credential);
                }}
                onError={() => {
                  console.log('Login Failed');
                }}
                useOneTap
                theme="outline"
                shape="rectangular"
                width="300"
              />
            </div>

            {/* FACEBOOK LOGIN (Đã cập nhật thư viện mới) */}
            <FacebookLogin
              appId="25020990954241141"
              
              // Thư viện mới dùng onSuccess thay vì callback
              onSuccess={(response) => {
                loginWithFacebook(response.accessToken);
              }}
              
              onFail={(error) => {
                console.log('Login Failed!', error);
              }}

              // Render prop của thư viện mới nhận vào { onClick } trực tiếp
              render={({ onClick }) => (
                <button 
                  onClick={onClick}
                  disabled={isLoading}
                  className="w-full flex items-center justify-center px-4 py-2 bg-white border border-gray-300 rounded shadow-sm hover:bg-gray-50 transition text-gray-700 font-medium"
                  style={{ height: '40px' }} 
                >
                  <FacebookIcon className="text-blue-600" fontSize="medium" />
                  <span className="ml-2">Đăng nhập với Facebook</span>
                </button>
              )}
            />
          </div>
              <button
                className="w-full py-3 mb-3 font-bold text-white uppercase transition transform bg-pink-600 rounded-lg shadow-lg hover:bg-pink-700 active:scale-95"
                type="submit" 
                disabled={isLoading}
              >
                {isLoading ? 'Processing...' : 'Sign In'}
              </button>

              <button
                type="button"
                onClick={() => { setView('select'); setError(''); }}
                className="w-full py-2 text-sm font-semibold text-gray-500 transition hover:text-gray-700"
              >
                ← Back to methods
              </button>
            </form>
          )}

          {/* Footer chung */}
          <div className="pt-6 mt-8 text-center border-t border-gray-100">
            <p className="text-sm text-gray-500">
              Don't have an account?{' '}
              <Link to="/register" className="font-bold text-pink-600 hover:underline">Sign up</Link>
            </p>
          </div>

        </div>
      </div>
    </GoogleOAuthProvider>
  );
};

export default LoginPage;