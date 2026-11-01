import './LoadingState.css'

export default function LoadingState({ message = 'Loading products...' }) {
  return (
    <div className="loading-state" role="status">
      <span className="loading-spinner" aria-hidden="true" />
      <p>{message}</p>
    </div>
  )
}
