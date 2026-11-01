import { Navigate } from "react-router-dom"

export default function PrivateRoute({ children }) {
    return localStorage.getItem('jwt') && localStorage.getItem('refreshToken') ? children : <Navigate to="/login" />
}
