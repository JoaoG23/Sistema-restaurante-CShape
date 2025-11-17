import { ToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css";

import { Routes, Route } from "react-router-dom";
import { Navigation } from "./components/Navigation";
import { Login } from "./pages/Login";
import { NotFound } from "./pages/NotFound";
import { PrivateRoute } from "./components/PrivateRoute";
import { Cozinha } from "./pages/Cozinha";
import { Copa } from "./pages/Copa";
import { Usuario } from "./pages/Usuario";
import { PedidosGarcom } from "./pages/PedidosGarcom";
import { CriarPedido } from "./pages/CriarPedido";


type Props = {
  children?: React.ReactNode | React.ReactNode[];
};

const Layout: React.FC<Props> = ({ children }) => {
  return (
    <main className="">
      <Navigation />
      <section className="flex-grow-1 container h-39">{children}</section>
    </main>
  );
};

function App() {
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
                  <Cozinha />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="criar_pedido"
            element={
              <PrivateRoute allowedRoleIds={[1]} redirectTo="/">
                <Layout>
                  <CriarPedido />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="copa"
            element={
              <PrivateRoute allowedRoleIds={[3]} redirectTo="/">
                <Layout>
                  <Copa />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="garcom"
            element={
              <PrivateRoute allowedRoleIds={[1]} redirectTo="/">
                <Layout>
                  <PedidosGarcom />
                </Layout>
              </PrivateRoute>
            }
          />
          <Route
            path="usuario"
            element={
              <PrivateRoute redirectTo="/">
                <Layout>
                  <Usuario />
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
