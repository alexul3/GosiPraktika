<template>
  <div>
    <h2>Редактирование заказа #{{ orderId }}</h2>
    <div v-if="loading">Загрузка...</div>
    <div v-else>
      <h3>Текущие позиции</h3>
      <div v-for="item in currentItems" :key="item.productId" class="item-row">
        <span>{{ item.productName }} - {{ item.unitPrice }} ₽</span>
        <input type="number" v-model.number="item.quantity" min="0" :max="maxStock(item.productId)" />
        <button @click="removeItem(item.productId)">Удалить</button>
      </div>
      <h3>Добавить товары</h3>
      <input v-model="search" placeholder="Поиск товара" />
      <div v-for="product in availableProducts" :key="product.id">
        <span>{{ product.name }} - {{ product.price }} ₽ (доступно: {{ maxStock(product.id) }})</span>
        <input type="number" v-model.number="newQuantities[product.id]" min="0" :max="maxStock(product.id)" />
      </div>
      <div>
        <label>Промокод: <input v-model="discountCode" /></label>
      </div>
      <button @click="updateOrder" :disabled="updating">Сохранить</button>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import ordersApi from '../api/orders'
import productsApi from '../api/products'

const route = useRoute()
const router = useRouter()
const orderId = route.params.id
const loading = ref(true)
const currentItems = ref([])
const discountCode = ref('')
const search = ref('')
const newQuantities = reactive({})
const availableProducts = ref([])
const updating = ref(false)
let allProducts = [] // кэш для расчета стока

const maxStock = (productId) => {
  const product = availableProducts.value.find(p => p.id === productId) ??
    allProducts.find(p => p.id === productId)
  if (!product) return 0
  const current = currentItems.value.find(i => i.productId === productId)
  return product.stockQuantity + (current ? current.quantity : 0)
}

onMounted(async () => {
  try {
    const [orderResp, prodResp] = await Promise.all([
      ordersApi.getOrder(orderId),
      productsApi.getProducts({}) // без пагинации
    ])
    const order = orderResp.data
    currentItems.value = order.items.map(i => ({ ...i }))
    discountCode.value = order.discountCode || ''
    allProducts = prodResp.data
    const currentIds = currentItems.value.map(i => i.productId)
    availableProducts.value = allProducts.filter(p => !currentIds.includes(p.id))
    availableProducts.value.forEach(p => newQuantities[p.id] = 0)
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
})

const removeItem = (productId) => {
  currentItems.value = currentItems.value.filter(i => i.productId !== productId)
  const product = allProducts.find(p => p.id === productId)
  if (product && !availableProducts.value.find(p => p.id === productId)) {
    availableProducts.value.push(product)
    newQuantities[productId] = 0
  }
}

const updateOrder = async () => {
  const items = currentItems.value
    .filter(i => i.quantity > 0)
    .map(i => ({ productId: i.productId, quantity: i.quantity }))
  
  for (const [id, qty] of Object.entries(newQuantities)) {
    if (qty > 0) items.push({ productId: parseInt(id), quantity: qty })
  }
  
  if (items.length === 0) {
    alert('Заказ не может быть пустым')
    return
  }
  
  updating.value = true
  try {
    await ordersApi.updateOrder(orderId, {
      items,
      discountCode: discountCode.value || null
    })
    router.push('/orders')
  } catch (e) {
    alert('Ошибка обновления заказа')
  } finally {
    updating.value = false
  }
}
</script>