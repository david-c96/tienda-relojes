import { Link } from "react-router-dom";
import { QuantitySelector } from "../components/QuantitySelector";
import { formatCurrency } from "../data/products";
import { useStore } from "../store/StoreContext";

export function CartPage() {
  const { cartItems, cartSubtotal, removeFromCart, updateQuantity } = useStore();
  const shipping = cartItems.length > 0 ? 120 : 0;
  const taxes = cartSubtotal * 0.08;
  const total = cartSubtotal + shipping + taxes;

  return (
    <section className="section">
      <div className="container cart-page">
        <div>
          <div className="section-heading">
            <p className="section-heading__eyebrow">Carrito</p>
            <h1>Resumen de tu seleccion</h1>
            <p className="section-heading__description">
              Edita cantidades, elimina referencias y revisa el total antes de pasar al checkout.
            </p>
          </div>

          {cartItems.length === 0 ? (
            <div className="empty-state empty-state--large">
              <p>No hay productos en el carrito.</p>
              <Link to="/shop" className="button">
                Ir al catalogo
              </Link>
            </div>
          ) : (
            <div className="cart-list">
              {cartItems.map((item) => (
                <article key={item.id} className="cart-list__item">
                  <img src={item.image} alt={item.name} loading="lazy" />
                  <div>
                    <p>{item.brand}</p>
                    <h3>{item.name}</h3>
                    <span>{item.type}</span>
                  </div>
                  <QuantitySelector
                    value={item.quantity}
                    max={item.stock}
                    onChange={(quantity) => updateQuantity(item.id, quantity)}
                  />
                  <strong>{formatCurrency(item.lineTotal)}</strong>
                  <button type="button" className="button button--text" onClick={() => removeFromCart(item.id)}>
                    Eliminar
                  </button>
                </article>
              ))}
            </div>
          )}
        </div>

        <aside className="order-summary">
          <h2>Resumen de compra</h2>
          <div className="summary-line">
            <span>Subtotal</span>
            <strong>{formatCurrency(cartSubtotal)}</strong>
          </div>
          <div className="summary-line">
            <span>Envio asegurado</span>
            <strong>{formatCurrency(shipping)}</strong>
          </div>
          <div className="summary-line">
            <span>Impuestos estimados</span>
            <strong>{formatCurrency(taxes)}</strong>
          </div>
          <div className="summary-line summary-line--total">
            <span>Total</span>
            <strong>{formatCurrency(total)}</strong>
          </div>
          <Link to="/checkout" className="button" aria-disabled={cartItems.length === 0}>
            Continuar al pago
          </Link>
        </aside>
      </div>
    </section>
  );
}
