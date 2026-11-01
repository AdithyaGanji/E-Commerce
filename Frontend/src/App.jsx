import './App.css'
import {BrowserRouter as Router, Routes, Route} from 'react-router-dom'
import { Toaster } from 'react-hot-toast'
import HomePage from './components/home-page/HomePage'
import LoginPage from './components/login-page/LoginPage'
import SignupPage from './components/signup-page/SignupPage'
import CartPage from './components/cart-page/CartPage'
import OrdersPage from './components/orders-page/OrdersPage'
import PrivateRoute from './routes/PrivateRoute'
import PublicRoute from './routes/PublicRoute'

function App() {
  return (
    <>
      <Router>
        <Routes>
          {/* Public pages */}
          <Route 
            path="/login"
            element={
              <PublicRoute>
                <LoginPage /> 
              </PublicRoute>
            }
          />
          <Route 
            path="/register"
            element={
              <PublicRoute>
                <SignupPage />
              </PublicRoute>
            }
          />

          {/* Private pages */}
          <Route 
            path="/"
            element={
              <PrivateRoute>
                <HomePage />
              </PrivateRoute>
            }
          />

          <Route 
            path="/cart"
            element={
              <PrivateRoute>
                <CartPage />
              </PrivateRoute>
            }
          />

          <Route 
            path="/orders"
            element={
              <PrivateRoute>
                <OrdersPage />
              </PrivateRoute>
            }
          />
        </Routes>
      </Router>
    
      <Toaster
        position="top-center"
        reverseOrder={false}
        toastOptions={{
          style: {
            fontSize: '1.45rem',
            fontWeight: '450',
            padding: '1.2rem 2.4rem',
            borderRadius: '12px',
            maxWidth: '48rem',
            boxShadow: '0 10px 30px rgba(0, 0, 0, 0.08)',
            border: '1px solid #f1f5f9',
          }
        }}
      />
    </>
  )
}

export default App
