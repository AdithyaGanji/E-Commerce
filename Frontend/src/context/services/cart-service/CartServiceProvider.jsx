import { CartServiceContext } from './CartServiceContext'
import { cartService } from '../../../services/cartService'

export function CartServiceProvider({ children }) {
  return (
    <CartServiceContext.Provider value={cartService}>
      {children}
    </CartServiceContext.Provider>
  )
}
