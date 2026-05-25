<template>
  <div>
    <h2>Мои избранные товары</h2>
    <div v-if="loading">Загрузка...</div>
    <div v-else>
      <div v-for="product in favorites" :key="product.id" class="product-card">
        <h3>{{ product.name }}</h3>
        <p>Цена: {{ product.price }} ₽</p>
        <button @click="removeFavorite(product.id)">Удалить из избранного</button>
      </div>
      <p v-if="favorites.length === 0">Нет избранных товаров</p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import favoritesApi from '../api/favorites'
import productsApi from '../api/products'

const favorites = ref([])
const loading = ref(false)

const loadFavorites = async () => {
  loading.value = true
  try {
    const response = await favoritesApi.getFavorites()
    favorites.value = response.data
  } catch (e) {
    console.error('Ошибка загрузки избранного', e)
  } finally {
    loading.value = false
  }
}

const removeFavorite = async (productId) => {
  try {
    await productsApi.removeFromFavorites(productId)
    favorites.value = favorites.value.filter(p => p.id !== productId)
  } catch (e) {
    alert('Ошибка удаления из избранного')
  }
}

onMounted(loadFavorites)
</script>