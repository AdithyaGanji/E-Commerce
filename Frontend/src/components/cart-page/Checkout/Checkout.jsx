import { useState, useContext } from 'react'
import { useNavigate } from 'react-router-dom'
import { OrderServiceContext } from '../../../context/services/order-service/OrderServiceContext'
import './Checkout.css'
import toast from 'react-hot-toast'

export default function Checkout(
  { itemCount, totalPrice, isCheckingOut, setIsCheckingOut, allowCheckout }
) {
  const navigate = useNavigate()
  const orderService = useContext(OrderServiceContext)

  const [shippingAddress, setShippingAddress] = useState('')
  const [paymentMethod, setPaymentMethod] = useState('')

  const paymentMethodMappings = {
    'credit-card': 1,
    'debit-card': 2,
    'netbanking': 3,
    'cash-on-delivery': 4,
  }

  async function handleCheckout() {
    try {
      setIsCheckingOut(true)

      const requestBody = {
        shippingAddress,
        paymentMethodId: paymentMethodMappings[paymentMethod],
      }

      await orderService.createOrder(requestBody)

      navigate('/orders')

      toast.success('Checkout successful! Your order has been placed.')
    } catch (error) {
      console.log('Error during checkout:', error.response?.data || error)
    } finally {
      setIsCheckingOut(false)
    }
  }

  return (
    <aside className="cart-summary">
      <h2>Order Summary</h2>
      <form
        className="checkout-form"
        onSubmit={(event) => {
          event.preventDefault()
          handleCheckout()
        }
        }
      >
        <label htmlFor="shipping-address">Shipping address</label>
        <textarea
          id="shipping-address"
          name="shippingAddress"
          placeholder="Enter your shipping address"
          rows="3"
          disabled={isCheckingOut}
          value={shippingAddress}
          onChange={(e) => setShippingAddress(e.target.value)}
        />

        <label htmlFor="payment-method">Payment method</label>
        <div className="select-wrapper">
          <select
            id="payment-method"
            name="paymentMethod"
            disabled={isCheckingOut}
            value={paymentMethod}
            onChange={(e) => setPaymentMethod(e.target.value)}
          >
            <option value="" disabled>
              Select a payment method
            </option>
            <option value="credit-card">Credit Card</option>
            <option value="debit-card">Debit Card</option>
            <option value="netbanking">Netbanking</option>
            <option value="cash-on-delivery">Cash on Delivery</option>
          </select>
        </div>

        <div className="summary-row summary-first items-div">
          <span>Items</span>
          <span>{itemCount}</span>
        </div>
        <div className="summary-row summary-total">
          <span>Total</span>
          <span>${totalPrice.toFixed(2)}</span>
        </div>
        <button
          type="submit"
          className="checkout-button"
          disabled={
            isCheckingOut ||
            !shippingAddress.trim() || !paymentMethod ||
            !allowCheckout
          }
        >
          {isCheckingOut ? (
            <span className="checkout-spinner" aria-label="Checking out" />
          ) : (
            'Checkout'
          )}
        </button>
      </form>
    </aside>
  )
}
