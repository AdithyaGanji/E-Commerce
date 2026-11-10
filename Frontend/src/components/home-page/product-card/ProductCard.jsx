import { useState, useContext } from 'react'
import { CartServiceContext } from '../../../context/services/cart-service/CartServiceContext'
import toast from 'react-hot-toast'
import './ProductCard.css'

export default function ProductCard({ product }) {
  const cartService = useContext(CartServiceContext)
  const [isAddingToCart, setIsAddingToCart] = useState(false)

  async function addProductToCart(productId) {
    try {
      setIsAddingToCart(true)

      await cartService.addItem(productId, 1)

      toast.success('Product added to cart!')
    } catch (error) {
      console.log('Error adding product to cart:', error.response?.data || error)
      toast.error('Failed to add product to cart. Please try again.')
    } finally {
      setIsAddingToCart(false)
    }
  }

  return (
    <article className="product-card">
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
          disabled={product.stockQuantity === 0 || isAddingToCart}
        >
          {isAddingToCart ? (
            <span className="add-to-cart-spinner" aria-label="Adding to cart" />
          ) : (
            'Add to cart'
          )}
        </button>
      </div>
    </article>
  )
}

