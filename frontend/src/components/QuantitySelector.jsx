export function QuantitySelector({ value, onChange, max = 10 }) {
  return (
    <div className="quantity-selector">
      <button type="button" onClick={() => onChange(Math.max(1, value - 1))}>
        -
      </button>
      <span>{value}</span>
      <button type="button" onClick={() => onChange(Math.min(max, value + 1))}>
        +
      </button>
    </div>
  );
}
