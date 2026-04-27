const formatPrice = (value) =>
  new Intl.NumberFormat("es-CO", {
    style: "currency",
    currency: "USD",
    maximumFractionDigits: 0,
  }).format(value);

const buildImage = (name, accent) => {
  const svg = `
    <svg xmlns="http://localhost:5169" viewBox="0 0 800 1000">
      <defs>
        <linearGradient id="bg" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="#14181f"/>
          <stop offset="100%" stop-color="#07090d"/>
        </linearGradient>
        <linearGradient id="dial" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="${accent}"/>
          <stop offset="100%" stop-color="#f7e7c1"/>
        </linearGradient>
      </defs>
      <rect width="800" height="1000" fill="url(#bg)"/>
      <rect x="315" y="70" width="170" height="860" rx="82" fill="#11151c"/>
      <rect x="336" y="92" width="128" height="816" rx="62" fill="#262d37"/>
      <circle cx="400" cy="500" r="205" fill="#d6c08d"/>
      <circle cx="400" cy="500" r="188" fill="#11151c"/>
      <circle cx="400" cy="500" r="160" fill="url(#dial)"/>
      <circle cx="400" cy="500" r="18" fill="#11151c"/>
      <rect x="394" y="378" width="12" height="132" rx="6" fill="#11151c"/>
      <rect x="400" y="496" width="110" height="10" rx="5" transform="rotate(24 400 500)" fill="#11151c"/>
      <rect x="396" y="498" width="70" height="6" rx="3" transform="rotate(114 400 500)" fill="#f3ead7"/>
      <text x="50%" y="860" dominant-baseline="middle" text-anchor="middle" fill="#f3ead7" font-size="42" font-family="Georgia, serif" letter-spacing="4">
        ${name}
      </text>
    </svg>
  `;

  return `data:image/svg+xml;charset=UTF-8,${encodeURIComponent(svg)}`;
};

export const products = [
  {
    id: "aurelius-noir-tourbillon",
    name: "Aurelius Noir Tourbillon",
    brand: "Aurelius",
    type: "Dress Watch",
    price: 18400,
    featured: true,
    badge: "Edicion Atelier",
    rating: 4.9,
    reviewCount: 124,
    stock: 3,
    popularity: 99,
    description:
      "Una pieza de presencia serena, caja pulida en negro profundo y esfera abierta que equilibra precision mecanica con elegancia ceremonial.",
    details: [
      "Caja de titanio DLC de 41 mm",
      "Cristal de zafiro antirreflejo",
      "Reserva de marcha de 72 horas",
      "Correa de aligator italiano intercambiable",
    ],
    image: buildImage("Aurelius", "#ab8c4d"),
    gallery: [
      buildImage("Aurelius", "#ab8c4d"),
      buildImage("Tourbillon", "#8a6a2f"),
      buildImage("Atelier", "#d9bf80"),
    ],
  },
  {
    id: "meridian-chronograph-s",
    name: "Meridian Chronograph S",
    brand: "Meridian",
    type: "Chronograph",
    price: 12600,
    featured: true,
    badge: "Bestseller",
    rating: 4.8,
    reviewCount: 201,
    stock: 8,
    popularity: 94,
    description:
      "Cronografo deportivo de lujo con arquitectura sobria, subesferas balanceadas y una lectura instantanea pensada para el coleccionista urbano.",
    details: [
      "Movimiento automatico suizo",
      "Caja de acero 904L de 42 mm",
      "Hermeticidad de 100 m",
      "Bisel ceramico y pulsadores satinados",
    ],
    image: buildImage("Meridian", "#8fa6b0"),
    gallery: [
      buildImage("Meridian", "#8fa6b0"),
      buildImage("Chronograph", "#61747d"),
      buildImage("Series S", "#bcced4"),
    ],
  },
  {
    id: "celestium-diver-x",
    name: "Celestium Diver X",
    brand: "Celestium",
    type: "Diver",
    price: 9800,
    featured: false,
    badge: "Nuevo",
    rating: 4.7,
    reviewCount: 89,
    stock: 11,
    popularity: 87,
    description:
      "Inspirado en expediciones oceanicas privadas, combina robustez tecnica con una esfera luminiscente de estetica refinada.",
    details: [
      "Bisel unidireccional de ceramica",
      "Hermeticidad profesional 300 m",
      "Indices Super-LumiNova",
      "Brazalete microajustable",
    ],
    image: buildImage("Celestium", "#4d6b86"),
    gallery: [
      buildImage("Celestium", "#4d6b86"),
      buildImage("Diver X", "#385064"),
      buildImage("Ocean", "#7ea8c7"),
    ],
  },
  {
    id: "monarch-skeleton-one",
    name: "Monarch Skeleton One",
    brand: "Monarch",
    type: "Skeleton",
    price: 21400,
    featured: true,
    badge: "Coleccionista",
    rating: 5.0,
    reviewCount: 63,
    stock: 2,
    popularity: 96,
    description:
      "Una declaracion escultorica con puentes visibles, acabados cepillados a mano y un lenguaje contemporaneo de alta relojeria.",
    details: [
      "Arquitectura skeleton multicapa",
      "Caja en oro rosa 18k",
      "Movimiento calibre M-01",
      "Edicion numerada limitada",
    ],
    image: buildImage("Monarch", "#b37b66"),
    gallery: [
      buildImage("Monarch", "#b37b66"),
      buildImage("Skeleton", "#8f5f4d"),
      buildImage("Limited", "#e1a98d"),
    ],
  },
  {
    id: "valen-orbit-gmt",
    name: "Valen Orbit GMT",
    brand: "Valen",
    type: "GMT",
    price: 13800,
    featured: false,
    badge: "Viaje",
    rating: 4.6,
    reviewCount: 151,
    stock: 6,
    popularity: 85,
    description:
      "Pensado para directivos y viajeros frecuentes, ofrece doble huso horario con una composicion limpia y sofisticada.",
    details: [
      "Complicacion GMT independiente",
      "Caja de 40 mm en acero pulido",
      "Rotor esqueletado visible",
      "Correa de piel saffiano",
    ],
    image: buildImage("Valen", "#7f8666"),
    gallery: [
      buildImage("Valen", "#7f8666"),
      buildImage("Orbit", "#646a4e"),
      buildImage("GMT", "#b4bb8b"),
    ],
  },
  {
    id: "solstice-heritage-moon",
    name: "Solstice Heritage Moon",
    brand: "Solstice",
    type: "Moonphase",
    price: 16750,
    featured: false,
    badge: "Heritage",
    rating: 4.8,
    reviewCount: 118,
    stock: 4,
    popularity: 91,
    description:
      "Esfera sectorial y fase lunar en un diseno inspirado en observatorios clasicos, acabado con una sensibilidad museistica.",
    details: [
      "Indicacion fase lunar",
      "Caja delgada de 39 mm",
      "Numerales aplicados y minuteria ferrocarril",
      "Hebilla desplegable firmada",
    ],
    image: buildImage("Solstice", "#6e7788"),
    gallery: [
      buildImage("Solstice", "#6e7788"),
      buildImage("Moon", "#555d6b"),
      buildImage("Heritage", "#afb7c7"),
    ],
  },
];

export const brands = [...new Set(products.map((product) => product.brand))];
export const types = [...new Set(products.map((product) => product.type))];

export const formatCurrency = formatPrice;
