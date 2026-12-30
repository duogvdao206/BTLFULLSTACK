<script setup>
/**
 * Phần đầu trang chủ: chọn vị. Hiệu ứng dùng <Transition> có sẵn của Vue + CSS:
 * đổi :key -> Vue cho phần tử cũ chạy "leave", phần tử mới chạy "enter".
 */
import { computed, onMounted, onUnmounted, ref, watch } from 'vue'
import { publicApi } from '@/api'
import DrinkCup from '@/components/public/DrinkCup.vue'
import FlyingPearls from '@/components/public/FlyingPearls.vue'
import IceCubes from '@/components/public/IceCubes.vue'
import IcePicker from '@/components/public/IcePicker.vue'
import OrderCard from '@/components/public/OrderCard.vue'
import OrderTicket from '@/components/public/OrderTicket.vue'
import ToppingPicker from '@/components/public/ToppingPicker.vue'
import { flavors } from '@/data/flavors'
import { DEFAULT_ICE } from '@/data/menu'
import { useFlavorStore } from '@/stores/flavor'
import '@fontsource/baloo-2/800.css'
import '@fontsource/anton/400.css' // chữ lớn tên vị

// vị đang chọn nằm trong store để các trang khác dùng chung màu nền
const store = useFlavorStore()
const index = computed(() => store.index)
const flavor = computed(() => store.current)
const { select } = store
const size = ref('L') // mặc định cỡ L (cốc to), bấm M thì cốc nhỏ lại

// Ưu tiên giá trong database (admin sửa giá thì đổi theo), BE tắt thì dùng giá trong flavors.js
const products = ref([])
const price = computed(() => products.value.find((p) => p.name === flavor.value.name)?.price ?? flavor.value.price)
onMounted(async () => {
  try {
    products.value = (await publicApi.products()).data
  } catch {
    // giữ giá mặc định
  }
})

// topping: món có Loại = "Topping" trong database
const toppings = computed(() => products.value.filter((p) => p.category?.trim().toLowerCase() === 'topping'))
const toppingIds = ref([])
const ice = ref(DEFAULT_ICE)
const openPanel = ref(null) // 'ice' | 'topping' | null: mỗi lúc chỉ mở 1 khung
const chosen = computed(() => toppings.value.filter((t) => toppingIds.value.includes(t.id)))
function resetExtras() {
  toppingIds.value = []
  ice.value = DEFAULT_ICE
}
watch(index, resetExtras) // đổi vị thì chọn lại

// đổi vị bằng phím mũi tên
function onKey(e) {
  if (e.target.closest('input, [role="slider"]')) return // đang kéo thanh trượt thì không đổi vị
  if (e.key === 'ArrowRight') select(index.value + 1)
  if (e.key === 'ArrowLeft') select(index.value - 1)
}
onMounted(() => window.addEventListener('keydown', onKey))
onUnmounted(() => window.removeEventListener('keydown', onKey))
</script>

<template>
  <div class="stage">
      <!-- nền: các lớp mờ dần vào nhau -->
      <Transition name="fade">
        <div
          :key="flavor.id"
          class="background"
          :style="{ background: `radial-gradient(circle at 50% 45%, ${flavor.background[0]}, ${flavor.background[1]})` }"
        />
      </Transition>

      <!-- sóng sữa ở đáy (vị nào có ảnh thì hiện) -->
      <Transition name="splash">
        <img v-if="flavor.splash" :key="flavor.id" :src="flavor.splash" class="splash" alt="" />
      </Transition>

      <section class="hero">
        <div class="slot left">
          <Transition name="from-left">
            <h1 :key="flavor.id">{{ flavor.words[0] }}</h1>
          </Transition>
        </div>

        <div class="slot cup">
          <Transition :name="flavor.effect">
            <div :key="flavor.id" class="cup-wrap" :class="{ large: size === 'L' }">
              <DrinkCup :drink="flavor.drink" :topping="flavor.topping" :pearl="flavor.pearl" :image="flavor.cup" />
            </div>
          </Transition>
          <!-- đế dưới đáy cốc: hiệu ứng riêng, hiện ra sau khi cốc đã tới nơi -->
          <Transition name="base">
            <div :key="flavor.id" class="base-wrap">
              <img v-if="flavor.base" :src="flavor.base" class="cup-base" alt="" />
            </div>
          </Transition>
        </div>

        <div class="slot right">
          <Transition name="from-right">
            <h1 :key="flavor.id">{{ flavor.words[1] }}</h1>
          </Transition>
        </div>
      </section>

      <!-- đá lạnh: mỗi lần đổi vị xếp ngẫu nhiên lại -->
      <Transition name="fade">
        <IceCubes :key="flavor.id" :level="ice" />
      </Transition>

      <!-- trân châu nổ tung từ miệng cốc rồi bay quanh -->
      <Transition name="fade">
        <FlyingPearls :key="flavor.id" :flavor="flavor" class="bits" />
      </Transition>

      <OrderTicket class="order-ticket" :name="flavor.name" :size="size" :ice="ice" :toppings="chosen" />

      <footer>
        <OrderCard v-model:size="size" :flavor="flavor" :price="price" :toppings="chosen" :ice="ice" @added="resetExtras" />

        <div class="side">
          <div class="pickers">
            <IcePicker
              v-model="ice"
              :open="openPanel === 'ice'"
              @update:open="(v) => (openPanel = v ? 'ice' : null)"
            />
            <ToppingPicker
              v-model="toppingIds"
              :toppings="toppings"
              :open="openPanel === 'topping'"
              @update:open="(v) => (openPanel = v ? 'topping' : null)"
            />
          </div>

        <nav>
          <v-btn icon="mdi-chevron-left" variant="text" color="white" title="Vị trước" @click="select(index - 1)" />
          <button
            v-for="(f, i) in flavors"
            :key="f.id"
            type="button"
            class="thumb"
            :class="{ active: i === index }"
            :aria-label="f.name"
            :title="f.name"
            @click="select(i)"
          >
            <DrinkCup :drink="f.drink" :topping="f.topping" :pearl="f.pearl" :image="f.cup" />
          </button>
          <v-btn icon="mdi-chevron-right" variant="text" color="white" title="Vị sau" @click="select(index + 1)" />
        </nav>
        </div>
      </footer>
  </div>
