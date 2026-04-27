import { Link } from "react-router-dom";
import { ProductCard } from "../components/ProductCard";
import { SectionHeading } from "../components/SectionHeading";
import { products } from "../data/products";

const featuredProducts = products.filter((product) => product.featured);

export function HomePage() {
  return (
    <div className="home-page">
      <section className="hero">
        <div className="container hero__grid">
          <div className="hero__content">
            <p className="hero__eyebrow">Luxury timekeeping, digitally reimagined</p>
            <h1>Relojes de alta gama con una experiencia de compra sobria, exclusiva y memorable.</h1>
            <p className="hero__description">
              Disenamos una boutique digital para convertir admiracion en compra: narrativa de
              marca, catalogo curado, descubrimiento intuitivo y checkout sin friccion.
            </p>
            <div className="hero__actions">
              <Link to="/shop" className="button">
                Descubrir coleccion
              </Link>
              <a href="#story" className="button button--ghost">
                Conocer la maison
              </a>
            </div>
            <div className="hero__highlights">
              <div>
                <strong>+20</strong>
                <span>Referencias curadas</span>
              </div>
              <div>
                <strong>24/7</strong>
                <span>Atencion concierge</span>
              </div>
              <div>
                <strong>100%</strong>
                <span>Autenticacion garantizada</span>
              </div>
            </div>
          </div>

          <div className="hero__visual">
            <div className="hero-watch-card">
              <img src={featuredProducts[0].image} alt={featuredProducts[0].name} />
              <div className="hero-watch-card__label">
                <p>Maison selection</p>
                <strong>{featuredProducts[0].name}</strong>
                <span>{featuredProducts[0].brand}</span>
              </div>
            </div>
          </div>
        </div>
      </section>

      <section className="section section--soft">
        <div className="container">
          <SectionHeading
            eyebrow="Destacados"
            title="Piezas iconicas con margen alto de conversion"
            description="Cards enfocadas en imagen, credibilidad, precio y accion inmediata para acelerar el paso hacia detalle o carrito."
          />
          <div className="product-grid">
            {featuredProducts.map((product) => (
              <ProductCard key={product.id} product={product} />
            ))}
          </div>
        </div>
      </section>

      <section id="story" className="section story-section">
        <div className="container story-grid">
          <div>
            <SectionHeading
              eyebrow="Storytelling"
              title="Un universo visual listo para elevar cualquier branding futuro"
              description="El sistema usa tokens, superficies, acentos y tipografia editorial para que luego puedas reemplazar logo, colores e imagenes sin rehacer la arquitectura."
            />
          </div>
          <div className="story-cards">
            <article>
              <span>01</span>
              <h3>Confianza inmediata</h3>
              <p>Pruebas sociales, garantia, stock y narrativa premium en cada punto de contacto.</p>
            </article>
            <article>
              <span>02</span>
              <h3>Exploracion guiada</h3>
              <p>Filtros, busqueda y ordenamiento para que el usuario llegue rapido a su referencia ideal.</p>
            </article>
            <article>
              <span>03</span>
              <h3>Checkout claro</h3>
              <p>Flujo corto, validado y acompanado por un resumen siempre visible de la compra.</p>
            </article>
          </div>
        </div>
      </section>

      <section id="services" className="section section--soft services">
        <div className="container services__grid">
          <article>
            <p>Servicio privado</p>
            <h3>Asesoria 1:1 para piezas de coleccion</h3>
            <span>Atencion personalizada, sourcing internacional y seguimiento postventa.</span>
          </article>
          <article>
            <p>Logistica segura</p>
            <h3>Entrega asegurada y experiencia white-glove</h3>
            <span>Notificaciones claras, empaque premium y cobertura internacional.</span>
          </article>
          <article>
            <p>Fidelizacion</p>
            <h3>Relacion duradera con cada comprador</h3>
            <span>Garantia, mantenimiento y acceso prioritario a futuras colecciones.</span>
          </article>
        </div>
      </section>
    </div>
  );
}
