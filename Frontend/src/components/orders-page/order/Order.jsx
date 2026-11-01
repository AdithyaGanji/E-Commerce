import './Order.css'

export default function Order({ order }) {
  return (
    <article className="order-card">
      <div className="order-card-header">
        <div>
          <p className="order-label">Order #{order.id}</p>
          <p className="order-date">
            {new Date(order.orderDate).toLocaleDateString('en-US', {
              year: 'numeric',
              month: 'long',
              day: 'numeric',
            })}
          </p>
        </div>
        <span
          className={`order-status order-status-${order.orderStatus.toLowerCase()}`}
        >
          {order.orderStatus}
        </span>
      </div>

      <div className="order-items">
        {order.orderItems.map((item) => (
          <div className="order-item" key={item.id}>
            <div className="order-item-placeholder">
              {item.imageURL ? (
                <img
                  src={item.imageURL}
                  alt={item.productName}
                />
              ) : (
                item.productName.charAt(0)
              )}
            </div>
            <div className="order-item-details">
              <h2>{item.productName}</h2>
              <p>Quantity: {item.orderQuantity}</p>
            </div>
            <div className="order-item-price">
              <span>
                ${item.unitPrice.toFixed(2)} × {item.orderQuantity}
              </span>
              <strong>${item.itemTotal.toFixed(2)}</strong>
            </div>
          </div>
        ))}
      </div>

      <div className="order-card-footer">
        <div className="order-meta">
          <span>Address</span>
          <strong>{order.shippingAddress}</strong>
        </div>
        <div className="order-meta">
          <span>Payment</span>
          <strong>{order.paymentMethod}</strong>
        </div>
        <div className="order-total">
          <span>Total</span>
          <strong>${order.orderTotal.toFixed(2)}</strong>
        </div>
      </div>
    </article>
  )
}
