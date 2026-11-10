import { api } from '../lib/axios'

export class ProductService {
  constructor() {
    this.api = api
  }

  async getHomePageProducts() {
    const response = await this.api.get('/products/homepage')
    return response.data
  }

  async getCategories() {
    const response = await this.api.get('/categories')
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
