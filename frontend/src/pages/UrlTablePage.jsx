import { useState, useEffect } from 'react';
import api from '../api/axios';
import { useAuth } from '../context/AuthContext';
import { toast } from 'react-toastify';
import UrlForm from '../components/UrlForm';
import UrlTable from '../components/UrlTable';

const UrlTablePage = () => {
    const [urls, setUrls] = useState([]);
    const [newUrl, setNewUrl] = useState('');
    const { user, isAdmin } = useAuth();

    useEffect(() => {
        fetchUrls();
    }, []);

    const fetchUrls = async () => {
        try {
            const response = await api.get('/api/urls?page=1&pageSize=100');
            setUrls(response.data.items || []);
        } catch (error) {
            toast.error('Failed to fetch URLs');
        }
    };

    const handleAdd = async (e) => {
        e.preventDefault();
        try {
            await api.post('/api/shorten', { url: newUrl });
            await fetchUrls();
            setNewUrl('');
            toast.success('URL shortened successfully!');
        } catch (error) {
            toast.error(error.response?.data?.detail || 'Failed to add URL');
        }
    };

    const handleDelete = async (id) => {
        if (!window.confirm('Are you sure?')) return;
        try {
            await api.delete(`/api/urls/${id}`);
            setUrls(urls.filter(u => u.id !== id));
            toast.success('URL deleted');
        } catch (error) {
            toast.error('Failed to delete URL');
        }
    };

    const canDelete = (url) => {
        return isAdmin() || (user && url.createdById == user.id);
    };

    return (
        <div className="container mt-4">
            <h1 className="mb-4 fw-bold">URL Dashboard</h1>

            {user && (
                <UrlForm 
                    value={newUrl} 
                    onChange={setNewUrl} 
                    onSubmit={handleAdd} 
                />
            )}

            <UrlTable 
                urls={urls} 
                isAuthenticated={!!user} 
                canDelete={canDelete} 
                onDelete={handleDelete} 
            />
        </div>
    );
};

export default UrlTablePage;
