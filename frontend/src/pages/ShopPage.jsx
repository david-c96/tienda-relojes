import { FilterSidebar } from "../components/FilterSidebar";
import { ProductCard } from "../components/ProductCard";
import { SearchBar } from "../components/SearchBar";
import { SectionHeading } from "../components/SectionHeading";
import { useStore } from "../store/StoreContext";

export function ShopPage() {
  const { products, filters, setFilter, resetFilters } = useStore();

  const filteredProducts = products
    .filter((product) => {
      const searchMatch =
        filters.search === "" ||
        [product.name, product.brand, product.type].some((value) =>
          value.toLowerCase().includes(filters.search.toLowerCase()),
        );
      const brandMatch = filters.brand === "all" || product.brand === filters.brand;
      const typeMatch = filters.type === "all" || product.type === filters.type;
      const priceMatch = product.price <= filters.price;

      return searchMatch && brandMatch && typeMatch && priceMatch;
    })
    .sort((left, right) => {
      if (filters.sort === "price-asc") {
        return left.price - right.price;
      }

      if (filters.sort === "price-desc") {
        return right.price - left.price;
      }

      if (filters.sort === "popular") {
        return right.popularity - left.popularity;
      }

      return Number(right.featured) - Number(left.featured) || right.popularity - left.popularity;
    });

  return (
    <div className="catalog-page">
      <section className="page-banner">
        <div className="container">
          <SectionHeading
            eyebrow="Catalogo"
            title="Selecciona una pieza por estilo, marca o rango de inversion"
            description="Diseno de exploracion optimizado para desktop y mobile con filtros persistentes, busqueda instantanea y cards preparadas para conectar con API."
          />
          <SearchBar value={filters.search} onChange={(value) => setFilter("search", value)} />
        </div>
      </section>

      <section className="section">
        <div className="container catalog-layout">
          <FilterSidebar filters={filters} setFilter={setFilter} resetFilters={resetFilters} />
          <div className="catalog-results">
            <div className="catalog-results__bar">
              <p>{filteredProducts.length} referencias disponibles</p>
              <span>Scroll fluido, imagenes lazy y jerarquia clara para conversion.</span>
            </div>

            <div className="product-grid">
              {filteredProducts.map((product) => (
                <ProductCard key={product.id} product={product} />
              ))}
            </div>

            {filteredProducts.length === 0 ? (
              <div className="empty-state empty-state--large">
                <p>No encontramos piezas con esos criterios.</p>
                <span>Ajusta filtros o amplia el rango de precio para descubrir mas modelos.</span>
              </div>
            ) : null}
          </div>
        </div>
      </section>
    </div>
  );
}
