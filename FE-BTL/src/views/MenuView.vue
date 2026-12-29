<script setup>
/**
 * Trang giới thiệu menu. Hiệu ứng dùng <Transition> có sẵn của Vue + CSS:
 * đổi :key -> Vue cho phần tử cũ chạy "leave", phần tử mới chạy "enter".
 */
import { computed, onMounted, onUnmounted, ref } from 'vue'
import DrinkCup from '@/components/DrinkCup.vue'
import { flavors } from '@/data/flavors'
import { formatMoney } from '@/utils'
import '@fontsource/baloo-2/800.css'

const index = ref(0)
const flavor = computed(() => flavors[index.value])

function select(i) {
  index.value = (i + flavors.length) % flavors.length
}

// đổi vị bằng phím mũi tên
function onKey(e) {
  if (e.key === 'ArrowRight') select(index.value + 1)
  if (e.key === 'ArrowLeft') select(index.value - 1)
}
onMounted(() => window.addEventListener('keydown', onKey))
onUnmounted(() => window.removeEventListener('keydown', onKey))
</script>

<template>
  <v-main>
    <div class="stage">
      <!-- nền: các lớp mờ dần vào nhau -->
      <Transition name="fade">
        <div
          :key="flavor.id"
          class="background"
          :style="{ background: `radial-gradient(circle at 50% 45%, ${flavor.background[0]}, ${flavor.background[1]})` }"
        />
      </Transition>

      <header>
        <span class="brand">Chuỗi Trà Sữa</span>
        <v-btn :to="{ name: 'login' }" variant="outlined" rounded="pill" color="white">Đăng nhập</v-btn>
      </header>

      <section class="hero">
        <div class="slot left">
          <Transition name="from-left">
            <h1 :key="flavor.id">{{ flavor.words[0] }}</h1>
          </Transition>
        </div>

        <div class="slot cup">
          <Transition name="jump">
            <div :key="flavor.id" class="cup-wrap">
              <DrinkCup :drink="flavor.drink" :topping="flavor.topping" />
            </div>
          </Transition>
        </div>

        <div class="slot right">
          <Transition name="from-right">
            <h1 :key="flavor.id">{{ flavor.words[1] }}</h1>
          </Transition>
        </div>
      </section>

      <!-- topping bay quanh -->
      <Transition name="fade">
        <div :key="flavor.id" class="bits">
          <span v-for="n in 6" :key="n" :class="`bit bit-${n}`" :style="{ background: flavor.topping }" />
        </div>
      </Transition>

      <footer>
        <div class="info">
          <Transition name="rise" mode="out-in">
            <div :key="flavor.id">
              <strong>{{ flavor.name }}</strong>
              <p>{{ flavor.description }}</p>
              <span class="price">{{ formatMoney(flavor.price) }}</span>
            </div>
          </Transition>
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
            <DrinkCup :drink="f.drink" :topping="f.topping" />
          </button>
          <v-btn icon="mdi-chevron-right" variant="text" color="white" title="Vị sau" @click="select(index + 1)" />
        </nav>
      </footer>
    </div>
  </v-main>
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

header, footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 16px;
  padding: 20px 32px;
  position: relative;
  z-index: 1;
}
.brand { font-size: 1.6rem; }

/* 3 cột: chữ - ly - chữ */
.hero {
  flex: 1;
  display: grid;
  grid-template-columns: 1fr auto 1fr;
  align-items: center;
  gap: 2vw;
}
/* phần tử cũ và mới nằm chồng cùng 1 ô nên không bị nhảy layout */
.slot { display: grid; }
.slot > * { grid-area: 1 / 1; }
.left { justify-items: end; }
.right { justify-items: start; }
h1 {
  font-size: clamp(2.4rem, 8.5vw, 8.5rem);
  line-height: 1.3;
  white-space: nowrap;
  text-shadow: 0 8px 30px rgba(0, 0, 0, 0.3);
}
.cup-wrap {
  width: clamp(150px, 22vw, 300px);
  filter: drop-shadow(0 24px 24px rgba(0, 0, 0, 0.4));
}

