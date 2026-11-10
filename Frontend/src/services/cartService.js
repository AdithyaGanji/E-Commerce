import { api } from "../lib/axios"
import { executeApiCall } from "../lib/utils/apiCallHandler"

export class CartService {
  constructor(apiCallHandler = executeApiCall) {
    this.api = api
    this.executeApiCall = apiCallHandler
  }

  async getCart() {
    const response = await this.executeApiCall(() => this.api.get('cart'))
    return response.data
  }

  async addItem(productId, quantity = 1) {
    const response = await this.executeApiCall(() =>
      this.api.post('cart/items', {
        productId,
        quantity,
      })
    )
    return response.data
  }

  async updateItemQuantity(itemId, quantity) {
    const response = await this.executeApiCall(() =>
      this.api.put(`cart/items/${itemId}`, {
        quantity,
      })
    )
    return response.data
  }

  async removeItem(itemId) {
    const response = await this.executeApiCall(() =>
      this.api.delete(`cart/items/${itemId}`)
    )
    return response.data
  }
}

export const cartService = new CartService()

