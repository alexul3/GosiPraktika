import apiClient from './axios'

export default {
  login(credentials) {
    return apiClient.post('/auth/login', credentials)
  },
  register(data) {
    return apiClient.post('/auth/register', data)
  }
}