import { useEffect, useContext } from "react"
import { UserContext } from "../../context/UserContext.js"

export default function HomePage() {
    const { user } = useContext(UserContext)

    useEffect(() => {
      console.log('Current user:', user)
    }, [])

    return (
      <>
        <h1>Welcome to the Home Page</h1>
        <p>This is the home page of our e-commerce app.</p>
      </>
    )
}
