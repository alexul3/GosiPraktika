<template>
  <div>
    <h2>Регистрация</h2>
    <form @submit.prevent="handleRegister">
      <input v-model="username" type="text" placeholder="Имя пользователя" required />
      <input v-model="email" type="email" placeholder="Email" required />
      <input v-model="password" type="password" placeholder="Пароль" required />
      <button type="submit">Зарегистрироваться</button>
    </form>
    <p>Уже есть аккаунт? <router-link to="/login">Войти</router-link></p>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useAuthStore } from '../stores/auth'

const authStore = useAuthStore()
const username = ref('')
const email = ref('')
const password = ref('')

const handleRegister = async () => {
  try {
    await authStore.register({ username: username.value, email: email.value, password: password.value })
  } catch (e) {
    alert('Ошибка регистрации')
  }
}
</script>