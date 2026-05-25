import apiClient from './axios'

export default {
  getFavorites() {
    return apiClient.get('/favorites')
  }
}