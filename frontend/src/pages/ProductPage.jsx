import { Link, useParams } from "react-router-dom";
import { ProductCard } from "../components/ProductCard";
import { ProductGallery } from "../components/ProductGallery";
import { QuantitySelector } from "../components/QuantitySelector";
import { SectionHeading } from "../components/SectionHeading";
import { formatCurrency, products } from "../data/products";
import { useStore } from "../store/StoreContext";
import { useState } from "react";

export function ProductPage() {
  const { productId } = useParams();
  const { addToCart } = useStore();
  const [quantity, setQuantity] = useState(1);

  const product = products.find((entry) => entry.id === productId);

  if (!product) {
    return (
      <section className="section">
        <div className="container empty-state empty-state--large">
          <p>La referencia solicitada no existe.</p>
          <Link to="/shop" className="button">
            Volver al catalogo
          </Link>
        </div>
      </section>
    );
  }

  const relatedProducts = products
    .filter((entry) => entry.id !== product.id && entry.type === product.type)
    .slice(0, 3);

  return (
    <div className="product-page">
      <section className="section">
        <div className="container product-layout">
          <ProductGallery gallery={product.gallery} name={product.name} />

          <div className="product-summary">
            <p className="product-summary__eyebrow">
              {product.brand} / {product.type}
            </p>
            <h1>{product.name}</h1>
            <p className="product-summary__description">{product.description}</p>

            <div className="product-summary__stats">
              <div>
                <span>Precio</span>
                <strong>{formatCurrency(product.price)}</strong>
              </div>
              <div>
                <span>Disponibilidad</span>
                <strong>{product.stock} unidades</strong>
              </div>
              <div>
                <span>Valoracion</span>
                <strong>
                  {product.rating} / 5 ({product.reviewCount})
                </strong>
              </div>
            </div>

            <ul className="detail-list">
              {product.details.map((detail) => (
                <li key={detail}>{detail}</li>
              ))}
            </ul>

            <div className="product-summary__buybox">
              <QuantitySelector value={quantity} max={product.stock} onChange={setQuantity} />
              <button type="button" className="button" onClick={() => addToCart(product, quantity)}>
                Anadir al carrito
              </button>
            </div>

            <div className="trust-panel">
              <p>Envio asegurado</p>
              <p>Autenticidad certificada</p>
              <p>Devolucion premium en 14 dias</p>
            </div>
          </div>
        </div>
      </section>

      <section className="section section--soft">
        <div className="container">
          <SectionHeading
            eyebrow="Relacionados"
            title="Otras piezas para el mismo perfil de cliente"
          />
          <div className="product-grid">
            {relatedProducts.map((relatedProduct) => (
              <ProductCard key={relatedProduct.id} product={relatedProduct} />
            ))}
          </div>
        </div>
      </section>
    </div>
  );
}
