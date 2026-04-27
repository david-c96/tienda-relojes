import { Link } from "react-router-dom";

export function Footer() {
  return (
    <footer className="footer">
      <div className="container footer__grid">
        <div>
          <p className="footer__eyebrow">Chronos Atelier</p>
          <p className="footer__copy">
            Curamos relojes de alta gama con una experiencia digital pensada para convertir
            interes en confianza.
          </p>
        </div>

        <div>
          <h3>Atelier</h3>
          <a href="#story">Nuestra historia</a>
          <a href="#services">Servicios privados</a>
          <Link to="/shop">Catalogo</Link>
        </div>

        <div>
          <h3>Compra</h3>
          <Link to="/cart">Carrito</Link>
          <Link to="/checkout">Checkout</Link>
          <Link to="/shop">Marcas</Link>
        </div>

        <div>
          <h3>Confianza</h3>
          <p>Envio asegurado internacional</p>
          <p>Autenticacion y garantia extendida</p>
          <p>Atencion concierge 24/7</p>
        </div>
      </div>
    </footer>
  );
}
