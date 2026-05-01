import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Navbar = () => {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <nav className="navbar navbar-expand-lg navbar-dark bg-dark shadow-sm py-3">
            <div className="container">
                <Link className="navbar-brand fw-bold fs-3" to="/">
                    <span className="text-primary">Lo</span>go
                </Link>
                <button className="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
                    <span className="navbar-toggler-icon"></span>
                </button>
                <div className="collapse navbar-collapse" id="navbarNav">
                    <ul className="navbar-nav ms-auto align-items-center">
                        <li className="nav-item">
                            <Link className="nav-link px-3" to="/">Dashboard</Link>
                        </li>
                        <li className="nav-item">
                            <a className="nav-link px-3" href="http://localhost:5000/about">About</a>
                        </li>
                        {user ? (
                            <>
                                <li className="nav-item ms-lg-3">
                                    <span className="navbar-text me-3 text-white">
                                        Hi, <strong>{user.login}</strong>
                                    </span>
                                </li>
                                <li className="nav-item">
                                    <button onClick={handleLogout} className="btn btn-outline-light btn-sm rounded-pill px-3">Logout</button>
                                </li>
                            </>
                        ) : (
                            <li className="nav-item ms-lg-3">
                                <Link className="btn btn-primary rounded-pill px-4" to="/login">Login</Link>
                            </li>
                        )}
                    </ul>
                </div>
            </div>
        </nav>
    );
};

export default Navbar;