.bits { position: absolute; inset: 0; z-index: -1; pointer-events: none; }
.bit {
  position: absolute;
  width: 26px;
  height: 26px;
  border-radius: 50%;
  animation: float 4s ease-in-out infinite alternate;
}
.bit-1 { top: 18%; left: 12%; }
.bit-2 { top: 26%; right: 10%; width: 40px; height: 40px; animation-delay: -1s; }
.bit-3 { top: 68%; left: 24%; width: 18px; height: 18px; animation-delay: -2s; }
.bit-4 { top: 64%; right: 22%; animation-delay: -3s; }
.bit-5 { top: 14%; left: 38%; width: 14px; height: 14px; animation-delay: -1.5s; }
.bit-6 { top: 48%; right: 5%; width: 16px; height: 16px; animation-delay: -2.5s; }
@keyframes float { to { translate: 0 -28px; } }

.info {
  width: min(340px, 100%);
  min-height: 150px;
  padding: 16px 20px;
  border-radius: 20px;
  background: rgba(255, 255, 255, 0.14);
  backdrop-filter: blur(8px);
}
.info strong { font-size: 1.3rem; }
.info p { font-family: sans-serif; font-size: 0.9rem; margin: 4px 0; }
.price { font-size: 1.5rem; }

nav { display: flex; align-items: center; gap: 8px; }
.thumb {
  width: 56px;
  padding: 6px;
  border-radius: 16px;
  border: 2px solid transparent;
  background: rgba(255, 255, 255, 0.08);
  cursor: pointer;
  transition: 0.3s;
}
.thumb.active { border-color: #fff4de; background: rgba(255, 255, 255, 0.18); translate: 0 -8px; }

/* ---------- Hiệu ứng ---------- */
.fade-enter-active, .fade-leave-active { transition: opacity 0.7s; }
.fade-enter-from, .fade-leave-to { opacity: 0; }

/* ly: cái cũ thu nhỏ rơi xuống, cái mới nhảy từ dưới lên (nảy quá đà rồi về) */
.jump-enter-active { transition: transform 0.8s cubic-bezier(0.34, 1.56, 0.64, 1) 0.15s, opacity 0.3s 0.15s; }
.jump-leave-active { transition: transform 0.4s ease-in, opacity 0.4s ease-in; }
.jump-enter-from { transform: translateY(80vh) rotate(12deg); opacity: 0; }
.jump-leave-to { transform: translateY(35vh) scale(0.3) rotate(-12deg); opacity: 0; }

/* chữ chạy từ hai bên */
.from-left-enter-active, .from-right-enter-active { transition: transform 0.7s cubic-bezier(0.22, 1, 0.36, 1) 0.2s, opacity 0.5s 0.2s; }
.from-left-leave-active, .from-right-leave-active { transition: transform 0.35s ease-in, opacity 0.35s ease-in; }
.from-left-enter-from, .from-left-leave-to { transform: translateX(-60vw); opacity: 0; }
.from-right-enter-from, .from-right-leave-to { transform: translateX(60vw); opacity: 0; }

.rise-enter-active, .rise-leave-active { transition: 0.25s; }
.rise-enter-from, .rise-leave-to { transform: translateY(16px); opacity: 0; }

/* điện thoại: chữ trên, ly giữa, chữ dưới */
@media (max-width: 700px) {
  .hero { grid-template-columns: 1fr; justify-items: center; align-content: center; }
  .left, .right { justify-items: center; }
  h1 { font-size: 3.5rem; }
  footer { justify-content: center; padding: 16px 12px; }
  nav { gap: 4px; }
  .thumb { width: 48px; }
}

/* người tắt hiệu ứng chuyển động trong Windows thì chỉ đổi mờ */
@media (prefers-reduced-motion: reduce) {
  .jump-enter-from, .jump-leave-to,
  .from-left-enter-from, .from-left-leave-to,
  .from-right-enter-from, .from-right-leave-to { transform: none; }
  .bit { animation: none; }
}
</style>
