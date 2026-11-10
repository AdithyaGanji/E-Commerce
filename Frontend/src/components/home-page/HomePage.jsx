import { useState, useEffect } from 'react'
import Navbar from '../navbar/Navbar'
import ProductsSection from './products-section/ProductsSection'
import SearchQuery from './search-query/SearchQuery'
import LoadingState from '../loading-state/LoadingState'
import { productService } from '../../services/productService'
import { ProductServiceProvider } from '../../context/services/product-service/ProductServiceProvider'
import { CartServiceProvider } from '../../context/services/cart-service/CartServiceProvider'
import searchIcon from '../../assets/search.svg'
import './HomePage.css'

export default function HomePage() {
  const [products, setProducts] = useState([])
  const [categories, setCategories] = useState([])
  const [isFetching, setIsFetching] = useState(true)
  const [searchQuery, setSearchQuery] = useState('')

  useEffect(() => {
    async function fetchProducts() {
      try {
        setIsFetching(true)
        const
          { products: productsData, categories: categoriesData }
            = await productService.getHomePageData()

        setProducts(productsData || [])
        setCategories(categoriesData || [])
      } catch (error) {
        console.log('Error fetching products:', error)
      } finally {
        setIsFetching(false)
      }
    }

    fetchProducts()
  }, [])

  const filteredProducts = products.filter((product) => {
    const name = (product.name).toLowerCase()
    return name.includes(searchQuery.trim().toLowerCase())
  })

  return (
    <main className="home-page container">
      <Navbar />

      <div className="home-search-container">
        <div className="home-search-bar">
          <img
            src={searchIcon}
            alt=""
            className="home-search-icon"
            aria-hidden="true"
          />
          <input
            type="text"
            className="home-search-input"
            placeholder="Search products by name..."
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
          />
          {searchQuery && (
            <button
              type="button"
              className="home-search-clear"
              onClick={() => setSearchQuery('')}
              aria-label="Clear search"
            >
              &times;
            </button>
          )}
        </div>
      </div>

      <ProductServiceProvider>
        <CartServiceProvider>
          {isFetching ? (
            <LoadingState />
          ) : searchQuery.trim().length > 0 ? (
            <SearchQuery
              products={filteredProducts}
              searchQuery={searchQuery}
            />
          ) : (
            <ProductsSection
              products={products}
              categories={categories}
            />
          )}
        </CartServiceProvider>
      </ProductServiceProvider>
    </main>
  )
}
