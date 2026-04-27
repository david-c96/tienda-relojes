export function SearchBar({ value, onChange }) {
  return (
    <label className="search-bar">
      <span>Buscar referencia, marca o estilo</span>
      <input
        type="search"
        value={value}
        onChange={(event) => onChange(event.target.value)}
        placeholder="Ej. Skeleton, Aurelius, GMT..."
      />
    </label>
  );
}
