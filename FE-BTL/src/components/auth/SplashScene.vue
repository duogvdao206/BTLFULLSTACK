<script setup>
/**
 * Poster trà sữa của trang đăng nhập: 2 cốc (to, nhỏ, xoè như cầm bài) rơi xuống, sữa bắn lên phía sau,
 * trân châu văng ra, đá rơi theo, rồi tất cả đứng yên. Chỉ dùng CSS animation.
 * Kiểu viết: style mặc định là vị trí cuối, @keyframes chỉ mô tả lúc bắt đầu.
 */
// trân châu văng ra từ 2 cốc: [ngang %, dọc %, cỡ % theo bề ngang cảnh, ảnh]
const black = '/images/tran-chau.png'
const green = '/images/tran-chau-matcha.png'
const pearls = [
  [6, 18, 6, black], [-1, 36, 4.5, black], [54, 9, 4.5, black],
  [75, 12, 6, green], [91, 23, 7.5, green], [99, 43, 5, green], [68, 20, 4, green],
]
// đá ở đáy: [ngang %, dọc %, cỡ %, ảnh, nghiêng]
const cubes = [
  [-9, 74, 16, 1, -18],
  [95, 72, 16, 3, 22],
]
// lá: [ngang %, dọc %, cỡ %, góc]
const leaves = [
  [-6, 27, 15, -35], [96, 55, 14, 40], [-3, 66, 11, 25], [91, 4, 12, 130],
]
</script>

<template>
  <div class="poster" aria-hidden="true">
    <svg width="0" height="0" class="defs">
      <symbol id="leaf" viewBox="0 0 100 60">
        <path d="M2 34 C22 2 68 -2 98 22 C74 58 32 66 2 34 Z" fill="#6fae2e" />
        <path d="M2 34 C30 26 66 18 98 22 C74 58 32 66 2 34 Z" fill="#8fc93f" />
        <path d="M6 34 Q48 30 92 23 M34 31 l12 -14 M55 28 l12 -13 M36 32 l14 13 M58 28 l12 12" fill="none" stroke="#e3f7b8" stroke-width="1.6" stroke-linecap="round" />
      </symbol>
    </svg>

    <svg v-for="([x, y, size, angle], i) in leaves" :key="`leaf-${i}`" class="leaf" :style="{ left: `${x}%`, top: `${y}%`, width: `${size}%`, rotate: `${angle}deg`, '--i': i }">
      <use href="#leaf" />
    </svg>

    <img class="crown" src="/images/tia-sua.webp" alt="" />

    <img class="cup small" src="/images/matcha-ly.webp" alt="" />
    <img class="cup big" src="/images/duong-den-ly.webp" alt="" />

    <img
      v-for="([x, y, size, image], i) in pearls"
      :key="`pearl-${i}`"
      class="pearl"
      :src="image"
      :style="{ '--x': `${x}%`, '--y': `${y}%`, width: `${size}%`, '--i': i }"
      alt=""
    />

    <img class="wave" src="/images/duong-den-song.webp" alt="" />

    <img class="base big" src="/images/duong-den-de.webp" alt="" />
    <img class="base small" src="/images/matcha-de.webp" alt="" />

    <img
      v-for="([x, y, size, image, tilt], i) in cubes"
      :key="`ice-${i}`"
      class="cube"
      :src="`/images/da-${image}.webp`"
      :style="{ left: `${x}%`, top: `${y}%`, width: `${size}%`, rotate: `${tilt}deg`, '--i': i }"
      alt=""
    />
  </div>
</template>

<style scoped>
.poster {
  /* cảnh giữ đúng tỉ lệ nên mọi vị trí tính theo % đều khớp nhau ở mọi màn hình */
  width: min(48vw, 80vh, 740px);
  aspect-ratio: 5 / 6;
  position: relative;
  flex-shrink: 0;
  container-type: inline-size;
  --hit: 0.75s; /* lúc cốc chạm dòng sữa */
}
.defs { position: absolute; }
img, .leaf { position: absolute; pointer-events: none; }

