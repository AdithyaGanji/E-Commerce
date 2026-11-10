import { ProductServiceContext } from './ProductServiceContext'
import { productService } from '../../../services/productService'

export function ProductServiceProvider({ children }) {
  return (
    <ProductServiceContext.Provider value={productService}>
      {children}
    </ProductServiceContext.Provider>
  )
}
