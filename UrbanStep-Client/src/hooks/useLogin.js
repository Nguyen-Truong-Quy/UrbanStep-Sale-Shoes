import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../Context/AuthProvider';
import { googleLoginApi, facebookLoginAPI } from '../api/auth';

const useLogin = () => {
  const { setAuth } = useAuth();
  const navigate = useNavigate();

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
    if (userRole === 'Admin') {
      navigate('/admin-dashboard');
      return;
    }

    navigate('/home');
  };

  const handleError = (err, fallbackMessage) => {
    if (!err?.response) {
      setError('Khong co phan hoi tu server');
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
      handleError(err, 'Dang nhap Google that bai');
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
      handleError(err, 'Dang nhap Facebook that bai');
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
