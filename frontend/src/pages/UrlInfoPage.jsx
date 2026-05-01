import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../api/axios';
import { toast } from 'react-toastify';
import InfoItem from '../components/InfoItem';

const UrlInfoPage = () => {
    const { id } = useParams();
    const [url, setUrl] = useState(null);
    const [loading, setLoading] = useState(true);
    const navigate = useNavigate();

    useEffect(() => {
        const fetchDetails = async () => {
            try {
                const response = await api.get(`/api/urls/${id}`);
                setUrl(response.data);
            } catch (error) {
                toast.error('Failed to load URL details');
                navigate('/');
            } finally {
                setLoading(false);
            }
        };
        fetchDetails();
    }, [id, navigate]);

    if (loading) return (
        <div className="container mt-5 text-center">
            <div className="spinner-border text-primary"></div>
        </div>
    );
    
    if (!url) return null;

    return (
        <div className="container mt-5">
            <div className="row justify-content-center">
                <div className="col-md-8">
                    <div className="card shadow-lg border-0 rounded-4 overflow-hidden">
                        <div className="bg-primary p-4 text-white">
                            <h2 className="mb-0 fw-bold">URL Information</h2>
                        </div>
                        <div className="card-body p-4">
                            <InfoItem label="Full URL" className="mb-4">
                                <span className="lead text-break">{url.longUrl}</span>
                            </InfoItem>

                            <div className="row g-4">
                                <InfoItem label="Short URL">
                                    <a href={url.shortUrl} target="_blank" rel="noreferrer" className="text-decoration-none fw-bold text-primary">
                                        {url.shortUrl}
                                    </a>
                                </InfoItem>

                                <InfoItem label="Created At">
                                    {new Date(url.createdAt).toLocaleString()}
                                </InfoItem>

                                <InfoItem label="Created By ID">
                                    {url.createdById}
                                </InfoItem>

                                <InfoItem label="User Login">
                                    <span className="fw-bold">{url.userLogin || 'System'}</span>
                                </InfoItem>
                            </div>

                            <hr className="my-4" />
                            <button onClick={() => navigate(-1)} className="btn btn-secondary px-4 rounded-pill shadow-sm">
                                Back to Dashboard
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default UrlInfoPage;
