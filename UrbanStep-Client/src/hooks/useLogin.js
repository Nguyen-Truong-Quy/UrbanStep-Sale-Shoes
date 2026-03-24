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
  const [lockInfo, setLockInfo] = useState(null);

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
    const responseData = err?.response?.data;

    if (!err?.response) {
      setError('Khong co phan hoi tu server');
      setLockInfo(null);
      return;
    }

    if (responseData?.code === 'ACCOUNT_LOCKED') {
      setLockInfo({
        code: responseData.code,
        lockedUntilUtc: responseData.lockedUntilUtc || null
      });
    } else {
      setLockInfo(null);
    }

    setError(responseData?.message || fallbackMessage);
  };

  const loginWithGoogle = async (idToken) => {
    setIsLoading(true);
    setError('');
    setLockInfo(null);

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
    setLockInfo(null);

    try {
      const response = await facebookLoginAPI(accessToken);
      handleAuthSuccess(response.data);
    } catch (err) {
      handleError(err, 'Dang nhap Facebook that bai');
    } finally {
      setIsLoading(false);
    }
  };

  const dismissLockInfo = () => {
    setLockInfo(null);
    setError('');
  };

  return {
    loginWithGoogle,
    loginWithFacebook,
    isLoading,
    error,
    setError,
    lockInfo,
    dismissLockInfo
  };
};

export default useLogin;
