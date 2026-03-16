import React, { createContext, useState, useContext } from 'react';


//Memory 
const AuthContext = createContext({});

export const AuthProvider = ({ children }) => {
    // Đây chính là "Memory" để lưu Access Token
    const [auth, setAuth] = useState({
        accessToken: null,
        accountId: null,
        role: null,
        user: null
    });

    return (
        <AuthContext.Provider value={{ auth, setAuth }}>
            {children}
        </AuthContext.Provider>
    );
};

// Hook custom để dùng cho gọn
// eslint-disable-next-line react-refresh/only-export-components
export const useAuth = () => useContext(AuthContext);

export default AuthContext;
