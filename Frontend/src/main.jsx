import { createRoot } from 'react-dom/client'
import { UserProvider } from './context/user-object/UserProvider.jsx'
import './index.css'
import App from './App.jsx'

createRoot(document.getElementById('root')).render(
  <UserProvider>
    <App />
  </UserProvider>
)
