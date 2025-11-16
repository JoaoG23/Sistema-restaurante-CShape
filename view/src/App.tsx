import { Routes, Route } from "react-router-dom";
import { Navigation } from "./components/Navigation";
import { Footer } from "./components/Footer";
import { Login } from "./pages/Login";
import { NotFound } from "./pages/NotFound";
import { useAuth } from "./contexts/useAuth";
import { PrivateRoute } from "./components/PrivateRoute";
type Props = {
  children?: React.ReactNode | React.ReactNode[];
};
import { ToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css";
const Layout: React.FC<Props> = ({ children }) => {
  return (
    <main className="">
      <Navigation />
      <section className="flex-grow-1">{children}</section>
      <Footer />
    </main>
  );
};

function App() {
  // const { isAuthenticated } = useAuth();

  return (
    <>
      <Routes>
        <Route path="/" element={<Login />} />
        <Route path="logged">
          <Route
            path="home"
            element={
              <PrivateRoute allowedRoleIds={[2]} redirectTo="/">
                <Layout>
                  <h1> Home</h1>
                </Layout>
              </PrivateRoute>
            }
          />
        </Route>
        <Route path="*" element={<NotFound />} />
      </Routes>
      <ToastContainer />
    </>
  );
}

export default App;
