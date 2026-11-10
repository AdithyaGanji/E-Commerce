import ProductCard from '../product-card/ProductCard'
import './ProductRow.css'

export default function ProductRow({ products }) {
  return (
    <div className="product-row">
      {products.map((product) => (
        <ProductCard key={product.id} product={product} />
      ))}
    </div>
  )
}
