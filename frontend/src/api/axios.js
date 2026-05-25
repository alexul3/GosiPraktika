import axios from 'axios'

const apiClient = axios.create({
  baseURL: 'http://localhost:5293/api',   // HTTP вместо HTTPS, правильный порт
  headers: {
    'Content-Type': 'application/json'
  }
})

// Интерсептор для добавления JWT токена
apiClient.interceptors.request.use(config => {
  const token = localStorage.getItem('accessToken')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Интерсептор для обработки ошибок
apiClient.interceptors.response.use(
  response => response,
  error => {
    console.error('API Error:', error)
    return Promise.reject(error)
  }
)

export default apiClient