import apiClient from './axios'

export default {
  getOrders() {
    return apiClient.get('/orders')
  },
  getOrder(id) {
    return apiClient.get(`/orders/${id}`)
  },
  createOrder(data) {
    return apiClient.post('/orders', data)
  },
  updateOrder(id, data) {
    return apiClient.put(`/orders/${id}`, data)
  },
  deleteOrder(id) {
    return apiClient.delete(`/orders/${id}`)
  }
}