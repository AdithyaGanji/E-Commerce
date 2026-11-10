import Navbar from '../navbar/Navbar'
import ProductsSection from './products-section/ProductsSection'
import { ProductServiceProvider } from '../../context/services/product-service/ProductServiceProvider'
import { CartServiceProvider } from '../../context/services/cart-service/CartServiceProvider'
import './HomePage.css'

export default function HomePage() {
  return (
    <main className="home-page container">
      <Navbar />
      <ProductServiceProvider>
        <CartServiceProvider>
          <ProductsSection />
        </CartServiceProvider>
      </ProductServiceProvider>
    </main>
  )
}
