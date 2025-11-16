import { Routes, Route } from "react-router-dom";
import { Navigation } from "./components/Navigation";
import { Footer } from "./components/Footer";
import { Login } from "./pages/Login";
import { NotFound } from "./pages/NotFound";
import { useAuth } from "./contexts/useAuth";
import { PrivateRoute } from "./components/PrivateRoute";

function App() {
  const { isAuthenticated } = useAuth();

  return (
    <div className="d-flex flex-column min-vh-100">
      {isAuthenticated && <Navigation />}
      <main className="flex-grow-1">
        <Routes>
          <Route path="/" element={<Login />} />
          <Route
            path="/home"
            element={
              <PrivateRoute redirectTo="/">
                <div> teste</div>
              </PrivateRoute>
            }
          />
          <Route path="*" element={<NotFound />} />
        </Routes>
      </main>
      <Footer />
    </div>
  );
}

export default App;
