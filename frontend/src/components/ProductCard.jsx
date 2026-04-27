import { Link } from "react-router-dom";
import { formatCurrency } from "../data/products";
import { useStore } from "../store/StoreContext";

export function ProductCard({ product }) {
  const { addToCart } = useStore();

  return (
    <article className="product-card">
      <div className="product-card__media">
        <img src={product.image} alt={product.name} loading="lazy" />
        <span className="product-card__badge">{product.badge}</span>
      </div>

      <div className="product-card__body">
        <div className="product-card__meta">
          <span>{product.brand}</span>
          <span>{product.type}</span>
        </div>
        <h3>{product.name}</h3>
        <p>{product.description}</p>
        <div className="product-card__rating">
          <strong>{product.rating}</strong>
          <span>({product.reviewCount} resenas)</span>
        </div>
        <div className="product-card__footer">
          <strong>{formatCurrency(product.price)}</strong>
          <div className="product-card__actions">
            <Link to={`/product/${product.id}`} className="button button--ghost">
              Ver detalle
            </Link>
            <button type="button" className="button" onClick={() => addToCart(product)}>
              Anadir
            </button>
          </div>
        </div>
      </div>
    </article>
  );
}
