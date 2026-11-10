import { OrderServiceContext } from './OrderServiceContext'
import { orderService } from '../../../services/orderService'

export function OrderServiceProvider({ children }) {
  return (
    <OrderServiceContext.Provider value={orderService}>
      {children}
    </OrderServiceContext.Provider>
  )
}