/* ---------- 2 cốc: chụm đáy, ngả sang 2 bên, cốc to đứng trước ---------- */
.cup { bottom: 7%; transform-origin: 50% 100%; }
.cup.big { height: 76%; left: 19%; z-index: 3; rotate: -11deg; animation: plunge 1.7s ease-in 0.15s both; }
.cup.small { height: 60%; left: 35%; z-index: 2; rotate: 17deg; animation: plunge 1.7s ease-in 0.35s both; }
/* rơi xuống, lún sâu, nổi lên, nhấp nhô nhỏ dần */
@keyframes plunge {
  0% { translate: 0 -125vh; }
  36% { translate: 0 9%; animation-timing-function: ease-out; }
  54% { translate: 0 -5%; animation-timing-function: ease-in-out; }
  70% { translate: 0 2.5%; animation-timing-function: ease-in-out; }
  85% { translate: 0 -1%; animation-timing-function: ease-in-out; }
  100% { translate: 0 0; }
}

/* ---------- sữa ---------- */
.wave {
  left: -20%;
  bottom: -2%;
  width: 140%;
  z-index: 1; /* sữa nằm sau cốc để thấy trọn cốc */
  transform-origin: 50% 100%;
  /* mờ 2 bên và đáy để không lộ mép ảnh */
  mask-image: linear-gradient(90deg, transparent, #000 14%, #000 86%, transparent), linear-gradient(to top, transparent, #000 16%);
  mask-composite: intersect;
  animation: surge 1.6s cubic-bezier(0.3, 1.4, 0.5, 1) var(--hit) both;
}
@keyframes surge { from { scale: 1 0.25; translate: 0 30%; opacity: 0; } }

/* tia sữa bắn lên phía sau cốc nhỏ, viền mờ dần cho khỏi lộ mép ảnh */
.crown {
  right: 0;
  top: 24%;
  width: 46%;
  z-index: 1;
  rotate: 12deg;
  opacity: 0.85;
  mask-image: radial-gradient(closest-side, #000 55%, transparent);
  transform-origin: 40% 100%;
  animation: burst 0.9s cubic-bezier(0.2, 1.5, 0.4, 1) calc(var(--hit) + 0.05s) both;
}
@keyframes burst { from { scale: 0; opacity: 0; } }

/* ---------- trân châu: từ miệng cốc phải văng ra chỗ của mình ---------- */
.pearl {
  left: var(--x);
  top: var(--y);
  z-index: 2;
  animation: fling 1s cubic-bezier(0.15, 0.9, 0.35, 1.15) calc(var(--hit) + var(--i) * 0.04s) both;
}
@keyframes fling { from { left: 52%; top: 35%; scale: 0.3; opacity: 0; rotate: -200deg; } }

/* ---------- đế che đáy cốc: trồi lên sau khi cốc đã tới nơi ---------- */
.base { z-index: 4; animation: base-up 1s cubic-bezier(0.22, 1, 0.36, 1) calc(var(--hit) + 0.15s) both; }
.base.big { width: 56%; left: 4%; bottom: -1%; }
.base.small { width: 50%; left: 49%; bottom: 0; animation-delay: calc(var(--hit) + 0.35s); }
@keyframes base-up { from { translate: 0 60%; opacity: 0; } }

/* ---------- đá và lá ---------- */
.cube { z-index: 5; animation: ice-fall 0.9s cubic-bezier(0.3, 1.4, 0.5, 1) calc(var(--hit) + 0.3s + var(--i) * 0.18s) both; }
@keyframes ice-fall { from { translate: 0 -90vh; opacity: 0; } }
.leaf { z-index: 2; aspect-ratio: 5 / 3; animation: leaf-in 1.4s cubic-bezier(0.22, 1, 0.36, 1) calc(var(--hit) + var(--i) * 0.1s) both; }
@keyframes leaf-in { from { translate: 0 -60px; rotate: 0deg; opacity: 0; } }

@media (max-width: 899px) {
  .poster { width: min(78vw, 36vh); }
}

@media (prefers-reduced-motion: reduce) {
  .poster * { animation: none !important; }
}
</style>
