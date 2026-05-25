<template>
  <div>
    <h2>Все товары</h2>

    <!-- Фильтры -->
    <div class="filters">
      <input
        v-model="search"
        type="text"
        placeholder="Поиск по названию"
      />
      <select v-model="sortBy">
        <option value="">По умолчанию</option>
        <option value="price_asc">Цена: по возрастанию</option>
        <option value="price_desc">Цена: по убыванию</option>
      </select>
      <label class="discount-checkbox">
        <input type="checkbox" v-model="onlyDiscounted" />
        Только со скидкой
      </label>
    </div>

    <!-- Загрузка -->
    <div v-if="loading" class="loading">Загрузка...</div>

    <!-- Список товаров -->
    <div v-else class="product-list">
      <div v-for="product in products" :key="product.id" class="product-card">
          <router-link :to="`/products/${product.id}`" class="product-link">
            <h3>{{ product.name }}</h3>
          </router-link>
        <p class="description">{{ product.description }}</p>

        <div class="price-block">
          <span v-if="product.hasDiscount" class="old-price">
            {{ product.price }} ₽
          </span>
          <span class="current-price">
            {{ product.discountedPrice ?? product.price }} ₽
          </span>
          <span v-if="product.hasDiscount" class="discount-badge">
            −{{ discountPercent(product) }}%
          </span>
        </div>

        <p v-if="product.stockQuantity > 0" class="stock">
          В наличии: {{ product.stockQuantity }} шт.
        </p>
        <p v-else class="out-of-stock">Нет в наличии</p>

        <button
          v-if="authStore.isAuthenticated"
          class="favorite-btn"
          @click="toggleFavorite(product)"
        >
          {{ product.isFavorite ? '❤️ Убрать из избранного' : '🤍 В избранное' }}
        </button>
      </div>

      <p v-if="products.length === 0" class="empty">Товары не найдены</p>
    </div>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useAuthStore } from '../stores/auth'
import productsApi from '../api/products'

const authStore = useAuthStore()

const products = ref([])
const search = ref('')
const sortBy = ref('')
const onlyDiscounted = ref(false)
const loading = ref(false)

// Загрузка товаров с текущими фильтрами
const fetchProducts = async () => {
  loading.value = true
  try {
    const response = await productsApi.getProducts({
      search: search.value,
      sortBy: sortBy.value,
      onlyDiscounted: onlyDiscounted.value || null,
      page: 1,
      pageSize: 20
    })
    products.value = response.data
  } catch (e) {
    console.error('Ошибка загрузки товаров', e)
  } finally {
    loading.value = false
  }
}

// Добавить / удалить из избранного
const toggleFavorite = async (product) => {
  try {
    if (product.isFavorite) {
      await productsApi.removeFromFavorites(product.id)
      product.isFavorite = false
    } else {
      await productsApi.addToFavorites(product.id)
      product.isFavorite = true
    }
  } catch (e) {
    alert('Ошибка обновления избранного')
  }
}

// Вычисление процента скидки
const discountPercent = (product) => {
  if (!product.hasDiscount || !product.discountedPrice) return 0
  return Math.round((1 - product.discountedPrice / product.price) * 100)
}

// Отслеживаем изменения фильтров и сразу загружаем товары
watch([search, sortBy, onlyDiscounted], () => {
  fetchProducts()
}, { immediate: true })
</script>

<style scoped>
.filters {
  display: flex;
  gap: 12px;
  margin-bottom: 20px;
  align-items: center;
  flex-wrap: wrap;
}

.filters input[type="text"] {
  padding: 6px 10px;
  width: 200px;
}

.filters select {
  padding: 6px;
}

.discount-checkbox {
  display: flex;
  align-items: center;
  gap: 6px;
  cursor: pointer;
}

.product-list {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 16px;
}

.product-card {
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 16px;
  background: #fff;
}

.product-card h3 {
  margin: 0 0 8px;
}

.description {
  color: #555;
  font-size: 0.9em;
  margin-bottom: 10px;
}

.price-block {
  font-size: 1.1em;
  margin-bottom: 8px;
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

.stock {
  color: #27ae60;
  font-size: 0.9em;
}

.out-of-stock {
  color: #c0392b;
  font-size: 0.9em;
}

.favorite-btn {
  margin-top: 10px;
  padding: 6px 12px;
  border: 1px solid #3498db;
  background: #ecf0f1;
  border-radius: 4px;
  cursor: pointer;
  font-size: 0.9em;
}

.favorite-btn:hover {
  background: #3498db;
  color: white;
}

.loading,
.empty {
  text-align: center;
  font-size: 1.2em;
  color: #7f8c8d;
  margin-top: 40px;
}
.product-link {
  text-decoration: none;
  color: inherit;
}
.product-link h3 {
  margin: 0 0 8px;
}
.product-link:hover h3 {
  color: #3498db;
}
</style>