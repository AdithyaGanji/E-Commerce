import { useState } from 'react'
import { api } from '../../../lib/axios'
import { executeApiCall } from '../../../lib/utils/APICallHandler'
import toast from 'react-hot-toast'
import './ProductRow.css'

export default function ProductRow({ products }) {
  const [addingToCart, setAddingToCart] = useState(null)

  async function addProductToCart(productId) {
    try {
      setAddingToCart(productId)

      await executeApiCall(() => 
        api.post('cart/items', {
          productId,
          quantity: 1
        })
      )
      
      toast.success('Product added to cart!')
    } catch (error) {
      console.log('Error adding product to cart:', error.response?.data)
      toast.error('Failed to add product to cart. Please try again.')
    } finally {
      setAddingToCart(null)
    }
  }

  return (
    <div className="product-row">
      {products.map((product) => (
        <article className="product-card" key={product.id}>
          <div className="product-image-wrapper">
            <img
              src={product.imageURL || product.image}
              alt={product.name || product.title}
              className="product-image"
            />
            {product.stockQuantity === 0 && (
              <div className="out-of-stock-layer">Out of stock</div>
            )}
          </div>
          <div className="product-card-content">
            <h2>{product.name || product.title}</h2>
            <p className="product-price">${product.price}</p>
            <button
              type="button"
              className="add-to-cart-button"
              onClick={() => addProductToCart(product.id)}
              disabled={product.stockQuantity === 0 || addingToCart}
            >
              {addingToCart === product.id ? (
                <span className="add-to-cart-spinner" aria-label="Adding to cart" />
              ) : (
                'Add to cart'
              )}
            </button>
          </div>
        </article>
      ))}
    </div>
  )
}
