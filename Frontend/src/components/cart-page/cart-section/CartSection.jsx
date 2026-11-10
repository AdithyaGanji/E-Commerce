import { useState, useEffect, useContext } from 'react'
import { UserContext } from '../../../context/user-object/UserContext'
import { CartServiceContext } from '../../../context/services/cart-service/CartServiceContext'
import LoadingState from '../../loading-state/LoadingState'
import CartItem from '../cart-item/CartItem'
import Checkout from '../checkout/Checkout'
import './CartSection.css'

export default function CartPage() {
  const { user } = useContext(UserContext)
  const cartService = useContext(CartServiceContext)

  const [cart, setCart] = useState({ items: [] })

  const [isFetching, setIsFetching] = useState(true)
  const [isCheckingOut, setIsCheckingOut] = useState(false)

  useEffect(() => {
    async function fetchCart() {
      try {
        setIsFetching(true)

        const cartData = await cartService.getCart()
        setCart(cartData)
      } catch (error) {
        console.log('Error fetching cart:', error.response?.data || error)
      } finally {
        setIsFetching(false)
      }
    }

    fetchCart()
  }, [user?.id, cartService])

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