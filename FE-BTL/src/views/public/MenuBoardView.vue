<script setup>
// Thực đơn dạng tờ menu của quán. Chỉ hiện những gì có trong database:
// món nhóm theo "Loại"; món có Loại = "Topping" nằm ở khối topping.
import { TOPPING_IMAGES } from '@/data/menu'
import { computed, onMounted, ref } from 'vue'
import { publicApi } from '@/api'
import { errorMessage } from '@/api/http'
import BrandLogo from '@/components/common/BrandLogo.vue'
import DrinkCup from '@/components/public/DrinkCup.vue'
import { flavors } from '@/data/flavors'
import { useCartStore } from '@/stores/cart'
import { useFlavorStore } from '@/stores/flavor'
import { useNotifyStore } from '@/stores/notify'
import { flyToCart } from '@/utils/flyToCart'
import '@fontsource/baloo-2/800.css'

const notify = useNotifyStore()
const cart = useCartStore()

async function addToCart(product, event) {
  // món chưa có ảnh cốc thì cho logo bay
  await flyToCart({ from: event.currentTarget, image: photoOf(product) ?? '/logo.png' })
  cart.add({ name: product.name, price: product.price })
}
const theme = useFlavorStore() // nền theo vị cốc đang chọn ở trang chủ
const products = ref([])
const branches = ref([])
const loading = ref(true)

// giá kiểu bảng quán: 35000 -> 35K
const shortPrice = (value) => `${(value / 1000).toLocaleString('vi-VN')}K`

const isTopping = (p) => p.category?.trim().toLowerCase() === 'topping'
const toppings = computed(() => products.value.filter(isTopping))
// cùng một giá thì ghi giá to ở khẩu hiệu, khác giá thì ghi cạnh từng loại
const toppingPrice = computed(() =>
  new Set(toppings.value.map((p) => p.price)).size === 1 ? toppings.value[0].price : null,
)

// ảnh cốc khai báo trong flavors.js, ghép với món theo tên
const photoOf = (product) => flavors.find((f) => f.name === product.name)?.cup
const bestSellers = computed(() => products.value.filter(photoOf))

const groups = computed(() =>
  Object.entries(Object.groupBy(products.value.filter((p) => !isTopping(p)), (p) => p.category || 'Món khác')).map(
    ([category, items]) => ({ category, items, featured: items.find(photoOf) }),
  ),
)

