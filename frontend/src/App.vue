<template>
  <div>
    <nav>
      <router-link to="/products">Товары</router-link>
      <template v-if="authStore.isAuthenticated">
        <router-link to="/favorites">Избранное</router-link>
        <router-link to="/orders">Заказы</router-link>
        <button @click="authStore.logout">Выйти</button>
      </template>
      <template v-else>
        <router-link to="/login">Войти</router-link>
        <router-link to="/register">Регистрация</router-link>
      </template>
    </nav>
    <router-view />
  </div>
</template>

<script setup>
import { useAuthStore } from './stores/auth'
const authStore = useAuthStore()
</script>