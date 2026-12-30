import { defineStore } from 'pinia'
import { computed, ref, watch } from 'vue'
import { DEFAULT_ICE } from '@/data/menu'

const KEY = 'momi-cart'
export const MAX_QUANTITY = 20

function load() {
  try {
    return JSON.parse(localStorage.getItem(KEY)) ?? []
  } catch {
    return []
  }
}

/** Giỏ hàng của khách, lưu trong trình duyệt nên tải lại trang vẫn còn. */
export const useCartStore = defineStore('cart', () => {
  // mỗi dòng: { key, name, size, ice, toppings, price, quantity } - khác cỡ/đá/topping là 2 dòng
  const items = ref(load())
  const count = computed(() => items.value.reduce((sum, i) => sum + i.quantity, 0))
  const total = computed(() => items.value.reduce((sum, i) => sum + i.price * i.quantity, 0))

  watch(items, (value) => localStorage.setItem(KEY, JSON.stringify(value)), { deep: true })

  function add({ name, size = 'M', ice = DEFAULT_ICE, toppings = [], price, quantity = 1 }) {
    const key = [name, size, ice, ...toppings].join('|')
    const line = items.value.find((i) => i.key === key)
    if (line) {
      line.price = price // giá mới nhất
      line.quantity = Math.min(line.quantity + quantity, MAX_QUANTITY)
    } else {
      items.value.push({ key, name, size, ice, toppings, price, quantity })
    }
  }

  // số lượng về 0 thì bỏ khỏi giỏ
  function setQuantity(line, quantity) {
    if (quantity <= 0) items.value = items.value.filter((i) => i.key !== line.key)
    else line.quantity = Math.min(quantity, MAX_QUANTITY)
  }

  const clear = () => (items.value = [])

  return { items, count, total, add, setQuantity, clear }
})
