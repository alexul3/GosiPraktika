<template>
  <div>
    <div v-if="loading" class="loading">Загрузка...</div>
    <div v-else-if="product" class="product-detail">
      <h2>{{ product.name }}</h2>
      <p class="description">{{ product.description }}</p>

      <div class="price-block">
        <span v-if="product.hasDiscount" class="old-price">
          {{ product.price }} ₽
        </span>
        <span class="current-price">
          {{ product.discountedPrice ?? product.price }} ₽
        </span>
        <span v-if="product.hasDiscount" class="discount-badge">
          −{{ discountPercent }}%
        </span>
      </div>

      <p v-if="product.stockQuantity > 0" class="stock">
        В наличии: {{ product.stockQuantity }} шт.
      </p>
      <p v-else class="out-of-stock">Нет в наличии</p>

      <button
        v-if="authStore.isAuthenticated"
        class="favorite-btn"
        @click="toggleFavorite"
      >
        {{ product.isFavorite ? '❤️ Убрать из избранного' : '🤍 В избранное' }}
      </button>

      <router-link to="/products" class="back-link">← Назад к товарам</router-link>
    </div>
    <div v-else class="not-found">Товар не найден</div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import productsApi from '../api/products'

const route = useRoute()
const authStore = useAuthStore()

const product = ref(null)
const loading = ref(true)

const discountPercent = computed(() => {
  if (!product.value?.hasDiscount || !product.value?.discountedPrice) return 0
  return Math.round((1 - product.value.discountedPrice / product.value.price) * 100)
})

onMounted(async () => {
  try {
    const { data } = await productsApi.getProduct(route.params.id)
    product.value = data
  } catch (e) {
    console.error('Ошибка загрузки товара', e)
  } finally {
    loading.value = false
  }
})

const toggleFavorite = async () => {
  if (!product.value) return
  try {
    if (product.value.isFavorite) {
      await productsApi.removeFromFavorites(product.value.id)
      product.value.isFavorite = false
    } else {
      await productsApi.addToFavorites(product.value.id)
      product.value.isFavorite = true
    }
  } catch (e) {
    alert('Ошибка обновления избранного')
  }
}
</script>

<style scoped>
.product-detail {
  max-width: 600px;
  margin: 0 auto;
  padding: 20px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background: #fff;
}
.description {
  color: #555;
  font-size: 1em;
  margin: 10px 0;
}
.price-block {
  font-size: 1.3em;
  margin: 12px 0;
}
.old-price {
  text-decoration: line-through;
  color: #999;
  margin-right: 8px;
}
.current-price {
  font-weight: bold;
  color: #2c3e50;
}
.discount-badge {
  background: #e74c3c;
  color: white;
  padding: 2px 6px;
  border-radius: 4px;
  font-size: 0.8em;
  margin-left: 8px;
}
.stock { color: #27ae60; }
.out-of-stock { color: #c0392b; }
.favorite-btn {
  margin-top: 15px;
  padding: 8px 16px;
  border: 1px solid #3498db;
  background: #ecf0f1;
  border-radius: 4px;
  cursor: pointer;
  font-size: 0.95em;
}
.favorite-btn:hover {
  background: #3498db;
  color: white;
}
.back-link {
  display: inline-block;
  margin-top: 20px;
  color: #3498db;
  text-decoration: none;
}
.loading, .not-found {
  text-align: center;
  font-size: 1.2em;
  margin-top: 40px;
}
</style>