<script setup>
import { computed, onMounted, ref } from 'vue'
import { ingredientApi } from '@/api'
import { errorMessage } from '@/api/http'
import CrudPage from '@/components/common/CrudPage.vue'
import { useAuthStore } from '@/stores/auth'
import { useProductStore } from '@/stores/crud'
import { useNotifyStore } from '@/stores/notify'
import { formatMoney, nonNegative, positive, required } from '@/utils'

const store = useProductStore()
const notify = useNotifyStore()
const ingredients = ref([])
const auth = useAuthStore()

const headers = computed(() => [
  { title: 'Tên sản phẩm', key: 'name' },
  { title: 'Loại', key: 'category' },
  { title: 'Công thức (1 ly)', key: 'recipe' },
  ...(auth.can('cost.view') ? [{ title: 'Giá vốn', key: 'cost', align: 'end' }] : []),
  { title: 'Giá bán', key: 'price', align: 'end' },
])
const defaultItem = () => ({ name: '', category: 'Trà sữa', price: 0, isActive: true, recipe: [] })
// Sao chép công thức để sửa trong form không làm đổi dữ liệu trên bảng
const toForm = (item) => ({
  ...item,
  recipe: item.recipe.map((r) => ({ ingredientId: r.ingredientId, quantity: r.quantity })),
})

const totalCost = (item) => item.recipe.reduce((sum, r) => sum + r.cost, 0)
const unitOf = (id) => ingredients.value.find((i) => i.id === id)?.unit

// Danh sách nguyên liệu chỉ cần cho form thêm/sửa
onMounted(async () => {
  if (!auth.can('catalog.manage')) return
  try {
    const { data } = await ingredientApi.list({ pageSize: 200 })
    ingredients.value = data.items
  } catch (error) {
    notify.error(errorMessage(error))
  }
})
</script>

<template>
  <CrudPage
    title="Sản phẩm & công thức pha chế"
    :store="store"
    :headers="headers"
    :default-item="defaultItem"
    :to-form="toForm"
    :max-width="650"
  >
    <template #item.recipe="{ item }">
      <v-chip v-for="r in item.recipe" :key="r.ingredientId" size="small" class="ma-1">
        {{ r.ingredientName }}: {{ r.quantity }}{{ r.unit }}
      </v-chip>
    </template>
    <template #item.cost="{ item }">{{ formatMoney(totalCost(item)) }}</template>
    <template #item.price="{ item }">{{ formatMoney(item.price) }}</template>

    <template #form="{ item }">
      <v-text-field v-model="item.name" label="Tên sản phẩm" :rules="[required]" />
      <v-text-field v-model="item.category" label="Loại" />
      <v-text-field v-model.number="item.price" label="Giá bán (đ)" type="number" :rules="[required, nonNegative]" />

      <div class="d-flex align-center justify-space-between mb-3">
        <strong>Công thức pha chế</strong>
        <v-btn
          size="small"
          variant="tonal"
          prepend-icon="mdi-plus"
          @click="item.recipe.push({ ingredientId: null, quantity: 1 })"
        >
          Thêm nguyên liệu
        </v-btn>
      </div>

      <div v-for="(row, index) in item.recipe" :key="index" class="d-flex ga-2 align-start">
        <v-select
          v-model="row.ingredientId"
          :items="ingredients"
          item-title="name"
          item-value="id"
          label="Nguyên liệu"
          :rules="[required]"
        />
        <v-text-field
          v-model.number="row.quantity"
          label="Số lượng"
          type="number"
          :suffix="unitOf(row.ingredientId)"
          :rules="[required, positive]"
          max-width="160"
        />
        <v-btn icon="mdi-close" variant="text" title="Bỏ" @click="item.recipe.splice(index, 1)" />
      </div>
    </template>
  </CrudPage>
</template>
