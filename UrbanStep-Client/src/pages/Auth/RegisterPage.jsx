import React from 'react';
import { Link } from 'react-router-dom';
import  useRegister from '../../hooks/useRegister.js';

const RegisterPage = () => {
  const { 
      step, formData, error, isLoading, 
      handleChange, nextStep, prevStep, register 
  } = useRegister();

  const handleSubmit = (e) => {
    e.preventDefault();
    if (step === 2) {
        register();
    } else {
        nextStep();
    }
  };

  return (
    <div className="flex items-center justify-center min-h-screen p-4 bg-gradient-to-br from-fuchsia-600 to-blue-600">
      <div className="w-full max-w-md p-10 transition-all duration-500 bg-white shadow-2xl rounded-xl">
        
        <h2 className="mb-2 text-3xl font-bold tracking-widest text-center text-gray-700">
            REGISTER
        </h2>
        <p className="mb-8 text-sm text-center text-gray-400">
            Step {step} of 2: {step === 1 ? 'Account Info' : 'Personal Info'}
        </p>

        {error && <div className="px-4 py-2 mb-4 text-sm font-bold text-center text-red-700 bg-red-100 border border-red-400 rounded">{error}</div>}

        <form onSubmit={handleSubmit}>
          
          {/* --- STEP 1: THÔNG TIN TÀI KHOẢN --- */}
          {step === 1 && (
            <div className="animate-fade-in-up">
                <div className="mb-4">
                    <label className="block mb-1 text-sm font-bold text-gray-600">Username</label>
                    <input
                        name="accountName" // Đổi tên biến state để tránh trùng với userName (Full name) ở dưới
                        className="w-full px-4 py-3 text-gray-700 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
                        type="text" // Đổi từ email sang text
                        placeholder="Ex: quyngu123" // Gợi ý nhập không dấu
                        value={formData.accountName} // Map vào biến mới
                        onChange={handleChange}
                        required
                    />
                </div>
                <div className="mb-4">
                    <label className="block mb-1 text-sm font-bold text-gray-600">Password</label>
                    <input
                        name="password"
                        className="w-full px-4 py-3 text-gray-700 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
                        type="password"
                        placeholder="Password"
                        value={formData.password}
                        onChange={handleChange}
                        required
                    />
                </div>
                <div className="mb-6">
                    <label className="block mb-1 text-sm font-bold text-gray-600">Comnfirm Password</label>
                    <input
                        name="confirmPassword"
                        className="w-full px-4 py-3 text-gray-700 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
                        type="password"
                        placeholder="Confirm Password"
                        value={formData.confirmPassword}
                        onChange={handleChange}
                        required
                    />
                </div>
                
                <button
                    type="submit" // Submit ở step 1 đóng vai trò là Next
                    className="w-full px-4 py-3 font-bold tracking-wide text-white uppercase transition duration-300 bg-pink-600 rounded shadow-md hover:bg-pink-700"
                >
                    Next Step →
                </button>
            </div>
          )}

          {/* --- STEP 2: THÔNG TIN CÁ NHÂN (CUSTOMER) --- */}
          {step === 2 && (
            <div className="animate-fade-in-up">
                <div className="mb-4">
                    <input
                        name="userName"
                        className="w-full px-4 py-3 text-gray-700 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
                        type="text"
                        placeholder="Full Name"
                        value={formData.userName}
                        onChange={handleChange}
                        required
                    />
                </div>
                <div className="flex gap-2 mb-4">
                    <input
                        name="phone"
                        className="w-1/2 px-4 py-3 text-gray-700 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
                        type="text"
                        placeholder="Phone"
                        value={formData.phone}
                        onChange={handleChange}
                    />
                     <input
                        name="date"
                        className="w-1/2 px-4 py-3 text-gray-500 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
                        type="date"
                        value={formData.date}
                        onChange={handleChange}
                    />
                </div>
                <div className="mb-6">
                    <input
                        name="address"
                        className="w-full px-4 py-3 text-gray-700 bg-gray-100 border-none rounded focus:outline-none focus:ring-2 focus:ring-fuchsia-500"
                        type="text"
                        placeholder="Address"
                        value={formData.address}
                        onChange={handleChange}
                    />
                </div>

                <div className="flex gap-3">
                    <button
                        type="button"
                        onClick={prevStep}
                        className="w-1/3 px-4 py-3 font-bold text-gray-800 transition duration-300 bg-gray-300 rounded shadow-sm hover:bg-gray-400"
                    >
                        ← Back
                    </button>
                    <button
                        type="submit"
                        disabled={isLoading}
                        className="w-2/3 px-4 py-3 font-bold tracking-wide text-white uppercase transition duration-300 bg-pink-600 rounded shadow-md hover:bg-pink-700"
                    >
                        {isLoading ? 'Creating...' : 'Register'}
                    </button>
                </div>
            </div>
          )}

          {/* Footer Link */}
          <div className="mt-6 text-center">
            <p className="text-sm text-gray-500">
              Already have an account?{' '}
              <Link to="/" className="font-bold text-gray-700 border-b border-gray-700 hover:text-black">
                Sign in
              </Link>
            </p>
          </div>

        </form>
      </div>
    </div>
  );
};

export default RegisterPage;