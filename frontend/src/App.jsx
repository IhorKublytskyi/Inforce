import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Navbar from './components/Navbar';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import UrlTablePage from './pages/UrlTablePage';
import UrlInfoPage from './pages/UrlInfoPage';
import { useAuth } from './context/AuthContext';
import { ToastContainer } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

const PrivateRoute = ({ children }) => {
    const { user, loading } = useAuth();
    if (loading) return null;
    return user ? children : <Navigate to="/login" />;
};

function App() {
    return (
        <Router>
            <div className="min-vh-100 bg-light">
                <Navbar />
                <main className="py-4">
                    <Routes>
                        <Route path="/" element={<UrlTablePage />} />
                        <Route path="/login" element={<LoginPage />} />
                        <Route path="/register" element={<RegisterPage />} />
                        <Route 
                            path="/info/:id" 
                            element={
                                <PrivateRoute>
                                    <UrlInfoPage />
                                </PrivateRoute>
                            } 
                        />
                    </Routes>
                </main>
                <ToastContainer position="bottom-right" />
            </div>
        </Router>
    );
}

export default App;
