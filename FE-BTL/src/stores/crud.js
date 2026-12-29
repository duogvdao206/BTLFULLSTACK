import { defineStore } from 'pinia'
import { ref } from 'vue'
import { branchApi, ingredientApi, productApi } from '@/api'

// Store CRUD dùng chung
function defineCrudStore(id, api) {
  return defineStore(id, () => {
    const items = ref([])
    const total = ref(0)
    const loading = ref(false)
    let lastQuery = { page: 1, pageSize: 10, search: '' }
    let requestId = 0

    async function fetch(query = lastQuery) {
      lastQuery = query
      const current = ++requestId
      loading.value = true
      try {
        const { data } = await api.list(query)
        if (current !== requestId) return // bỏ kết quả cũ khi gõ tìm kiếm nhanh
        items.value = data.items
        total.value = data.total
      } finally {
        if (current === requestId) loading.value = false
      }
    }

    async function save(data, itemId) {
      await (itemId ? api.update(itemId, data) : api.create(data))
      await fetch()
    }

    async function remove(itemId) {
      await api.remove(itemId)
      await fetch()
    }

    return { items, total, loading, fetch, save, remove }
  })
}

export const useBranchStore = defineCrudStore('branches', branchApi)
export const useIngredientStore = defineCrudStore('ingredients', ingredientApi)
export const useProductStore = defineCrudStore('products', productApi)