</template>

<style scoped>
.stage {
  position: relative;
  isolation: isolate;
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  color: #fff4de;
  font-family: 'Baloo 2', sans-serif;
}
.background { position: absolute; inset: 0; z-index: -2; }

footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 16px;
  padding: 20px 32px;
  position: relative;
  z-index: 1;
}
/* 3 cột: chữ - ly - chữ */
.hero {
  flex: 1;
  padding-top: 112px; /* chừa chỗ cho thanh trên cùng */
  display: grid;
  grid-template-columns: 1fr auto 1fr;
  align-items: center;
  gap: clamp(20px, 3vw, 60px);
}
/* phần tử cũ và mới nằm chồng cùng 1 ô nên không bị nhảy layout */
.slot { display: grid; }
.slot > * { grid-area: 1 / 1; }
.left { justify-items: end; }
.right { justify-items: start; }
/* đẩy chữ xuống ngang giữa thân ly (không tính ống hút). Dùng translate để không đụng transform của hiệu ứng */
h1 { translate: 0 0.22em; }
h1 {
  font-family: 'Anton', sans-serif;
  letter-spacing: 4px;
  font-weight: 400; /* Anton chỉ có 1 độ đậm */
  font-size: clamp(2.4rem, 8.5vw, 8.5rem);
  line-height: 1.3;
  white-space: nowrap;
}
.cup-wrap, .base-wrap { width: clamp(150px, min(22vw, 36vh), 320px); }
.base-wrap { position: relative; pointer-events: none; }
.cup-wrap {
  /* cốc to hơn và nằm thấp hơn một chút (đế không bị phóng theo) */
  scale: 1.15;
  translate: 0 30px;
  transform-origin: 50% 100%;
  transition: scale 0.45s cubic-bezier(0.34, 1.5, 0.64, 1), translate 0.45s;
}
.cup-wrap.large { scale: 1.34; translate: 0 76px; } /* cỡ L: to hơn, hạ xuống để không đè thanh top */

/* đống đường và trân châu lệch sang trái để che một bên đáy */
.cup-base {
  position: absolute;
  width: 140%;
  max-width: none;
  left: -34%;
  bottom: -40%;
  transform-origin: 50% 100%;
  animation: breathe 5s ease-in-out infinite alternate;
}
/* đứng yên thì mỗi thứ động một kiểu: cốc nhấp nhô, đế phập phồng nhẹ, lệch nhịp nhau */
.cup-wrap > * { animation: hover 3.6s ease-in-out 1.2s infinite alternate; }
@keyframes hover { to { translate: 0 -10px; } }
@keyframes breathe { to { scale: 1.035; rotate: -1.5deg; } }

.order-ticket { position: absolute; top: 76px; right: 32px; z-index: 1; }
.bits { z-index: 1; } /* nằm trên cốc để thấy rõ lúc bung ra */


