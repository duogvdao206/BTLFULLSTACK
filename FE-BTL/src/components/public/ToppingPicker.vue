<script setup>
// Chọn topping. Danh sách lấy từ database (món có Loại = "Topping"), chưa có món nào thì ẩn nút.
import FoldPanel from '@/components/public/FoldPanel.vue'
import { TOPPING_IMAGES } from '@/data/menu'
import { formatMoney } from '@/utils'

defineProps({ toppings: { type: Array, required: true } })
const selected = defineModel({ type: Array, default: () => [] }) // id các topping đã chọn
const open = defineModel('open', { type: Boolean, default: false })
</script>

<template>
  <FoldPanel v-if="toppings.length" v-model:open="open" label="Topping" :badge="selected.length" width="290px">
    <label v-for="t in toppings" :key="t.id">
      <input v-model="selected" type="checkbox" :value="t.id" />
      <img v-if="TOPPING_IMAGES[t.name]" :src="TOPPING_IMAGES[t.name]" alt="" />
      <span>{{ t.name }}</span>
      <small>+{{ formatMoney(t.price) }}</small>
    </label>
  </FoldPanel>
</template>

<style scoped>
label { display: flex; align-items: center; gap: 10px; padding: 4px 8px; border-radius: 10px; font-size: 0.88rem; cursor: pointer; }
label:hover { background: rgba(255, 255, 255, 0.16); }
label span { flex: 1; }
img { width: 32px; height: 28px; object-fit: contain; }
input { width: 16px; height: 16px; accent-color: #fff8ec; }
</style>
