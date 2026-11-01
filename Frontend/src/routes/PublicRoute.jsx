import { Navigate } from "react-router-dom"

export default function PublicRoute({ children }) {
    return !localStorage.getItem('jwt') && !localStorage.getItem('refreshToken') ? children : <Navigate to="/" />
}
