import { Link } from "react-router-dom";

export function NotFoundPage() {
  return (
    <section className="section">
      <div className="container empty-state empty-state--large">
        <p>La pagina que buscas no esta disponible.</p>
        <Link to="/" className="button">
          Volver al inicio
        </Link>
      </div>
    </section>
  );
}
