import axios from '../../config/axios';

export const googleLoginApi = async (idToken) => {
  return await axios.post('/auth/google-login', { idToken });
};

export const facebookLoginAPI = async (accessToken) => {
  return await axios.post('/auth/login-facebook', { accessToken });
};

export const logoutApi = async () => {
  return await axios.post('/auth/logout');
};
