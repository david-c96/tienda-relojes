import { brands, types } from "../data/products";

export function FilterSidebar({ filters, setFilter, resetFilters }) {
  return (
    <aside className="filters">
      <div className="filters__head">
        <div>
          <p className="filters__eyebrow">Curaduria</p>
          <h3>Filtrar catalogo</h3>
        </div>
        <button type="button" className="button button--text" onClick={resetFilters}>
          Restablecer
        </button>
      </div>

      <label>
        <span>Marca</span>
        <select value={filters.brand} onChange={(event) => setFilter("brand", event.target.value)}>
          <option value="all">Todas</option>
          {brands.map((brand) => (
            <option key={brand} value={brand}>
              {brand}
            </option>
          ))}
        </select>
      </label>

      <label>
        <span>Tipo</span>
        <select value={filters.type} onChange={(event) => setFilter("type", event.target.value)}>
          <option value="all">Todos</option>
          {types.map((type) => (
            <option key={type} value={type}>
              {type}
            </option>
          ))}
        </select>
      </label>

      <label>
        <span>Precio maximo: ${filters.price.toLocaleString("es-CO")}</span>
        <input
          type="range"
          min="8000"
          max="25000"
          step="250"
          value={filters.price}
          onChange={(event) => setFilter("price", Number(event.target.value))}
        />
      </label>

      <label>
        <span>Ordenar por</span>
        <select value={filters.sort} onChange={(event) => setFilter("sort", event.target.value)}>
          <option value="featured">Destacados</option>
          <option value="price-asc">Precio: menor a mayor</option>
          <option value="price-desc">Precio: mayor a menor</option>
          <option value="popular">Popularidad</option>
        </select>
      </label>
    </aside>
  );
}
