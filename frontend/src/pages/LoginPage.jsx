import { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import api from '../api/axios';
import { useNavigate, Link } from 'react-router-dom';
import { toast } from 'react-toastify';
import AuthLayout from '../components/AuthLayout';

const LoginPage = () => {
    const [login, setLogin] = useState('');
    const [password, setPassword] = useState('');
    const { login: authLogin } = useAuth();
    const navigate = useNavigate();

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            const response = await api.post('/api/auth/login', { email: login, password });
            authLogin(response.data.accessToken);
            toast.success('Successfully logged in!');
            navigate('/');
        } catch (error) {
            const data = error.response?.data;
            if (data?.errors) {
                const messages = Object.values(data.errors).flat().join(' ');
                toast.error(messages);
            } else {
                toast.error(data?.detail || 'Login failed');
            }
        }
    };

    return (
        <AuthLayout title="Login">
            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label className="form-label text-muted small">Email</label>
                    <input
                        type="email"
                        className="form-control rounded-3"
                        value={login}
                        onChange={(e) => setLogin(e.target.value)}
                        required
                    />
                </div>
                <div className="mb-4">
                    <label className="form-label text-muted small">Password</label>
                    <input
                        type="password"
                        className="form-control rounded-3"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        required
                    />
                </div>
                <button type="submit" className="btn btn-primary w-100 py-2 rounded-3 fw-bold mb-3 shadow-sm">
                    Sign In
                </button>
                <div className="text-center">
                    <span className="text-muted small">Don't have an account? </span>
                    <Link to="/register" className="text-primary small fw-bold text-decoration-none">Sign Up</Link>
                </div>
            </form>
        </AuthLayout>
    );
};

export default LoginPage;
