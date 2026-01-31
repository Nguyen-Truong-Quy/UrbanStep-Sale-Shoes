import React, { useState } from 'react';

import { Link } from 'react-router-dom';

import useLogin from '../../hooks/useLogin';

import useAutoLogin from '../../hooks/useAutoLogin';

const LoginPage = () => {

// 1. Gọi Hook Auto Login
  const isChecking = useAutoLogin(); 
  
  // Các hook khác
  const { login, isLoading, error } = useLogin();
  
  const [email, setEmail] = useState('');

  const [password, setPassword] = useState('');


  const handleSubmit = (e) => {
    e.preventDefault();
    // Chỉ cần gọi 1 dòng này là xong
    login(email, password); 
  };

// 2. Nếu đang kiểm tra (isChecking = true) -> Hiện màn hình chờ
  if (isChecking) {
      return (
          <div className="flex items-center justify-center min-h-screen bg-gray-100">
             {/* Bạn có thể thay bằng Spinner đẹp đẹp */}
             <p className="font-bold text-gray-500 animate-pulse">Checking authentication...</p>
          </div>
      );
  }

  // 3. Nếu kiểm tra xong mà chưa login -> Hiện Form như bình thường
  return (
    <div className="flex items-center justify-center min-h-screen bg-gradient-to-br from-fuchsia-600 to-blue-600">
      <div className="w-full max-w-sm p-10 bg-white shadow-2xl rounded-xl">
        <h2 className="mb-10 text-3xl font-bold tracking-widest text-center text-gray-700">LOGIN</h2>

        {/* Hiển thị lỗi nếu có */}
        {error && <div className="mb-4 font-bold text-center text-red-500">{error}</div>}

        <form onSubmit={handleSubmit}>
          {/* Email Input */}
          <div className="relative mb-4">
            <input
              className="w-full py-3 pl-4 pr-4 text-gray-700 placeholder-gray-400 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
              type="email"
              placeholder="Email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>

          {/* Password Input */}
          <div className="relative mb-6">
            <input
              className="w-full py-3 pl-4 pr-4 text-gray-700 placeholder-gray-400 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
              type="password"
              placeholder="Password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>

          <div className="flex justify-end mb-6">
            <Link 
                to="/forgot-password" 
                className="text-xs text-gray-500 transition duration-300 hover:text-pink-600"
            >
                Forgot password?
            </Link>
          </div>



          {/* Button Login */}
          <button
            className="w-full px-4 py-3 mb-6 font-bold tracking-wide text-white uppercase transition duration-300 bg-pink-600 rounded shadow-md hover:bg-pink-700"
            type="submit"
          >
            {isLoading ? 'Loading...' : 'Login'}
          </button>

          <div className="text-center">
            <p className="text-sm text-gray-500">
              Don't have an account?{' '}
              <Link 
                to="/register" 
                className="font-bold text-pink-600 transition duration-300 hover:text-pink-800"
              >
                Sign up
              </Link>
            </p>
          </div>
        </form>


      </div>
    </div>
  );
};

export default LoginPage;