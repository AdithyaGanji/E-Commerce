import ProductCard from '../product-card/ProductCard'
import './SearchQuery.css'

export default function SearchQuery({ products = [], searchQuery = '' }) {
  return (
    <section className="search-query-section">
      <div className="search-query-heading">
        <p className="search-query-eyebrow">Search Results</p>
        <div className="search-query-header-row">
          <h1 className="search-query-title">
            Results for <span>&ldquo;{searchQuery}&rdquo;</span>
          </h1>
          <span className="search-query-count">
            {products.length} {products.length === 1 ? 'product' : 'products'} found
          </span>
        </div>
      </div>

      {products.length === 0 ? (
        <div className="search-query-empty">
          <p>No products found matching &ldquo;{searchQuery}&rdquo;</p>
        </div>
      ) : (
        <div className="search-query-grid">
          {products.map((product) => (
            <ProductCard key={product.id} product={product} />
          ))}
        </div>
      )}
    </section>
  )
}
