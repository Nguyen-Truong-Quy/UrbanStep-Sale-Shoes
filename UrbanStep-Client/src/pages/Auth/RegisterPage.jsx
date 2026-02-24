import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import useRegister from '../../hooks/useRegister.js';
import { motion } from 'framer-motion';

// Gán motion.div vào biến viết Hoa để tránh lỗi ESLint "motion is defined but never used"
const MotionDiv = motion.div;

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

const RegisterPage = () => {
  const { 
      step, formData, error, isLoading, 
      handleChange, nextStep, prevStep, register 
  } = useRegister();

  const isDayTime = useDayNightCycle();

  const handleSubmit = (e) => {
    e.preventDefault();
    if (step === 2) {
        register();
    } else {
        nextStep();
    }
  };

  return (
    <MotionDiv 
        // Hiệu ứng chuyển trang (giữa Login <-> Register)
        initial={{ opacity: 0, x: 100 }}
        animate={{ opacity: 1, x: 0 }}
        exit={{ opacity: 0, x: -100 }}
        transition={{ duration: 0.8, ease: "easeInOut" }}
        className={`flex items-center justify-center min-h-screen p-4 sm:p-8 transition-colors duration-1000 ease-in-out ${isDayTime ? 'bg-slate-100' : 'bg-slate-900'}`}
    >
      <div className="relative flex w-full max-w-5xl overflow-hidden bg-white shadow-2xl rounded-3xl md:rounded-[2rem] min-h-[600px] animate-fade-in-up">
        
        {/* --- CỘT TRÁI: BANNER --- */}
        <div className="relative flex-col justify-center hidden w-1/2 p-12 overflow-hidden text-white bg-gradient-to-br from-purple-600 via-purple-500 to-indigo-800 md:flex">
            <div className="absolute top-[-10%] left-[-10%] w-64 h-64 border-[30px] border-white/10 rounded-full pointer-events-none"></div>
            <div className="absolute bottom-[-10%] right-[-5%] w-80 h-80 border-[40px] border-white/5 rounded-full pointer-events-none"></div>
            <div className="relative z-10 flex flex-col items-start">
              <h1 className="mb-4 text-5xl font-extrabold tracking-tight drop-shadow-md">Get Started</h1>
              <p className="mb-8 text-lg leading-relaxed text-purple-100 drop-shadow">
                  Already have an account? <br />
                  Log in to continue your buying at Second Hand Shoes Shop.
              </p>
              <Link to="/" className="px-10 py-3 font-bold tracking-wide text-white transition-all duration-300 border-2 rounded-full border-white/70 hover:bg-white hover:text-purple-600 hover:shadow-lg active:scale-95">
                Log in
              </Link>
            </div>
        </div>

        {/* --- CỘT PHẢI: FORM CÓ HIỆU ỨNG SLIDE STEP --- */}
        <div className="flex flex-col justify-center w-full p-8 bg-white md:w-1/2 md:p-14">
            <h2 className="mb-2 text-4xl font-bold text-gray-800">Sign Up</h2>
            
            {/* Dòng text hướng dẫn cũng có animation mờ dần */}
            <div className="relative h-6 mb-8">
                <p className={`absolute inset-0 text-sm font-medium tracking-widest text-purple-600 uppercase transition-opacity duration-500 ${step === 1 ? 'opacity-100' : 'opacity-0'}`}>
                    Step 1: Account Info
                </p>
                <p className={`absolute inset-0 text-sm font-medium tracking-widest text-purple-600 uppercase transition-opacity duration-500 ${step === 2 ? 'opacity-100' : 'opacity-0'}`}>
                    Step 2: Personal Info
                </p>
            </div>

            {error && (
                <div className="p-3 mb-6 text-sm font-medium text-center text-red-600 bg-red-100 border border-red-200 rounded-lg">
                    {error}
                </div>
            )}

            <form onSubmit={handleSubmit} className="relative w-full overflow-hidden">
                {/* THANH TRƯỢT GIỮA 2 STEP */}
                <div 
                    className="flex transition-transform duration-700 ease-in-out" 
                    style={{ transform: `translateX(-${(step - 1) * 100}%)` }}
                >
                    {/* --- SLIDE 1: ACCOUNT INFO --- */}
                    <div className="flex-shrink-0 w-full pr-1">
                        <div className="mb-8 space-y-4">
                            <div className="relative">
                                <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">👤</span>
                                <input name="accountName" className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="text" placeholder="Username (Ex: quyngu123)" value={formData.accountName} onChange={handleChange} required />
                            </div>
                            <div className="relative">
                                <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">✉️</span>
                                <input name="email" className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="email" placeholder="Email Address" value={formData.email} onChange={handleChange} required />
                            </div>
                            <div className="relative">
                                <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">🔒</span>
                                <input name="password" className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="password" placeholder="Password" value={formData.password} onChange={handleChange} required />
                            </div>
                            <div className="relative">
                                <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">🔐</span>
                                <input name="confirmPassword" className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="password" placeholder="Confirm Password" value={formData.confirmPassword} onChange={handleChange} required />
                            </div>
                        </div>
                        <button type="submit" className="w-full py-4 font-bold text-white transition bg-purple-600 rounded-full shadow-lg hover:bg-purple-700 active:scale-95">
                            Next Step →
                        </button>
                    </div>

                    {/* --- SLIDE 2: PERSONAL INFO --- */}
                    <div className="flex-shrink-0 w-full pl-1">
                        <div className="mb-8 space-y-4">
                            <div className="relative">
                                <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">📝</span>
                                <input name="userName" className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="text" placeholder="Full Name" value={formData.userName} onChange={handleChange} required />
                            </div>
                            <div className="flex gap-3">
                                <div className="relative w-1/2">
                                    <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">📞</span>
                                    <input name="phone" className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="text" placeholder="Phone" value={formData.phone} onChange={handleChange} />
                                </div>
                                <div className="relative w-1/2">
                                    <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">📅</span>
                                    <input name="date" className="w-full py-3.5 pl-12 pr-4 text-gray-500 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="date" value={formData.date} onChange={handleChange} />
                                </div>
                            </div>
                            <div className="relative">
                                <span className="absolute inset-y-0 left-0 flex items-center pl-4 text-gray-400">📍</span>
                                <input name="address" className="w-full py-3.5 pl-12 pr-4 text-gray-700 transition bg-white border border-gray-300 rounded-full focus:ring-2 focus:ring-purple-500 focus:outline-none" type="text" placeholder="Address" value={formData.address} onChange={handleChange} />
                            </div>
                        </div>
                        <div className="flex gap-3">
                            <button type="button" onClick={prevStep} className="w-1/3 py-4 font-bold text-gray-700 transition bg-white border-2 border-gray-200 rounded-full hover:bg-gray-50">← Back</button>
                            <button type="submit" disabled={isLoading} className="w-2/3 py-4 font-bold text-white transition bg-purple-600 rounded-full shadow-lg hover:bg-purple-700 active:scale-95">
                                {isLoading ? 'Creating...' : 'Register'}
                            </button>
                        </div>
                    </div>
                </div>
            </form>

            <div className="pt-6 mt-6 text-sm text-center border-t border-gray-100 md:hidden">
              <span className="text-gray-500">Already have an account? </span>
              <Link to="/" className="font-semibold text-purple-600 hover:underline">Sign in</Link>
            </div>
        </div>
      </div>
    </MotionDiv>
  );
};

export default RegisterPage;