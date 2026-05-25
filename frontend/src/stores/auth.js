import { defineStore } from 'pinia'
import authApi from '../api/auth'
import router from '../router'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: null,
    token: localStorage.getItem('accessToken') || null
  }),
  getters: {
    isAuthenticated: (state) => !!state.token
  },
  actions: {
    async login(credentials) {
      try {
        const response = await authApi.login(credentials)
        this.token = response.data.token
        this.user = response.data.username // упрощённо, в реальном API можно получить больше данных
        localStorage.setItem('accessToken', this.token)
        router.push('/products')
      } catch (error) {
        console.error('Login failed', error)
        throw error
      }
    },
    async register(data) {
      try {
        const response = await authApi.register(data)
        this.token = response.data.token
        this.user = response.data.username
        localStorage.setItem('accessToken', this.token)
        router.push('/products')
      } catch (error) {
        console.error('Registration failed', error)
        throw error
      }
    },
    logout() {
      this.token = null
      this.user = null
      localStorage.removeItem('accessToken')
      router.push('/login')
    }
  }
})