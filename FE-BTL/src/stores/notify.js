import { defineStore } from 'pinia'
import { reactive } from 'vue'

// Thông báo góc màn hình (thay cho alert)
export const useNotifyStore = defineStore('notify', () => {
  const state = reactive({ show: false, text: '', color: 'success' })

  function push(text, color) {
    Object.assign(state, { show: true, text, color })
  }

  return {
    state,
    success: (text) => push(text, 'success'),
    error: (text) => push(text, 'error'),
  }
})
