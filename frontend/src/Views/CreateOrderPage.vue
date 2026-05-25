<template>
  <div>
    <h2>Новый заказ</h2>

    <!-- Поиск и сортировка товаров -->
    <div class="filters">
      <input
        v-model="search"
        type="text"
        placeholder="Поиск товара"
      />
      <select v-model="sortBy">
        <option value="">По умолчанию</option>
        <option value="price_asc">Цена ↑</option>
        <option value="price_desc">Цена ↓</option>
      </select>
    </div>

    <!-- Загрузка товаров -->
    <div v-if="productsLoading" class="loading">Загрузка товаров...</div>

    <!-- Сетка товаров с выбором количества -->
    <div v-else class="product-grid">
      <div v-for="product in products" :key="product.id" class="product-item">
        <div class="info">
          <span class="name">{{ product.name }}</span>
          <span class="price">{{ product.price }} ₽</span>
          <span class="stock">(на складе: {{ product.stockQuantity }})</span>
        </div>
        <input
          type="number"
          v-model.number="quantities[product.id]"
          min="0"
          :max="product.stockQuantity"
          placeholder="0"
          class="qty-input"
        />
      </div>
    </div>

    <!-- Промокод -->
    <div class="discount-section">
      <label>
        Промокод:
        <input v-model="discountCode" type="text" placeholder="Необязательно" />
      </label>
    </div>

    <!-- Кнопка создания -->
    <button
      class="create-btn"
      @click="createOrder"
      :disabled="creating"
    >
      {{ creating ? 'Создание...' : 'Создать заказ' }}
    </button>
  </div>
</template>

<script setup>
import { ref, reactive, watch } from 'vue'
import { useRouter } from 'vue-router'
import productsApi from '../api/products'
import ordersApi from '../api/orders'

const router = useRouter()

const search = ref('')
const sortBy = ref('')
const products = ref([])
const productsLoading = ref(false)
const quantities = reactive({})  // ключ – product.id, значение – количество
const discountCode = ref('')
const creating = ref(false)

// Загрузка доступных товаров
const loadProducts = async () => {
  productsLoading.value = true
  try {
    const { data } = await productsApi.getProducts({
      search: search.value,
      sortBy: sortBy.value,
      page: 1,
      pageSize: 1000  // показываем все доступные товары для заказа
    })
    products.value = data
    // Инициализируем количество, если товар новый
    data.forEach(p => {
      if (!(p.id in quantities)) {
        quantities[p.id] = 0
      }
    })
  } catch (e) {
    console.error('Ошибка загрузки товаров', e)
  } finally {
    productsLoading.value = false
  }
}

// Создание заказа
const createOrder = async () => {
  // Собираем товары с ненулевым количеством
  const items = Object.entries(quantities)
    .filter(([_, qty]) => qty > 0)
    .map(([id, qty]) => ({
      productId: parseInt(id),
      quantity: qty
    }))

  if (items.length === 0) {
    alert('Добавьте хотя бы один товар')
    return
  }

  creating.value = true
  try {
    await ordersApi.createOrder({
      items,
      discountCode: discountCode.value || null
    })
    router.push('/orders')
  } catch (e) {
    alert('Ошибка создания заказа: ' + (e.response?.data || e.message))
  } finally {
    creating.value = false
  }
}

// Перезагружаем товары при изменении поиска или сортировки
watch([search, sortBy], () => {
  loadProducts()
}, { immediate: true })
</script>

<style scoped>
.filters {
  display: flex;
  gap: 12px;
  margin-bottom: 20px;
}

.filters input[type="text"] {
  padding: 6px 10px;
  width: 200px;
}

.filters select {
  padding: 6px;
}

.product-grid {
  display: grid;
  gap: 10px;
  margin-bottom: 20px;
}

.product-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px;
  border: 1px solid #eee;
  border-radius: 6px;
}

.info {
  display: flex;
  gap: 16px;
  flex-wrap: wrap;
}

.name {
  font-weight: 500;
}

.price {
  color: #2c3e50;
}

.stock {
  color: #7f8c8d;
  font-size: 0.9em;
}

.qty-input {
  width: 70px;
  padding: 4px;
  text-align: center;
}

.discount-section {
  margin-bottom: 20px;
}

.discount-section input {
  margin-left: 8px;
  padding: 4px 8px;
}

.create-btn {
  padding: 10px 24px;
  background-color: #27ae60;
  color: white;
  border: none;
  border-radius: 6px;
  font-size: 1em;
  cursor: pointer;
}

.create-btn:disabled {
  background-color: #95a5a6;
  cursor: not-allowed;
}

.loading {
  text-align: center;
  color: #7f8c8d;
  font-size: 1.1em;
  margin: 30px 0;
}
</style>