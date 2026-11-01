import { useState } from 'react'
import { api } from '../../../lib/axios'
import { executeApiCall } from '../../../lib/utils/APICallHandler'
import deleteIcon from '../../../assets/delete.svg'
import './CartItem.css'

export default function CartItem({ item, setCart, isCheckingOut }) {
  const [isRemovingItem, setIsRemovingItem] = useState(false)

  const [quantity, setQuantity] = useState(item.quantity)
  const {product} = item

  async function handleIncrementQuantity() {
    try {
      const cartResponse = await executeApiCall(() => 
        api.put(`cart/items/${item.id}`, {
          quantity: quantity + 1
        })
      )

      setCart(cartResponse.data)
      setQuantity(prevQuantity => prevQuantity + 1)
    } catch (error) {
      console.log('Error updating cart item quantity:', error.response?.data)
    }
  }

  async function handleDecrementQuantity() {
    try {
      const cartResponse = await executeApiCall(() => 
        api.put(`cart/items/${item.id}`, {
          quantity: quantity - 1
        })
      )

      setCart(cartResponse.data)
      setQuantity(prevQuantity => prevQuantity -1)
    } catch (error) {
      console.log('Error updating cart item quantity:', error.response?.data)
    }
  }

  async function handleRemoveItem() {
    try {
      setIsRemovingItem(true)

      const cartResponse = await executeApiCall(() => 
        api.delete(`cart/items/${item.id}`)
      )
      
      setCart(cartResponse.data)
    } catch (error) {
      console.log('Error deleting cart item:', error.response?.data)
    } finally {
      setIsRemovingItem(false)
    }
  }

  return (
    <article 
      className={
        (isRemovingItem ? 'cart-item is-removing' : 'cart-item')
        +
        (isCheckingOut ? ' is-checking-out' : '')
      }
    >
      <div className="cart-item-image-container">
        <div className="cart-item-image">
          {product.imageURL ? (
            <img
              src={product.imageURL}
              alt={product.name}
            />
          ) : (
            product.name?.charAt(0)
          )}
        </div>
      </div>
      <div className="cart-item-details">
        <h2>{product.name}</h2>
        <p>${product.price.toFixed(2)}</p>
      </div>
      <div className="cart-item-quantity">
        <span>Quantity</span>
        <div className="quantity-control">
          <button 
            type="button"
            aria-label="Decrease quantity"
            onClick={handleDecrementQuantity}
            disabled={quantity <= 1}
          >
            −
          </button>
          <strong>{quantity}</strong>
          <button 
            type="button"
            aria-label="Increase quantity"
            onClick={handleIncrementQuantity}
            disabled={quantity >= product.stockQuantity}
          >
            +
          </button>
        </div>
        {quantity > product.stockQuantity && (
          <p className="stock-warning">
            Out of stock, reduce the quantity or remove the item.
          </p>
        )}
      </div>
      <strong className="cart-item-total">
        ${item.itemTotal.toFixed(2)}
      </strong>
      <button
        type="button"
        className="remove-item-button"
        onClick={handleRemoveItem}
        disabled={isRemovingItem}
        aria-label={`Remove ${product.name} from cart`}
      >
        {isRemovingItem ? (
          <span className="remove-item-spinner" aria-label="Removing item" />
        ) : (
          <img src={deleteIcon} alt="" />
        )}
      </button>
    </article>
  )
}
