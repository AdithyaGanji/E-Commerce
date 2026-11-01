  import './Navbar.css'
  import { useNavigate } from 'react-router-dom'
  import { toast } from 'react-hot-toast'
  import { api } from '../../lib/axios'
  import { executeApiCall } from '../../lib/utils/APICallHandler'
  import cartIcon from '../../assets/cart.svg'
  import ordersIcon from '../../assets/orders.svg'
  import logoutIcon from '../../assets/logout.svg'

  export default function Navbar() {
    const navigate = useNavigate();

    async function handleLogout() {
      const refreshToken = localStorage.getItem('refreshToken') || '';

      // Clear JWT and refresh token from localStorage
      if (localStorage.getItem('jwt')) {
        localStorage.removeItem('jwt')
      }
      if (localStorage.getItem('refreshToken')) {
        localStorage.removeItem('refreshToken')
      }

      toast.success('Logout successful!')
      navigate('/login', { replace: true })

      // Make an API call to invalidate the refresh token on the server
      try {
        await executeApiCall(() => 
          api.post('auth/logout', {
            refreshToken
          })
        )
      } catch (error) {
        console.log('Error invalidating refresh token:', error);
      }
    }

    return (
      <nav className="navbar" aria-label="Main navigation">
        <a className="navbar-logo" href="/">MyStore</a>

        <div className="navbar-actions">
          <button
            type="button"
            className="navbar-action"
            aria-label="View cart"
            onClick={() => navigate('/cart')}
          >
            <img src={cartIcon} alt="" className="navbar-action-icon" />
            <span>Cart</span>
          </button>
          <button
            type="button"
            className="navbar-action"
            aria-label="View orders"
            onClick={() => navigate('/orders')}
          >
            <img src={ordersIcon} alt="" className="navbar-action-icon" />
            <span>Orders</span>
          </button>
          <button
            type="button"
            className="navbar-action"
            aria-label="Log out"
            onClick={handleLogout}
          >
            <img src={logoutIcon} alt="" className="navbar-action-icon" />
            <span>Logout</span>
          </button>
        </div>
      </nav>
    )
  }
