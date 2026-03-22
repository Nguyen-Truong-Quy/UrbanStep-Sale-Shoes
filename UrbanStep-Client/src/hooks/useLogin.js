import { useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../Context/AuthProvider';
import { googleLoginApi, facebookLoginAPI } from '../api/Auth/auth';

const useLogin = () => {
  const { setAuth } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');

  const handleAuthSuccess = (data) => {
    setAuth({
      accessToken: data.accessToken,
      accountId: data.accountId,
      role: data.roleName || data.role,
      user: data.email || `account_${data.accountId}`,
      avatar: data.avatar
    });

    const userRole = data.roleName || data.role;
    const fromState = location.state?.from;
    const fromPath = `${fromState?.pathname || ''}${fromState?.search || ''}`;
    const redirectPath = fromPath || '/home';

    if (userRole === 'Admin') {
      navigate('/admin-dashboard');
      return;
    }

    navigate(redirectPath, { replace: true });
  };

  const handleError = (err, fallbackMessage) => {
    if (!err?.response) {
      setError('Không có phản hồi từ server');
      return;
    }

    setError(err.response?.data?.message || fallbackMessage);
  };

  const loginWithGoogle = async (idToken) => {
    setIsLoading(true);
    setError('');

    try {
      const response = await googleLoginApi(idToken);
      handleAuthSuccess(response.data);
    } catch (err) {
      handleError(err, 'Đăng nhập Google thất bại');
    } finally {
      setIsLoading(false);
    }
  };

  const loginWithFacebook = async (accessToken) => {
    setIsLoading(true);
    setError('');

    try {
      const response = await facebookLoginAPI(accessToken);
      handleAuthSuccess(response.data);
    } catch (err) {
      handleError(err, 'Đăng nhập Facebook thất bại');
    } finally {
      setIsLoading(false);
    }
  };

  return {
    loginWithGoogle,
    loginWithFacebook,
    isLoading,
    error,
    setError
  };
};

export default useLogin;
