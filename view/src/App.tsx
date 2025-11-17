import { Routes, Route } from "react-router-dom";
import { Navigation } from "./components/Navigation";
import { Footer } from "./components/Footer";
import { Login } from "./pages/Login";
import { NotFound } from "./pages/NotFound";
import { PrivateRoute } from "./components/PrivateRoute";
import { ToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css";

type Props = {
  children?: React.ReactNode | React.ReactNode[];
};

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
            path="cozinha"
            element={
              <PrivateRoute allowedRoleIds={[2]} redirectTo="/">
                <Layout>
                  <h1>Cozinha</h1>
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="copa"
            element={
              <PrivateRoute allowedRoleIds={[3]} redirectTo="/">
                <Layout>
                  <h1>Copa</h1>
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="garcom"
            element={
              <PrivateRoute allowedRoleIds={[1]} redirectTo="/">
                <Layout>
                  <h1>Garçom</h1>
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
