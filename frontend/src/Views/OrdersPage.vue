<template>
  <div>
    <h2>Мои заказы</h2>
    <router-link to="/orders/create">Создать заказ</router-link>
    <div v-if="loading">Загрузка...</div>
    <div v-else>
      <div v-for="order in orders" :key="order.id" class="order-card">
        <p>Заказ #{{ order.id }} от {{ new Date(order.orderDate).toLocaleString() }}</p>
        <p>Статус: {{ order.status }}</p>
        <p>Сумма: {{ order.totalAmount }} ₽</p>
        <ul>
          <li v-for="item in order.items" :key="item.productId">
            {{ item.productName }} x{{ item.quantity }} - {{ item.unitPrice }} ₽
          </li>
        </ul>
        <div v-if="order.status === 'Created'">
          <button @click="editOrder(order.id)">Редактировать</button>
          <button @click="deleteOrder(order.id)">Удалить</button>
        </div>
      </div>
      <p v-if="orders.length === 0">У вас пока нет заказов</p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import ordersApi from '../api/orders'

const router = useRouter()
const orders = ref([])
const loading = ref(false)

const loadOrders = async () => {
  loading.value = true
  try {
    const { data } = await ordersApi.getOrders()
    orders.value = data
  } catch (e) {
    console.error(e)
  } finally {
    loading.value = false
  }
}

const editOrder = (id) => router.push(`/orders/${id}/edit`)
const deleteOrder = async (id) => {
  if (confirm('Удалить заказ?')) {
    try {
      await ordersApi.deleteOrder(id)
      await loadOrders()
    } catch (e) {
      alert('Ошибка удаления')
    }
  }
}

onMounted(loadOrders)
</script>