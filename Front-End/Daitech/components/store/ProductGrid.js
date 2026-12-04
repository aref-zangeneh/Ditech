'use client'

import ProductCard from "./ProductCard.js";

const ProductGrid = ({ products }) => (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
        {products.map((product) => (
            <ProductCard key={product.id} {...product} />
        ))}
    </div>
);

export default ProductGrid;
