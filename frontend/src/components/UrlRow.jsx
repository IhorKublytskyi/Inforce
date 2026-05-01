import { Link } from 'react-router-dom';

const UrlRow = ({ url, canDelete, onDelete, isAuthenticated }) => {
    return (
        <tr>
            <td className="px-4 py-3">
                <div className="text-truncate" style={{ maxWidth: '400px' }}>
                    {url.longUrl}
                </div>
            </td>
            <td className="py-3">
                <a href={url.shortUrl} target="_blank" rel="noreferrer" className="text-decoration-none fw-bold">
                    {url.shortUrl}
                </a>
            </td>
            {isAuthenticated && (
                <td className="py-3 text-end px-4">
                    <div className="btn-group">
                        <Link to={`/info/${url.id}`} className="btn btn-outline-primary btn-sm rounded-pill px-3 me-2">
                            View Details
                        </Link>
                        {canDelete(url) && (
                            <button
                                onClick={() => onDelete(url.id)}
                                className="btn btn-outline-danger btn-sm rounded-pill px-3"
                            >
                                Delete
                            </button>
                        )}
                    </div>
                </td>
            )}
        </tr>
    );
};

export default UrlRow;
