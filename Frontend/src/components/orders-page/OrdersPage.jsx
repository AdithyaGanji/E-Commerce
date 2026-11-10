import Navbar from '../navbar/Navbar'
import OrdersSection from './orders-section/OrdersSection'
import { OrderServiceProvider } from '../../context/services/order-service/OrderServiceProvider'
import './OrdersPage.css'

export default function OrdersPage() {
  return (
    <main className="orders-page container">
      <Navbar />
      <OrderServiceProvider>
        <OrdersSection />
      </OrderServiceProvider>
    </main>
  )
}
