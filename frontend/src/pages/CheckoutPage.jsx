import { useState } from "react";
import { formatCurrency } from "../data/products";
import { useStore } from "../store/StoreContext";

const initialForm = {
  fullName: "",
  email: "",
  phone: "",
  city: "",
  address: "",
  paymentMethod: "card",
};

export function CheckoutPage() {
  const { cartItems, cartSubtotal, clearCart } = useStore();
  const [formData, setFormData] = useState(initialForm);
  const [errors, setErrors] = useState({});
  const [isSubmitted, setIsSubmitted] = useState(false);

  const shipping = cartItems.length > 0 ? 120 : 0;
  const taxes = cartSubtotal * 0.08;
  const total = cartSubtotal + shipping + taxes;

  const handleChange = (event) => {
    const { name, value } = event.target;
    setFormData((current) => ({
      ...current,
      [name]: value,
    }));
  };

  const handleSubmit = (event) => {
    event.preventDefault();

    const nextErrors = {};
    ["fullName", "email", "phone", "city", "address"].forEach((field) => {
      if (!formData[field].trim()) {
        nextErrors[field] = "Este campo es obligatorio";
      }
    });

    if (!formData.email.includes("@")) {
      nextErrors.email = "Ingresa un email valido";
    }

    setErrors(nextErrors);

    if (Object.keys(nextErrors).length > 0 || cartItems.length === 0) {
      return;
    }

    setIsSubmitted(true);
    clearCart();
    setFormData(initialForm);
  };

  return (
    <section className="section">
      <div className="container checkout-page">
        <div>
          <div className="section-heading">
            <p className="section-heading__eyebrow">Checkout</p>
            <h1>Flujo simple, validado y listo para integrar pasarela de pago</h1>
            <p className="section-heading__description">
              Este formulario ya separa UI, validacion y resumen para conectarlo despues a un backend o PSP.
            </p>
          </div>

          {isSubmitted ? (
            <div className="success-panel">
              <p>Solicitud registrada correctamente.</p>
              <span>Tu concierge te contactara para confirmar pago, autenticacion y entrega.</span>
            </div>
          ) : null}

          <form className="checkout-form" onSubmit={handleSubmit} noValidate>
            <div className="form-grid">
              <label>
                <span>Nombre completo</span>
                <input name="fullName" value={formData.fullName} onChange={handleChange} />
                {errors.fullName ? <small>{errors.fullName}</small> : null}
              </label>
              <label>
                <span>Email</span>
                <input name="email" type="email" value={formData.email} onChange={handleChange} />
                {errors.email ? <small>{errors.email}</small> : null}
              </label>
              <label>
                <span>Telefono</span>
                <input name="phone" value={formData.phone} onChange={handleChange} />
                {errors.phone ? <small>{errors.phone}</small> : null}
              </label>
              <label>
                <span>Ciudad</span>
                <input name="city" value={formData.city} onChange={handleChange} />
                {errors.city ? <small>{errors.city}</small> : null}
              </label>
            </div>

            <label>
              <span>Direccion de entrega</span>
              <input name="address" value={formData.address} onChange={handleChange} />
              {errors.address ? <small>{errors.address}</small> : null}
            </label>

            <label>
              <span>Metodo de pago</span>
              <select name="paymentMethod" value={formData.paymentMethod} onChange={handleChange}>
                <option value="card">Tarjeta premium</option>
                <option value="wire">Transferencia bancaria</option>
                <option value="advisor">Asesor comercial</option>
              </select>
            </label>

            <button type="submit" className="button">
              Confirmar pedido
            </button>
          </form>
        </div>

        <aside className="order-summary">
          <h2>Resumen final</h2>
          {cartItems.map((item) => (
            <div key={item.id} className="summary-line">
              <span>
                {item.name} x {item.quantity}
              </span>
              <strong>{formatCurrency(item.lineTotal)}</strong>
            </div>
          ))}
          <div className="summary-line">
            <span>Subtotal</span>
            <strong>{formatCurrency(cartSubtotal)}</strong>
          </div>
          <div className="summary-line">
            <span>Envio</span>
            <strong>{formatCurrency(shipping)}</strong>
          </div>
          <div className="summary-line">
            <span>Impuestos</span>
            <strong>{formatCurrency(taxes)}</strong>
          </div>
          <div className="summary-line summary-line--total">
            <span>Total</span>
            <strong>{formatCurrency(total)}</strong>
          </div>
        </aside>
      </div>
    </section>
  );
}
