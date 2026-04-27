import { NavLink } from "react-router-dom";
import { useStore } from "../store/StoreContext";

export function Navbar() {
  const { cartCount, setIsCartOpen } = useStore();

  return (
    <header className="navbar">
      <div className="container navbar__inner">
        <NavLink to="/" className="brand-mark">
          <span className="brand-mark__crest">C</span>
          <div>
            <p>Chronos Atelier</p>
            <span>Haute Horlogerie Boutique</span>
          </div>
        </NavLink>

        <nav className="navbar__links" aria-label="Principal">
          <NavLink to="/">Inicio</NavLink>
          <NavLink to="/shop">Catalogo</NavLink>
          <a href="#story">Maison</a>
          <a href="#services">Experiencia</a>
        </nav>

        <div className="navbar__actions">
          <NavLink to="/shop" className="button button--ghost">
            Explorar
          </NavLink>
          <button
            type="button"
            className="cart-badge"
            onClick={() => setIsCartOpen(true)}
            aria-label={`Abrir carrito con ${cartCount} articulos`}
          >
            Carrito
            <span>{cartCount}</span>
          </button>
        </div>
      </div>
    </header>
  );
}
