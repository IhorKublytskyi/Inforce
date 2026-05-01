import UrlRow from './UrlRow';

const UrlTable = ({ urls, isAuthenticated, canDelete, onDelete }) => {
    return (
        <div className="card shadow-sm border-0 rounded-4">
            <div className="card-body p-0">
                <div className="table-responsive">
                    <table className="table table-hover mb-0 align-middle">
                        <thead className="table-light">
                            <tr>
                                <th className="px-4 py-3">Original URL</th>
                                <th className="py-3">Short URL</th>
                                {isAuthenticated && <th className="py-3 text-end px-4">Actions</th>}
                            </tr>
                        </thead>
                        <tbody>
                            {urls.length > 0 ? (
                                urls.map(url => (
                                    <UrlRow 
                                        key={url.id} 
                                        url={url} 
                                        isAuthenticated={isAuthenticated}
                                        canDelete={canDelete}
                                        onDelete={onDelete}
                                    />
                                ))
                            ) : (
                                <tr>
                                    <td colSpan={isAuthenticated ? 3 : 2} className="text-center py-4 text-muted">
                                        No URLs found.
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    );
};

export default UrlTable;
