import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import toast from 'react-hot-toast'
import { api } from '../../lib/axios'
import './SignupPage.css'
import userIcon from '../../assets/user.svg'
import mailIcon from '../../assets/mail.svg'
import lockIcon from '../../assets/lock.svg'
import eyeIcon from '../../assets/eye.svg'
import eyeOffIcon from '../../assets/eye-off.svg'

export default function SignupPage() {
  const navigate = useNavigate()

  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')

  const [showPassword, setShowPassword] = useState(false)
  const [showConfirmPassword, setShowConfirmPassword] = useState(false)

  const [isSigningUp, setIsSigningUp] = useState(false)

  async function submitForm(e) {
    if (password !== confirmPassword) {
      toast.error('Passwords do not match.')
      return
    }

    e.preventDefault()
    setIsSigningUp(true)

    try {
      const signupResponse = await api.post('auth/register', {
        name,
        email,
        password
      })

      toast.success('Signup successful. Login with your credentials.')
      console.log('Signup successful:', signupResponse.data)

      navigate('/login') // Redirect to login page after successful signup
    } catch (error) {
      console.log('Signup failed: ', error.response?.data)

      if (error.response.status === 500) {
        toast.error('Server error. Please try again later.')
      }
      else if (error.response.status === 409) {
        toast.error('Email already exists.')
      }
    } finally {
      setIsSigningUp(false)
    }
  }

  return (
    <main className="signup-page" onSubmit={(e) => submitForm(e)}>
      <div className="signup-decoration signup-decoration-top-left" />
      <div className="signup-decoration signup-decoration-top-right" />
      <div className="signup-decoration signup-decoration-bottom-left" />
      <div className="signup-decoration signup-decoration-bottom-right" />

      <section className="signup-content" aria-labelledby="signup-title">
        <header className="signup-header">
          <h1 id="signup-title">Create an Account</h1>
          <p>Join us and start shopping today</p>
        </header>

        <form className="signup-card">
          <div className="signup-fields">
            <label className="signup-label" htmlFor="name">Name</label>
            <div className="signup-input-wrapper">
              <img
                src={userIcon}
                alt=""
                className="signup-field-icon"
              />
              <input
                id="name"
                type="text"
                placeholder="Enter your name"
                value={name}
                autoComplete='off'
                onChange={(e) => setName(e.target.value)}
              />
            </div>

            <label className="signup-label" htmlFor="signup-email">Email</label>
            <div className="signup-input-wrapper">
              <img
                src={mailIcon}
                alt=""
                className="signup-field-icon"
              />
              <input
                id="signup-email"
                type="email"
                placeholder="Enter your email"
                value={email}
                autoComplete='off'
                onChange={(e) => setEmail(e.target.value)}
              />
            </div>

            <label className="signup-label" htmlFor="signup-password">Password</label>
            <div className="signup-input-wrapper">
              <img
                src={lockIcon}
                alt=""
                className="signup-field-icon"
              />
              <input
                id="signup-password"
                type={showPassword ? 'text' : 'password'}
                placeholder="Enter your password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
              />
              <button
                type="button"
                className="signup-icon-button"
                aria-label={showPassword ? 'Hide password' : 'Show password'}
                onClick={() => setShowPassword(!showPassword)}
              >
                <img
                  src={showPassword ? eyeOffIcon : eyeIcon}
                  alt=""
                  className="signup-eye-icon"
                />
              </button>
            </div>
            <label className="signup-label" htmlFor="confirm-password">Confirm Password</label>
            <div className="signup-input-wrapper">
              <img
                src={lockIcon}
                alt=""
                className="signup-field-icon"
              />
              <input
                id="confirm-password"
                type={showConfirmPassword ? 'text' : 'password'}
                placeholder="Confirm your password"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
              />
              <button
                type="button"
                className="signup-icon-button"
                aria-label={showConfirmPassword ? 'Hide password' : 'Show password'}
                onClick={() => setShowConfirmPassword(!showConfirmPassword)}
              >
                <img
                  src={showConfirmPassword ? eyeOffIcon : eyeIcon}
                  alt=""
                  className="signup-eye-icon"
                />
              </button>
            </div>
          </div>

          <button
            type="submit"
            className="signup-submit"
            disabled={
              !name.trim() || !email.trim() ||
              !password.trim() || !confirmPassword.trim() || isSigningUp
            }
          >
            {isSigningUp ? (
              <span className="signup-spinner" aria-label="Registering" />
            ) : (
              'Register'
            )}
          </button>

          <div className="signup-divider" aria-hidden="true">
            <span />
            <span>OR</span>
            <span />
          </div>

          <p className="signup-login">
            Already have an account? <a href="/login">Login</a>
          </p>
        </form>
      </section>
    </main>
  )
}
