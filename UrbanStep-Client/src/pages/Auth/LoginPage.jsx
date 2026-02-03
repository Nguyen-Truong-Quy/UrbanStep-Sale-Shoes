import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { GoogleOAuthProvider, GoogleLogin } from '@react-oauth/google';
import FacebookLogin from '@greatsumini/react-facebook-login';

// Icons
import FacebookIcon from '@mui/icons-material/Facebook'; 
import PersonIcon from '@mui/icons-material/Person'; 
import ArrowBackIcon from '@mui/icons-material/ArrowBack';

import useLogin from '../../hooks/useLogin';
import useAutoLogin from '../../hooks/useAutoLogin';

const LoginPage = () => {
  const isChecking = useAutoLogin();
  const { login, loginWithGoogle, loginWithFacebook, isLoading, error, setError } = useLogin();
  
  // State quản lý view
  const [view, setView] = useState('select'); // 'select' | 'local'
  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');

  const handleLocalSubmit = (e) => {
    e.preventDefault();
    login(userName, password);
  };

  if (isChecking) {
    return (
      <div className="flex items-center justify-center min-h-screen bg-gray-50">
        <div className="flex flex-col items-center gap-2">
          <div className="w-8 h-8 border-4 border-pink-500 rounded-full animate-spin border-t-transparent"></div>
          <p className="text-sm font-medium text-gray-500">Checking authentication...</p>
        </div>
      </div>
    );
  }

  return (
    <GoogleOAuthProvider clientId="491918035731-072h34d4osct6ge274f0l6sh95pjb56s.apps.googleusercontent.com">
      <div className="flex items-center justify-center min-h-screen p-4 bg-gradient-to-br from-fuchsia-600 to-blue-600">
        
        {/* Main Card Container */}
        <div className="w-full max-w-md bg-white shadow-2xl rounded-2xl overflow-hidden transition-all duration-300">
          
          {/* Header Section */}
          <div className="pt-10 pb-6 text-center">
            <h2 className="text-3xl font-extrabold tracking-widest text-gray-800 uppercase">URBAN STEP</h2>
            <p className="mt-2 text-sm text-gray-500 font-medium">Welcome back to dashboard</p>
          </div>

          {/* Error Message */}
          {error && (
            <div className="mx-8 mb-4 p-3 text-sm font-medium text-center text-red-600 bg-red-50 border border-red-100 rounded-lg animate-pulse">
              {error}
            </div>
          )}

          <div className="px-8 pb-10">
            {/* --- VIEW 1: SELECTION MENU --- */}
            {view === 'select' && (
              <div className="flex flex-col gap-4 animate-fade-in">
                
                {/* 1. Login with Username */}
                <button
                  onClick={() => setView('local')}
                  className="group relative w-full flex items-center justify-center gap-3 py-3 px-4 bg-gray-800 text-white font-semibold rounded-full hover:bg-gray-900 transition-all shadow-md active:scale-[0.99]"
                >
                  <PersonIcon fontSize="small" className="text-gray-300 group-hover:text-white transition-colors" />
                  <span>Sign in with Username</span>
                </button>

                {/* Divider */}
                <div className="relative flex items-center py-2">
                  <div className="flex-grow border-t border-gray-200"></div>
                  <span className="flex-shrink mx-4 text-xs font-bold text-gray-400 uppercase tracking-widest">Or continue with</span>
                  <div className="flex-grow border-t border-gray-200"></div>
                </div>

                {/* Social Buttons Group */}
                <div className="flex flex-col gap-3 w-full">
                  
                  {/* 2. Google Button */}
                  {/* Mẹo: Dùng div bao ngoài để căn chỉnh Google Button (vốn là iframe khó chỉnh) */}
                  <div className="flex justify-center w-full">
                    <GoogleLogin
                      onSuccess={(credentialResponse) => loginWithGoogle(credentialResponse.credential)}
                      onError={() => console.log('Login Failed')}
                      useOneTap={false}
                      theme="outline"
                      shape="pill"
                      size="large"
                      width="400" // Đặt width lớn hơn container để nó tự fill 100%
                      text="signin_with" // Hiển thị: "Sign in with Google"
                      locale="en" // Ép tiếng Anh
                    />
                  </div>

                  {/* 3. Facebook Button */}
                  {/* Style chỉnh tay để khớp 100% với nút Google bên trên */}
                  <FacebookLogin
                    appId="25020990954241141"
                    onSuccess={(response) => {
                      console.log('Login Success!', response);
                      loginWithFacebook(response.accessToken);
                    }}
                    onFail={(error) => console.log('Login Failed!', error)}
                    render={({ onClick }) => (
                      <button
                        onClick={onClick}
                        disabled={isLoading}
                        className="w-full h-[40px] flex items-center justify-center gap-2.5 bg-white border border-[#dadce0] rounded-full hover:bg-gray-50 transition-all active:bg-gray-100"
                        style={{ 
                            fontFamily: 'Roboto, sans-serif', // Font giống Google
                            color: '#3c4043' // Màu chữ chuẩn Google
                        }} 
                      >
                        {/* Icon Facebook màu xanh chuẩn */}
                        <FacebookIcon sx={{ color: '#1877F2', fontSize: 20 }} /> 
                        <span className="font-medium text-sm">Sign in with Facebook</span>
                      </button>
                    )}
                  />
                </div>
              </div>
            )}

            {/* --- VIEW 2: LOGIN FORM --- */}
            {view === 'local' && (
              <form onSubmit={handleLocalSubmit} className="flex flex-col gap-4 animate-fade-in-up">
                
                <div className="space-y-4">
                  <div>
                    <label className="block mb-1.5 text-xs font-bold text-gray-500 uppercase tracking-wide ml-1">Username</label>
                    <input
                      className="w-full px-4 py-3 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-pink-500 focus:border-transparent outline-none transition-all font-medium text-gray-700"
                      type="text"
                      value={userName}
                      onChange={(e) => setUserName(e.target.value)}
                      placeholder="Enter your username"
                      required
                      autoFocus
                    />
                  </div>
                  
                  <div>
                    <label className="block mb-1.5 text-xs font-bold text-gray-500 uppercase tracking-wide ml-1">Password</label>
                    <input
                      className="w-full px-4 py-3 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-pink-500 focus:border-transparent outline-none transition-all font-medium text-gray-700"
                      type="password"
                      value={password}
                      onChange={(e) => setPassword(e.target.value)}
                      placeholder="••••••••"
                      required
                    />
                  </div>
                </div>

                <div className="mt-2">
                  <button
                    className="w-full py-3.5 font-bold text-white uppercase bg-gradient-to-r from-pink-500 to-fuchsia-600 rounded-xl shadow-lg hover:shadow-xl hover:scale-[1.01] active:scale-[0.98] transition-all disabled:opacity-70 disabled:cursor-not-allowed"
                    type="submit"
                    disabled={isLoading}
                  >
                    {isLoading ? 'Signing in...' : 'Sign In'}
                  </button>

                  <button
                    type="button"
                    onClick={() => { setView('select'); setError(''); }}
                    className="mt-4 flex items-center justify-center gap-2 w-full py-2 text-sm font-semibold text-gray-500 hover:text-gray-800 transition-colors group"
                  >
                    <ArrowBackIcon fontSize="small" className="group-hover:-translate-x-1 transition-transform" /> 
                    Back to methods
                  </button>
                </div>
              </form>
            )}

            {/* Footer */}
            <div className="pt-8 mt-4 text-center border-t border-gray-100">
              <p className="text-sm text-gray-500">
                Don't have an account?{' '}
                <Link to="/register" className="font-bold text-pink-600 hover:text-pink-700 transition-colors hover:underline">
                  Create Account
                </Link>
              </p>
            </div>

          </div>
        </div>
      </div>
    </GoogleOAuthProvider>
  );
};

export default LoginPage;