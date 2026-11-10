import './LoginPage.css'
import { useState, useContext } from 'react'
import { useNavigate } from 'react-router-dom'
import { UserContext } from '../../context/user-object/UserContext.js'
import { api } from '../../lib/axios'
import mailIcon from '../../assets/mail.svg'
import lockIcon from '../../assets/lock.svg'
import eyeIcon from '../../assets/eye.svg'
import eyeOffIcon from '../../assets/eye-off.svg'
import toast from 'react-hot-toast'

export default function LoginPage() {
  const { setUser } = useContext(UserContext)

  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)

  const [isLoggingIn, setIsLoggingIn] = useState(false)

  async function submitForm(e) {
    e.preventDefault()
    setIsLoggingIn(true)
    
    try {
      const loginResponse = await api.post('auth/login', {
        email,
        password
      })

      setUser(loginResponse.data)

      localStorage.setItem(
        'jwt', loginResponse.data.jwt
      )
      localStorage.setItem(
        'refreshToken', loginResponse.data.refreshToken
      )

      api.defaults.headers.common['Authorization'] = `Bearer ${loginResponse.data.jwt}`
      
      toast.success('Login successful!')
      navigate('/')
    } catch (error) {
      console.log('Login failed: ', error.response?.data)

      if (error.response.status === 500) {
        toast.error('Server error. Please try again later.')
      } else {
        toast.error('Invalid email or password.')
      } 
    } finally {
      setIsLoggingIn(false)
    }
  }

  return (
    <main className="login-page">
      <div className="login-decoration login-decoration-top-left" />
      <div className="login-decoration login-decoration-top" />
      <div className="login-decoration login-decoration-left" />
      <div className="login-decoration login-decoration-bottom" />

      <section className="login-content" aria-labelledby="login-title">
        <header className="login-header">
          <h1 id="login-title">Welcome Back</h1>
          <p>Login to your account to continue</p>
        </header>

        <form className="login-card" onSubmit={(e) => submitForm(e)}>
          <div className="login-fields">
            <label className="login-label" htmlFor="email">Email</label>
            <div className="login-input-wrapper">
              <img
                src={mailIcon}
                alt=""
                className="login-field-icon"
              />
              <input
                id="email"
                type="email"
                placeholder="Enter your email"
                value={email}
                autoComplete='off'
                onChange={e => setEmail(e.target.value)}
              />
            </div>

            <label className="login-label" htmlFor="password">Password</label>
            <div className="login-input-wrapper">
              <img
                src={lockIcon}
                alt=""
                className="login-field-icon"
              />
              <input
                id="password"
                type={showPassword ? 'text' : 'password'}
                placeholder="Enter your password"
                value={password}
                onChange={e => setPassword(e.target.value)}
              />
              <button
                type="button"
                className="login-icon-button"
                aria-label={showPassword ? 'Hide password' : 'Show password'}
                onClick={() => setShowPassword(!showPassword)}
              >
                <img
                  src={showPassword ? eyeOffIcon : eyeIcon}
                  alt=""
                  className="login-eye-icon"
                />
              </button>
            </div>
          </div>

          <button 
            type="submit"
            className={`login-submit${isLoggingIn ? ' login-submit-loading' : ''}`}
            disabled={!email.trim() || !password.trim() || isLoggingIn}
          >
            {isLoggingIn ? (
              <span className="login-spinner" aria-label="Logging in" />
            ) : (
              'Login'
            )}
          </button>

          <div className="login-divider" aria-hidden="true">
            <span />
            <span>OR</span>
            <span />
          </div>

          <p className="login-register">
            Don&apos;t have an account? <a href="/register">Register</a>
          </p>
        </form>
      </section>
    </main>
  )
}
