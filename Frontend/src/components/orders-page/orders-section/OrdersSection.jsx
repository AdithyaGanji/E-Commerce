import { useEffect, useState, useContext } from 'react'
import { api } from '../../../lib/axios'
import { executeApiCall } from '../../../lib/utils/APICallHandler'
import { UserContext } from '../../../context/UserContext'
import LoadingState from '../../loading-state/LoadingState'
import Order from '../order/Order'
import './OrdersSection.css'

export default function OrdersSection() {
  const { user } = useContext(UserContext)

  const [orders, setOrders] = useState([])
  const [isFetching, setIsFetching] = useState(true)

  async function fetchOrders() {
      try {
        setIsFetching(true)
        
        const response = await executeApiCall(() => 
          api.get('orders')
        )

        response.data = response.data.sort(
          (a, b) => new Date(b.orderDate) - new Date(a.orderDate)
        )

        setOrders(response.data)
      } catch (error) {
        console.log('Error fetching orders:', error.response?.data)
      } finally {
        setIsFetching(false)
      }
    }

  useEffect(() => {
    setOrders([])
    fetchOrders()
  }, [user?.id])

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
