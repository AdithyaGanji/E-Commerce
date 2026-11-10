import './CartPage.css'
import { CartServiceProvider } from '../../context/services/cart-service/CartServiceProvider'
import { OrderServiceProvider } from '../../context/services/order-service/OrderServiceProvider'
import Navbar from '../navbar/Navbar'
import CartSection from './cart-section/CartSection'

export default function CartPage() {
  return (
    <>
      <Navbar />
      <CartServiceProvider>
        <OrderServiceProvider>
          <CartSection />
        </OrderServiceProvider>
      </CartServiceProvider>
    </>
  )
}
