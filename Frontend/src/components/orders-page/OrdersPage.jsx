import Navbar from '../navbar/Navbar'
import OrdersSection from './orders-section/OrdersSection'
import './OrdersPage.css'

export default function OrdersPage() {
  return (
    <main className="orders-page container">
      <Navbar />
      <OrdersSection />
    </main>
  )
}
