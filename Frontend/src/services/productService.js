import { api } from '../lib/axios'
import { executeApiCall } from '../lib/utils/apiCallHandler'

export class ProductService {
  constructor(apiCallHandler = executeApiCall) {
    this.api = api
    this.executeApiCall = apiCallHandler
  }

  async getHomePageProducts() {
    const response = await this.executeApiCall(() =>
      this.api.get('/products/homepage')
    )
    return response.data
  }

  async getCategories() {
    const response = await this.executeApiCall(() =>
      this.api.get('/categories')
    )
    return response.data
  }

  async getHomePageData() {
    const [products, categories] = await Promise.all([
      this.getHomePageProducts(),
      this.getCategories(),
    ])

    return { products, categories }
  }
}

export const productService = new ProductService()
