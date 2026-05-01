import { useState } from 'react';
import api from '../api/axios';
import { useNavigate, Link } from 'react-router-dom';
import { toast } from 'react-toastify';
import AuthLayout from '../components/AuthLayout';

const RegisterPage = () => {
    const [login, setLogin] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const navigate = useNavigate();

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            await api.post('/api/auth/register', { login, email, password });
            toast.success('Registration successful! Please log in.');
            navigate('/login');
        } catch (error) {
            const data = error.response?.data;
            if (data?.errors) {
                const messages = Object.values(data.errors).flat().join(' ');
                toast.error(messages);
            } else {
                toast.error(data?.detail || 'Registration failed');
            }
        }
    };

    return (
        <AuthLayout title="Register">
            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label className="form-label text-muted small">Username</label>
                    <input
                        type="text"
                        className="form-control rounded-3"
                        value={login}
                        onChange={(e) => setLogin(e.target.value)}
                        required
                    />
                </div>
                <div className="mb-3">
                    <label className="form-label text-muted small">Email address</label>
                    <input
                        type="email"
                        className="form-control rounded-3"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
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
                    Create Account
                </button>
                <div className="text-center">
                    <span className="text-muted small">Already have an account? </span>
                    <Link to="/login" className="text-primary small fw-bold text-decoration-none">Sign In</Link>
                </div>
            </form>
        </AuthLayout>
    );
};

export default RegisterPage;
