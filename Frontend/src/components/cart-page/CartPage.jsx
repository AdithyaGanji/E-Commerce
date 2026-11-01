import { useState, useEffect, useContext } from 'react'
import { api } from '../../lib/axios'
import { executeApiCall } from '../../lib/utils/APICallHandler'
import { UserContext } from '../../context/UserContext'
import LoadingState from '../loading-state/LoadingState'
import Navbar from '../navbar/Navbar'
import CartItem from './CartItem/CartItem'
import Checkout from './Checkout/Checkout'
import './CartPage.css'

export default function CartPage() {
  const { user } = useContext(UserContext)

  const [cart, setCart] = useState({ items: [] })

  const [isFetching, setIsFetching] = useState(true)
  const [isCheckingOut, setIsCheckingOut] = useState(false)

  async function fetchCart() {
    try {
      setIsFetching(true)

      const response = await executeApiCall(() =>
        api.get('cart')
      )
      
      setCart(response.data)        
    } catch (error) {
      console.log('Error fetching cart:', error.response?.data)
    } finally {
      setIsFetching(false)
    }
  }

  useEffect(() => {
    setCart({ items: [] })
    fetchCart()
  }, [user?.id])

  const cartItems = cart.items || []
  const totalQuantity = cartItems.reduce(
    (total, item) => total + item.quantity,
    0
  )

  const allowCheckout = (
    cartItems.filter(item => item.quantity > item.product.stockQuantity).length === 0
  )

  return (
    <main className="cart-page container">
      <Navbar />
      {isFetching ? (
        <LoadingState message="Loading cart..." />
      ) : (
        <section className="cart-content">
          <div className="cart-heading">
            <div>
              <p className="cart-eyebrow">Your shopping bag</p>
            </div>
            <span className="cart-count">
              {cartItems.length} {cartItems.length === 1 ? 'item' : 'items'}
            </span>
          </div>

          {cartItems.length === 0 ? (
            <div className="empty-cart">
              <h2>Your cart is empty</h2>
              <p>Add products to your cart and they will appear here.</p>
            </div>
          ) : (
            <div className="cart-layout">
              <div className="cart-items">
                {cartItems.map((item) => (
                  <CartItem
                    key={item.id} 
                    item={item} 
                    setCart={setCart}
                    isCheckingOut={isCheckingOut}
                  />
                ))}
              </div>

              <Checkout
                itemCount={totalQuantity}
                totalPrice={cart.totalPrice}
                isCheckingOut={isCheckingOut}
                setIsCheckingOut={setIsCheckingOut}
                allowCheckout={allowCheckout}
              />
            </div>
          )}
        </section>
      )}
    </main>
  )
}
