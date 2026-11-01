import Navbar from '../navbar/Navbar'
import ProductsSection from './products-section/ProductsSection'
import './HomePage.css'

export default function HomePage() {
  return (
    <main className="home-page container">
      <Navbar />
      <ProductsSection />
    </main>
  )
}
