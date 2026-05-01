import { createContext, useState, useEffect, useContext } from 'react';
import { jwtDecode } from 'jwt-decode';

const AuthContext = createContext(null);

export const AuthProvider = ({ children }) => {
    const [user, setUser] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        const token = localStorage.getItem('token');
        if (token) {
            try {
                const decoded = jwtDecode(token);
                setUser({
                    id: decoded.sub,
                    email: decoded.email,
                    login: decoded.login,
                    roles: Array.isArray(decoded.role) ? decoded.role : [decoded.role],
                    permissions: Array.isArray(decoded.permission) ? decoded.permission : [decoded.permission],
                });
            } catch (e) {
                localStorage.removeItem('token');
            }
        }
        setLoading(false);
    }, []);

    const login = (token) => {
        localStorage.setItem('token', token);
        document.cookie = `token=${token}; path=/; SameSite=Lax`;

        const decoded = jwtDecode(token);
        setUser({
            id: decoded.sub,
            email: decoded.email,
            login: decoded.login,
            roles: Array.isArray(decoded.role) ? decoded.role : [decoded.role],
            permissions: Array.isArray(decoded.permission) ? decoded.permission : [decoded.permission],
        });
    };

    const logout = () => {
        localStorage.removeItem('token');
        document.cookie = "token=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;";
        setUser(null);
    };

    const hasPermission = (permission) => user?.permissions?.includes(permission);
    const isAdmin = () => user?.roles?.includes('Admin');

    return (
        <AuthContext.Provider value={{ user, login, logout, hasPermission, isAdmin, loading }}>
            {children}
        </AuthContext.Provider>
    );
};

export const useAuth = () => useContext(AuthContext);
