import { api } from '../lib/axios'
import { executeApiCall } from '../lib/utils/apiCallHandler'

export class OrderService {
  constructor(apiCallHandler = executeApiCall) {
    this.api = api
    this.executeApiCall = apiCallHandler
  }

  async getOrders() {
    const response = await this.executeApiCall(() => this.api.get('orders'))
    const orders = Array.isArray(response.data) ? response.data : []
    return orders.sort((a, b) => new Date(b.orderDate) - new Date(a.orderDate))
  }

  async createOrder(orderData) {
    const response = await this.executeApiCall(() =>
      this.api.post('orders', orderData)
    )
    return response.data
  }
}

export const orderService = new OrderService()

