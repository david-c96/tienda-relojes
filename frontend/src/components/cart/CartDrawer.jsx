import { Link } from "react-router-dom";
import { formatCurrency } from "../../data/products";
import { useStore } from "../../store/StoreContext";
import { QuantitySelector } from "../QuantitySelector";

export function CartDrawer() {
  const {
    cartItems,
    cartSubtotal,
    isCartOpen,
    setIsCartOpen,
    removeFromCart,
    updateQuantity,
  } = useStore();

  return (
    <>
      <div
        className={`cart-overlay ${isCartOpen ? "is-visible" : ""}`}
        onClick={() => setIsCartOpen(false)}
        aria-hidden={!isCartOpen}
      />
      <aside className={`cart-drawer ${isCartOpen ? "is-open" : ""}`}>
        <div className="cart-drawer__head">
          <div>
            <p>Minicarrito</p>
            <h3>Tu seleccion privada</h3>
          </div>
          <button type="button" className="button button--text" onClick={() => setIsCartOpen(false)}>
            Cerrar
          </button>
        </div>

        <div className="cart-drawer__items">
          {cartItems.length === 0 ? (
            <div className="empty-state">
              <p>Tu carrito esta vacio por ahora.</p>
              <span>Explora piezas iconicas y agrega tus favoritas.</span>
            </div>
          ) : (
            cartItems.map((item) => (
              <article key={item.id} className="cart-item">
                <img src={item.image} alt={item.name} loading="lazy" />
                <div>
                  <p>{item.brand}</p>
                  <h4>{item.name}</h4>
                  <strong>{formatCurrency(item.lineTotal)}</strong>
                  <QuantitySelector
                    value={item.quantity}
                    max={item.stock}
                    onChange={(quantity) => updateQuantity(item.id, quantity)}
                  />
                  <button
                    type="button"
                    className="button button--text"
                    onClick={() => removeFromCart(item.id)}
                  >
                    Eliminar
                  </button>
                </div>
              </article>
            ))
          )}
        </div>

        <div className="cart-drawer__footer">
          <div className="summary-line">
            <span>Subtotal</span>
            <strong>{formatCurrency(cartSubtotal)}</strong>
          </div>
          <Link to="/cart" className="button button--ghost" onClick={() => setIsCartOpen(false)}>
            Ver carrito
          </Link>
          <Link to="/checkout" className="button" onClick={() => setIsCartOpen(false)}>
            Ir a checkout
          </Link>
        </div>
      </aside>
    </>
  );
}
