import { useEffect, useState, useContext } from 'react'
import { UserContext } from '../../../context/user-object/UserContext'
import { OrderServiceContext } from '../../../context/services/order-service/OrderServiceContext'
import LoadingState from '../../loading-state/LoadingState'
import Order from '../order/Order'
import './OrdersSection.css'

export default function OrdersSection() {
  const { user } = useContext(UserContext)
  const orderService = useContext(OrderServiceContext)

  const [orders, setOrders] = useState([])
  const [isFetching, setIsFetching] = useState(true)

  useEffect(() => {
    async function fetchOrders() {
      try {
        setIsFetching(true)

        const ordersData = await orderService.getOrders()
        setOrders(ordersData)
      } catch (error) {
        console.log('Error fetching orders:', error.response?.data || error)
      } finally {
        setIsFetching(false)
      }
    }

    fetchOrders()
  }, [user?.id, orderService])

  return isFetching ? (
    <LoadingState message="Loading orders..." />
  ) : (
    <section className="orders-content">
      <div className="orders-heading">
        <div>
          <p className="orders-eyebrow">Purchase history</p>
        </div>
        <span className="orders-count">
          {orders.length} {orders.length === 1 ? 'order' : 'orders'}
        </span>
      </div>

      {orders.length === 0 ? (
        <div className="empty-orders">
          <h2>No orders yet</h2>
          <p>Your completed purchases will appear here.</p>
        </div>
      ) : (
        <div className="orders-list">
          {orders.map((order) => (
            <Order order={order} key={order.id} />
          ))}
        </div>
      )}
    </section>
  )
}
