import { Outlet, useLocation } from "react-router-dom";
import { CartDrawer } from "./cart/CartDrawer";
import { Footer } from "./Footer";
import { Navbar } from "./Navbar";

export function MainLayout() {
  const location = useLocation();

  return (
    <div className="site-shell">
      <Navbar />
      <CartDrawer />
      <main key={location.pathname} className="page-shell">
        <Outlet />
      </main>
      <Footer />
    </div>
  );
}
