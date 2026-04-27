import { useState } from "react";

export function ProductGallery({ gallery, name }) {
  const [activeImage, setActiveImage] = useState(gallery[0]);

  return (
    <div className="gallery">
      <div className="gallery__hero">
        <img src={activeImage} alt={name} loading="lazy" />
      </div>
      <div className="gallery__thumbs">
        {gallery.map((image, index) => (
          <button
            type="button"
            key={image}
            className={image === activeImage ? "is-active" : ""}
            onClick={() => setActiveImage(image)}
            aria-label={`Ver imagen ${index + 1} de ${name}`}
          >
            <img src={image} alt={`${name} vista ${index + 1}`} loading="lazy" />
          </button>
        ))}
      </div>
    </div>
  );
}
