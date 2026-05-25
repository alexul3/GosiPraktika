import { defineStore } from "pinia";
import { ref, computed } from 'vue'

export const useUserStore = defineStore('user', () => {
    const user = ref(JSON.parse(localStorage.getItem('user')) || null)

    const isLoggedIn = computed(() => user.value != null)

    function setAuth(authData){
        user.value = authData.user
        localStorage.setItem('user', JSON.stringify(authData.user))
    }

    function logout(){
        user.value = null
        localStorage.removeItem('user')
    }

    return {user, isLoggedIn, setAuth, logout}
})