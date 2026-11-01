import { useEffect, useState } from 'react'
import { api } from '../../../lib/axios'
import ProductRow from '../product-row/ProductRow'
import LoadingState from '../../loading-state/LoadingState'
import './ProductsSection.css'

export default function ProductsSection() {
  const [isFetching, setIsFetching] = useState(true)

  const [products, setProducts] = useState([])
  const [categories, setCategories] = useState([])

  const [categoryFilter, setCategoryFilter] = useState('')

  useEffect(() => {
    async function fetchProducts() {
      try {
        setIsFetching(true)

        const [productsResponse, categoriesResponse] = await Promise.all([
          api.get('/products/homepage'),
          api.get('/categories'),
        ])

        setProducts(productsResponse.data)
        setCategories(categoriesResponse.data)
      } catch (error) {
        console.log('Error fetching products:', error)
      } finally {
        setIsFetching(false)
      }
    }

    fetchProducts()
  }, [])

  const groupedProducts = categories.map((category) => ({
    ...category,
    products: products.filter(
      (product) => product.categoryId === category.id
    ),
  }))

  const filteredCategories = groupedProducts.filter((category) => {
    if (!categoryFilter)
      return true

    return category.name === categoryFilter
  })
  
  const filteredProductsLength = filteredCategories.reduce(
    (total, category) => total + category.products.length,
    0
  )

  return (
    <section className="products-section">
      {isFetching ? (
        <LoadingState />
      ) : (
        <div>
          <div className="products-section-heading">
            <p className="products-eyebrow">Featured collection</p>
            <div className="products-section-actions">
              <div className="category-select-wrapper">
                <select 
                  id="category-filter"
                  onChange={(e) => setCategoryFilter(e.target.value)}
                >
                  <option value="">All categories</option>
                  {categories.map((category) => (
                    <option value={category.name} key={category.id}>
                      {category.name}
                    </option>
                  ))}
                </select>
              </div>
              <span className="products-count">{filteredProductsLength} products</span>
            </div>
          </div>

          <div className="products-rows">
            {filteredCategories.map((category) => (
              <section className="category-section" key={category.id}>
                <h2 className="category-title">{category.name}</h2>
                <ProductRow products={category.products} />
              </section>
            ))}
          </div>
        </div>
      )}
    </section>
  )
}