.side { display: flex; flex-direction: column; align-items: flex-end; gap: 14px; }
.pickers { display: flex; gap: 8px; }
nav { display: flex; align-items: center; gap: 8px; }
nav > .v-btn { background: rgba(40, 18, 8, 0.45); } /* mũi tên vẫn rõ trên ảnh sáng */
.thumb {
  width: 56px;
  padding: 6px;
  border-radius: 16px;
  border: 2px solid transparent;
  background: rgba(40, 18, 8, 0.6);
  cursor: pointer;
  transition: 0.3s;
}
.thumb.active { border-color: #fff4de; border-width: 3px; background: rgba(40, 18, 8, 0.75); translate: 0 -8px; }

.splash {
  position: absolute;
  left: 0;
  bottom: 0;
  width: 100%;
  /* hiện trọn dải sữa: cao 76% màn hình (hơi nén dọc trên màn rộng), không bao giờ kéo giãn quá tỉ lệ ảnh 16:9 */
  height: min(76vh, 56.3vw);
  object-fit: fill;
  z-index: -1;
  pointer-events: none;
}

/* ---------- Hiệu ứng ---------- */
.splash-enter-active { transition: transform 0.9s cubic-bezier(0.22, 1, 0.36, 1), opacity 0.6s; }
.splash-leave-active { transition: transform 0.4s ease-in, opacity 0.4s; }
.splash-enter-from, .splash-leave-to { transform: translateY(100%); opacity: 0; }
.fade-enter-active, .fade-leave-active { transition: opacity 0.7s; }
.fade-enter-from, .fade-leave-to { opacity: 0; }

/* ly: mỗi vị một kiểu (khai báo bằng effect trong flavors.js). Cốc cũ đi ra theo kiểu của vị mới */
.rise-enter-active, .swirl-enter-active, .drop-enter-active, .glide-enter-active {
  transition: transform 0.95s cubic-bezier(0.34, 1.3, 0.64, 1) 0.15s, opacity 0.6s ease 0.15s;
}
.rise-leave-active, .swirl-leave-active, .drop-leave-active, .glide-leave-active {
  transition: transform 0.4s ease-in, opacity 0.35s ease-in;
}
.rise-enter-from, .swirl-enter-from, .drop-enter-from, .glide-enter-from,
.rise-leave-to, .swirl-leave-to, .drop-leave-to, .glide-leave-to { opacity: 0; }

/* trồi lên từ dưới */
.rise-enter-from { transform: translateY(45vh); }
.rise-leave-to { transform: translateY(20vh) scale(0.8); }
/* xoay nhẹ và nở ra */
.swirl-enter-from { transform: scale(0.55) rotate(-30deg); }
.swirl-leave-to { transform: scale(1.15) rotate(18deg); }
/* thả từ trên xuống, nhún một cái */
.drop-enter-from { transform: translateY(-40vh); }
.drop-leave-to { transform: translateY(25vh); }
/* lướt ngang từ phải sang, hơi nghiêng */
.glide-enter-from { transform: translateX(35vw) rotate(12deg); }
.glide-leave-to { transform: translateX(-20vw) rotate(-10deg); }

/* đế: cũng đi từ dưới lên, nhưng chậm và êm hơn cốc */
.base-enter-active { transition: transform 1.1s cubic-bezier(0.22, 1, 0.36, 1) 0.45s, opacity 0.5s ease 0.45s; }
.base-leave-active { transition: transform 0.35s ease-in, opacity 0.3s ease-in; }
.base-enter-from { transform: translateY(45vh); opacity: 0; }
.base-leave-to { transform: translateY(25vh); opacity: 0; }

/* chữ chạy từ hai bên */
.from-left-enter-active, .from-right-enter-active { transition: transform 0.7s cubic-bezier(0.22, 1, 0.36, 1) 0.2s, opacity 0.5s 0.2s; }
.from-left-leave-active, .from-right-leave-active { transition: transform 0.35s ease-in, opacity 0.35s ease-in; }
.from-left-enter-from, .from-left-leave-to { transform: translateX(-60vw); opacity: 0; }
.from-right-enter-from, .from-right-leave-to { transform: translateX(60vw); opacity: 0; }


/* điện thoại: chữ trên, ly giữa, chữ dưới */
@media (max-width: 700px) {
  .hero { grid-template-columns: 1fr; justify-items: center; align-content: center; }
  .left { justify-items: end; }
.right { justify-items: start; }
  h1 { font-size: 3.5rem; translate: none; }
  /* chừa chỗ dưới cốc để cốc và đế không đè chữ phía dưới */
  .slot.cup { margin-bottom: 96px; }
  .cup-wrap.large { translate: 0 30px; }
  .left, .right { justify-items: center; }
  footer { justify-content: center; padding: 16px 12px; }
  nav { gap: 4px; }
  .thumb { width: 48px; }
}

/* người tắt hiệu ứng chuyển động trong Windows thì chỉ đổi mờ */
@media (prefers-reduced-motion: reduce) {
  .rise-enter-from, .rise-leave-to, .swirl-enter-from, .swirl-leave-to,
  .drop-enter-from, .drop-leave-to, .glide-enter-from, .glide-leave-to,
  .from-left-enter-from, .from-left-leave-to,
  .from-right-enter-from, .from-right-leave-to { transform: none; }
  .splash-enter-from, .splash-leave-to { transform: none; }
  .base-enter-from, .base-leave-to { transform: none; }
  .cup-base, .cup-wrap > * { animation: none; }
}

/* màn hẹp: phiếu nằm ngay trên thẻ đặt hàng, không đè chữ */
@media (max-width: 900px) {
  .order-ticket { position: relative; top: auto; right: auto; align-self: center; }
}

/* chừa chỗ cho menu 2 dòng */
@media (max-width: 900px) {
  .hero { padding-top: 128px; }
}
</style>
