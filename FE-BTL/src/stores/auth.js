import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { authApi } from '@/api'
import { allows } from '@/auth/permissions'

// Pinia thay cho Vuex: state = ref, getters = computed, actions = function (không cần mutations)
export const useAuthStore = defineStore('auth', () => {
  const session = ref(JSON.parse(localStorage.getItem('session') || 'null'))

  const isExpired = () => !session.value || new Date(session.value.expiresAt) <= new Date()
  if (isExpired()) session.value = null

  const token = computed(() => session.value?.token)
  const user = computed(() => session.value?.user)

  const can = (permission) => allows(user.value?.role, permission)

  function save(data) {
    session.value = data
    localStorage.setItem('session', JSON.stringify(data))
  }

  async function login(username, password) {
    save((await authApi.login({ username, password })).data)
  }

  // đăng ký xong BE trả về phiên đăng nhập luôn
  async function register(form) {
    save((await authApi.register(form)).data)
  }

  function logout() {
    session.value = null
    localStorage.removeItem('session')
  }

  return { token, user, can, login, register, logout }
})
