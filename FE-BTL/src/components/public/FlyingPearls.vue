<script setup>
/**
 * Trân châu nổ tung từ miệng cốc rồi bồng bềnh xung quanh, vị nào cũng vậy.
 * Cha đặt :key theo vị, nên đổi vị là animation chạy lại từ đầu.
 */
defineProps({
  flavor: { type: Object, required: true },
})

// [ngang %, dọc %, kích thước px] - chỗ viên trân châu dừng lại
const spots = [
  [9, 17, 76], [90, 23, 98], [3, 61, 90], [76, 66, 66],
  [64, 16, 38], [24, 66, 22], [39, 17, 18], [95, 45, 26],
  [33, 31, 15], [70, 33, 20], [5, 45, 17], [80, 80, 34],
  [58, 21, 13], [25, 35, 26],
]
</script>

<template>
  <div class="pearls">
    <span
      v-for="([x, y, size], i) in spots"
      :key="i"
      :style="{
        '--x': `${x}%`,
        '--y': `${y}%`,
        '--i': i,
        '--size': size,
        background: flavor.pearl ? `url(${flavor.pearl}) center / contain no-repeat` : flavor.topping,
      }"
    />
  </div>
</template>

<style scoped>
.pearls {
  /* miệng cốc: nơi trân châu bung ra */
  --cup-x: 50%;
  --cup-y: 22%;
  --start: 0.55s; /* đợi cốc nhảy lên tới nơi rồi mới bung */
  position: absolute;
  inset: 0;
  pointer-events: none;
}
span {
  position: absolute;
  left: var(--x);
  top: var(--y);
  width: calc(var(--size) * 1px);
  height: calc(var(--size) * 1px);
  border-radius: 50%;
  /* 2 animation: nổ tung ra (1 lần), sau đó bồng bềnh (lặp mãi) */
  animation:
    explode 0.8s cubic-bezier(0.17, 1.35, 0.4, 1) calc(var(--start) + var(--i) * 0.015s) both,
    float 4s ease-in-out calc(1.8s + var(--i) * 0.1s) infinite alternate;
}
@keyframes explode {
  from { left: var(--cup-x); top: var(--cup-y); scale: 0; }
}

@keyframes float {
  to { translate: 0 -24px; }
}

/* điện thoại: cốc nằm thấp hơn, bớt viên cho đỡ rối */
@media (max-width: 700px) {
  .pearls { --cup-y: 36%; }
  span { width: calc(var(--size) * 0.6px); height: calc(var(--size) * 0.6px); }
  span:nth-child(n + 8) { display: none; }
}

@media (prefers-reduced-motion: reduce) {
  span { animation: none; }
}
</style>
