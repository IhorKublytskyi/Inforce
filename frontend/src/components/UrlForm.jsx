const UrlForm = ({ value, onChange, onSubmit }) => {
    return (
        <div className="card mb-4 shadow-sm border-0 rounded-4">
            <div className="card-body p-4">
                <h5 className="card-title mb-3 fw-bold">Add New URL</h5>
                <form onSubmit={onSubmit} className="row g-3">
                    <div className="col-md-10">
                        <input
                            type="url"
                            className="form-control rounded-3"
                            placeholder="Enter full URL here..."
                            value={value}
                            onChange={(e) => onChange(e.target.value)}
                            required
                        />
                    </div>
                    <div className="col-md-2">
                        <button type="submit" className="btn btn-success w-100 rounded-3 fw-bold">Shorten</button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default UrlForm;
