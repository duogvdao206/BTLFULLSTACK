<script setup>
// Thực đơn dạng bảng ngang như ở quán. Món lấy từ database, nhóm theo "Loại".
import { computed, onMounted, ref } from 'vue'
import { publicApi } from '@/api'
import { errorMessage } from '@/api/http'
import DrinkCup from '@/components/public/DrinkCup.vue'
import { flavors } from '@/data/flavors'
import { useNotifyStore } from '@/stores/notify'

const notify = useNotifyStore()
const products = ref([])
const loading = ref(true)

// { 'Trà sữa': [...], 'Trà trái cây': [...] }
const groups = computed(() => Object.groupBy(products.value, (p) => p.category || 'Món khác'))

// giá kiểu bảng quán: 35000 -> 35K
const shortPrice = (value) => `${(value / 1000).toLocaleString('vi-VN')}K`

onMounted(async () => {
  try {
    products.value = (await publicApi.products()).data
  } catch (error) {
    notify.error(errorMessage(error))
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="page">
    <div class="board">
      <div class="title">
        <div class="cups">
          <DrinkCup v-for="f in flavors.slice(0, 2)" :key="f.id" :drink="f.drink" :topping="f.topping" :pearl="f.pearl" :image="f.cup" />
        </div>
        <h1>THỰC ĐƠN</h1>
        <div class="cups">
          <DrinkCup v-for="f in flavors.slice(2, 4)" :key="f.id" :drink="f.drink" :topping="f.topping" :pearl="f.pearl" :image="f.cup" />
        </div>
      </div>

      <v-progress-linear v-if="loading" indeterminate color="secondary" />
      <p v-else-if="!products.length" class="text-center">Chưa có món nào.</p>

      <div class="columns">
        <section v-for="(items, category) in groups" :key="category">
          <h2>{{ category }}</h2>
          <ul>
            <li v-for="p in items" :key="p.id">
              <span>{{ p.name }}</span>
              <span class="dots" />
              <strong>{{ shortPrice(p.price) }}</strong>
            </li>
          </ul>
        </section>
      </div>
    </div>
  </div>
</template>

<style scoped>
.page {
  min-height: 100vh;
  padding: 96px 16px 32px;
  background: radial-gradient(circle at 50% 30%, #8a5128, #2e150a);
  font-family: 'Baloo 2', sans-serif;
  color: #fff4de;
}
.board {
  max-width: 1200px;
  margin: 0 auto;
  padding: 24px 40px 40px;
  background: #2a1710;
  border: 12px solid #c98a4b; /* khung gỗ */
  border-radius: 20px;
  box-shadow: 0 30px 60px rgba(0, 0, 0, 0.45);
}
.title {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 32px;
  margin-bottom: 16px;
}
h1 { font-size: clamp(2rem, 5vw, 3.6rem); letter-spacing: 4px; }
.cups { display: flex; gap: 8px; }
.cups > * { width: 44px; }

.columns { display: grid; grid-template-columns: repeat(auto-fit, minmax(min(280px, 100%), 1fr)); gap: 24px 48px; align-items: start; }
h2 {
  color: #e8a45c;
  font-size: 1.6rem;
  text-transform: uppercase;
  border-bottom: 2px solid #e8a45c;
  margin-bottom: 8px;
}
ul { list-style: none; padding: 0; }
li { display: flex; align-items: baseline; gap: 8px; font-size: 1.2rem; line-height: 2; }
.dots { flex: 1; border-bottom: 2px dotted rgba(255, 244, 222, 0.35); }
strong { color: #ffd9a0; }

@media (max-width: 700px) {
  .board { padding: 16px; border-width: 6px; }
  .cups { display: none; }
}

/* chừa chỗ cho menu 2 dòng */
@media (max-width: 900px) {
  .page { padding-top: 136px; }
}
</style>
