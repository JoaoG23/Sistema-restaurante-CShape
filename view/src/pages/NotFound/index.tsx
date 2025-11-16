import { Link } from 'react-router-dom'

export const NotFound: React.FC = () => {
  return (
    <div className="container mt-5">
      <div className="row">
        <div className="col-md-8 mx-auto text-center">
          <div className="card">
            <div className="card-body py-5">
              <h1 className="display-1 text-muted">404</h1>
              <h2 className="mb-4">Page Not Found</h2>
              <p className="lead mb-4">
                The page you are looking for might have been removed, had its name changed, or is temporarily unavailable.
              </p>
              <Link to="/" className="btn btn-primary btn-lg">
                Go Back Home
              </Link>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
