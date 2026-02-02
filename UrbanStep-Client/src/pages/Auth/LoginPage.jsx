import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import { GoogleOAuthProvider, GoogleLogin } from '@react-oauth/google'; // Import thư viện
import useLogin from '../../hooks/useLogin';
import useAutoLogin from '../../hooks/useAutoLogin';

const LoginPage = () => {
  const isChecking = useAutoLogin();
  const { login, loginWithGoogle, isLoading, error } = useLogin(); // Lấy thêm loginWithGoogle
  
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');

  const handleSubmit = (e) => {
    e.preventDefault();
    login(email, password);
  };

  if (isChecking) {
    return (
      <div className="flex items-center justify-center min-h-screen bg-gray-100">
        <p className="font-bold text-gray-500 animate-pulse">Checking authentication...</p>
      </div>
    );
  }

  return (
    // ClientID lấy từ Google Cloud Console của bạn
    <GoogleOAuthProvider clientId="491918035731-072h34d4osct6ge274f0l6sh95pjb56s.apps.googleusercontent.com">
      <div className="flex items-center justify-center min-h-screen bg-gradient-to-br from-fuchsia-600 to-blue-600">
        <div className="w-full max-w-sm p-10 bg-white shadow-2xl rounded-xl">
          <h2 className="mb-10 text-3xl font-bold tracking-widest text-center text-gray-700">URBAN STEP</h2>

          {error && <div className="p-2 mb-4 text-sm font-bold text-center text-red-500 bg-red-100 rounded">{error}</div>}

          <form onSubmit={handleSubmit}>
            {/* Input Email & Pass giữ nguyên */}
            <div className="mb-4">
              <input
                className="w-full py-3 px-4 bg-gray-100 border-none rounded focus:ring-2 focus:ring-fuchsia-500"
                type="email" placeholder="Email" value={email}
                onChange={(e) => setEmail(e.target.value)} required
              />
            </div>
            <div className="mb-6">
              <input
                className="w-full py-3 px-4 bg-gray-100 border-none rounded focus:ring-2 focus:ring-fuchsia-500"
                type="password" placeholder="Password" value={password}
                onChange={(e) => setPassword(e.target.value)} required
              />
            </div>

            <button
              className="w-full px-4 py-3 mb-4 font-bold text-white uppercase bg-pink-600 rounded hover:bg-pink-700 transition"
              type="submit" disabled={isLoading}
            >
              {isLoading ? 'Processing...' : 'Login'}
            </button>
          </form>

          {/* Dấu gạch ngang "OR" */}
          <div className="relative flex items-center py-5">
            <div className="flex-grow border-t border-gray-300"></div>
            <span className="flex-shrink mx-4 text-gray-400 text-sm">OR</span>
            <div className="flex-grow border-t border-gray-300"></div>
          </div>

          {/* NÚT GOOGLE LOGIN */}
          <div className="flex justify-center">
            <GoogleLogin
              onSuccess={(credentialResponse) => {
                // Gửi id_token về cho backend thông qua hook
                loginWithGoogle(credentialResponse.credential);
              }}
              onError={() => {
                console.log('Login Failed');
              }}
              useOneTap
              theme="outline"
              shape="rectangular"
              width="100%"
            />
          </div>

          <div className="mt-8 text-center">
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