onMounted(async () => {
  try {
    const [productRes, branchRes] = await Promise.all([publicApi.products(), publicApi.branches()])
    products.value = productRes.data
    branches.value = branchRes.data
  } catch (error) {
    notify.error(errorMessage(error))
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div class="page" :style="{ background: theme.background }">
    <div class="sheet">
      <!-- cột trái: món nổi bật -->
      <aside>
        <BrandLogo class="brand" />
        <template v-if="bestSellers.length">
          <h1>BEST<br />SELLERS</h1>
          <div class="best">
            <figure v-for="p in bestSellers" :key="p.id">
              <DrinkCup :drink="[]" topping="" :image="photoOf(p)" />
              <figcaption>
                {{ p.name }}
                <strong>{{ shortPrice(p.price) }}</strong>
              </figcaption>
            </figure>
          </div>
        </template>

        <address v-if="branches.length">
          <span v-for="b in branches.slice(0, 2)" :key="b.id">{{ b.address }}</span>
        </address>
      </aside>

      <!-- bên phải: các nhóm món + topping -->
      <main>
        <v-progress-linear v-if="loading" indeterminate color="primary" />
        <p v-else-if="!products.length" class="empty">Chưa có món nào.</p>

        <section v-for="g in groups" :key="g.category" :class="{ 'has-photo': g.featured }">
          <figure v-if="g.featured">
            <DrinkCup :drink="[]" topping="" :image="photoOf(g.featured)" />
            <figcaption>
              {{ g.featured.name }}
              <strong>{{ shortPrice(g.featured.price) }}</strong>
            </figcaption>
          </figure>

          <table>
            <thead>
              <tr>
                <th><h2>{{ g.category }}</h2></th>
                <th>Giá</th>
                <th />
              </tr>
            </thead>
            <tbody>
              <tr v-for="p in g.items" :key="p.id">
                <td>{{ p.name }}</td>
                <td>{{ shortPrice(p.price) }}</td>
                <td>
                  <button type="button" class="add" :aria-label="`Thêm ${p.name} vào giỏ`" @click="addToCart(p, $event)">+</button>
                </td>
              </tr>
            </tbody>
          </table>
        </section>

        <div v-if="toppings.length" class="topping">
          <p class="slogan">Thêm topping<br />thêm ngon <b v-if="toppingPrice">{{ shortPrice(toppingPrice) }}</b></p>
          <ul>
            <li v-for="p in toppings" :key="p.id">
              <img v-if="TOPPING_IMAGES[p.name]" :src="TOPPING_IMAGES[p.name]" alt="" />
              {{ p.name }}<template v-if="!toppingPrice"> · {{ shortPrice(p.price) }}</template>
            </li>
          </ul>
        </div>
      </main>
    </div>
  </div>
</template>

<style scoped>
.page {
  min-height: 100vh;
  padding: 76px 16px 32px;
}

/* tờ menu màu kem: cột trái + phần món */
.sheet {
  display: grid;
  grid-template-columns: 300px 1fr;
  max-width: 1200px;
  margin: 0 auto;
  overflow: hidden;
  border-radius: 18px;
  background: #fbf7f0;
  color: #3d2418;
  box-shadow: 0 30px 60px rgba(0, 0, 0, 0.45);
}
h1, h2, .slogan, figcaption strong { font-family: 'Baloo 2', sans-serif; }
figure { margin: 0; text-align: center; }
figcaption { font-size: 0.85rem; line-height: 1.3; }
figcaption strong { display: block; font-size: 1rem; color: #8a4a1f; }

/* ---------- cột trái ---------- */
aside {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
  padding: 24px 20px;
  background: linear-gradient(#f3e9da 62%, #e6d3ba 62%);
}
.brand { font-size: 1.5rem; }
h1 { font-size: 3rem; line-height: 1; letter-spacing: 4px; text-align: center; color: #5a3320; }
.best { display: grid; grid-template-columns: 1fr 1fr; gap: 20px 12px; align-items: start; width: 100%; }
.best figure > :first-child { width: 100%; max-width: 100px; margin: 0 auto 4px; }
address { margin-top: auto; font-size: 0.75rem; font-style: normal; text-align: center; text-transform: uppercase; }
address span { display: block; }

/* ---------- các nhóm món ---------- */
main {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(min(380px, 100%), 1fr));
  align-content: start;
  gap: 32px 28px;
  padding: 32px 28px;
}
.empty { text-align: center; }
section { display: grid; gap: 14px; align-items: start; }
section.has-photo { grid-template-columns: 96px 1fr; }
section figure > :first-child { width: 100%; max-width: 84px; margin: 0 auto 4px; }

table { width: 100%; border-collapse: collapse; font-size: 0.95rem; }
th { padding-bottom: 4px; border-bottom: 2px solid #3d2418; font-size: 0.75rem; text-transform: uppercase; vertical-align: bottom; }
th:first-child { text-align: left; }
th:not(:first-child), td:not(:first-child) { width: 52px; text-align: right; white-space: nowrap; }
h2 { font-size: 1.15rem; line-height: 1.2; }
td { padding: 3px 0; }
td:not(:first-child) { font-weight: 600; }
tbody tr:first-child td { padding-top: 8px; }
td:last-child { width: 34px; }
.add {
  width: 24px;
  height: 24px;
  border: 0;
  border-radius: 50%;
  background: #5a3320;
  color: #fff;
  line-height: 1;
  cursor: pointer;
}
.add:hover { background: #8a4a1f; }

/* ---------- topping ---------- */
.topping { align-self: end; }
.slogan {
  margin-bottom: 12px;
  font-family: 'Segoe Script', 'Baloo 2', cursive;
  font-size: 1.8rem;
  font-weight: 700;
  line-height: 1.4;
  color: #5a3320;
}
.slogan b { font-family: 'Baloo 2', sans-serif; font-size: 3.2rem; vertical-align: -0.1em; }
.topping ul { display: grid; grid-template-columns: 1fr 1fr; gap: 4px 16px; padding: 0; list-style: none; font-size: 0.85rem; }
.topping li { display: flex; align-items: center; gap: 6px; }
.topping li img { width: 34px; height: 28px; object-fit: contain; }

@media (max-width: 860px) {
  .sheet { grid-template-columns: 1fr; }
  .best { grid-template-columns: repeat(4, 1fr); max-width: 480px; }
  main { padding: 24px 16px; }
}
@media (max-width: 480px) {
  section.has-photo { grid-template-columns: 1fr; }
  section figure { display: none; }
  .best { grid-template-columns: 1fr 1fr; }
}

/* chừa chỗ cho menu 2 dòng */
@media (max-width: 900px) {
  .page { padding-top: 110px; }
}
</style>
