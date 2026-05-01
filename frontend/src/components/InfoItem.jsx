const InfoItem = ({ label, children, className = "col-md-6" }) => {
    return (
        <div className={className}>
            <label className="text-muted small fw-bold text-uppercase">{label}</label>
            <div className="fs-5">{children}</div>
        </div>
    );
};

export default InfoItem;
