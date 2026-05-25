import apiClient from './axios'

export default {
  getProducts(params) {
    return apiClient.get('/products', { params })
  },
  addToFavorites(productId) {
    return apiClient.post(`/products/${productId}/favorite`)
  },
  removeFromFavorites(productId) {
    return apiClient.delete(`/products/${productId}/favorite`)
  },
  getProduct(id) {
    return apiClient.get(`/products/${id}`)
  },
}