import { createContext, useContext, useEffect, useState } from "react";
import { products } from "../data/products";

const StoreContext = createContext(null);
const STORAGE_KEY = "chronos-atelier-state";

const initialFilters = {
  search: "",
  brand: "all",
  type: "all",
  price: 25000,
  sort: "featured",
};

export function StoreProvider({ children }) {
  const [cart, setCart] = useState([]);
  const [filters, setFilters] = useState(initialFilters);
  const [isCartOpen, setIsCartOpen] = useState(false);

  useEffect(() => {
    const savedState = window.localStorage.getItem(STORAGE_KEY);

    if (!savedState) {
      return;
    }

    const parsed = JSON.parse(savedState);
    setCart(parsed.cart ?? []);
    setFilters((current) => ({ ...current, ...(parsed.filters ?? {}) }));
  }, []);

  useEffect(() => {
    window.localStorage.setItem(
      STORAGE_KEY,
      JSON.stringify({
        cart,
        filters,
      }),
    );
  }, [cart, filters]);

  const addToCart = (product, quantity = 1) => {
    setCart((currentCart) => {
      const existing = currentCart.find((item) => item.id === product.id);

      if (existing) {
        return currentCart.map((item) =>
          item.id === product.id
            ? { ...item, quantity: Math.min(item.quantity + quantity, product.stock) }
            : item,
        );
      }

      return [
        ...currentCart,
        {
          id: product.id,
          quantity,
        },
      ];
    });
    setIsCartOpen(true);
  };

  const updateQuantity = (productId, quantity) => {
    if (quantity <= 0) {
      removeFromCart(productId);
      return;
    }

    setCart((currentCart) =>
      currentCart.map((item) => (item.id === productId ? { ...item, quantity } : item)),
    );
  };

  const removeFromCart = (productId) => {
    setCart((currentCart) => currentCart.filter((item) => item.id !== productId));
  };

  const clearCart = () => setCart([]);

  const setFilter = (key, value) => {
    setFilters((current) => ({
      ...current,
      [key]: value,
    }));
  };

  const resetFilters = () => setFilters(initialFilters);

  const cartItems = cart
    .map((item) => {
      const product = products.find((entry) => entry.id === item.id);

      if (!product) {
        return null;
      }

      return {
        ...product,
        quantity: item.quantity,
        lineTotal: product.price * item.quantity,
      };
    })
    .filter(Boolean);

  const cartCount = cartItems.reduce((total, item) => total + item.quantity, 0);
  const cartSubtotal = cartItems.reduce((total, item) => total + item.lineTotal, 0);

  return (
    <StoreContext.Provider
      value={{
        products,
        filters,
        setFilter,
        resetFilters,
        cartItems,
        cartCount,
        cartSubtotal,
        addToCart,
        updateQuantity,
        removeFromCart,
        clearCart,
        isCartOpen,
        setIsCartOpen,
      }}
    >
      {children}
    </StoreContext.Provider>
  );
}

export function useStore() {
  return useContext(StoreContext);
}
