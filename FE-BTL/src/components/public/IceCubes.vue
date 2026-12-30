<script setup>
/**
 * Đá lạnh rơi xuống quanh cốc. Vị trí ngẫu nhiên nhưng chỉ trong các "vùng" định sẵn,
 * nên lần nào cũng khác mà vẫn không che chữ, cốc và thẻ đặt hàng.
 * Cha đặt :key theo vị, nên mỗi lần đổi vị component tạo lại = xếp đá kiểu mới.
 * Số viên hiện ra theo lượng đá khách chọn (prop level).
 */
import { ICE_LEVELS } from '@/data/menu'

const props = defineProps({ level: { type: String, required: true } })

// số viên ứng với từng mức trong ICE_LEVELS: không / ít / vừa / nhiều
const COUNTS = [0, 3, 5, 8]
// thứ tự giữ lại khi bớt đá (số là vị trí trong zones), để đá còn lại vẫn cân hai bên
const PRIORITY = [0, 5, 2, 1, 4, 3, 6, 7]
const visible = (i) => PRIORITY.indexOf(i) < COUNTS[ICE_LEVELS.indexOf(props.level)]

const images = [1, 2, 3, 4].map((n) => `/images/da-${n}.webp`)

// [ngang từ, ngang đến, dọc từ, dọc đến, rộng từ, rộng đến] - vị trí tính bằng %, rộng tính bằng px
const zones = [
  [16, 20, 13, 17, 140, 165], // trên trái: to
  [73, 78, 13, 18, 75, 90], // trên phải: vừa
  [24, 27, 62, 64, 130, 150], // cạnh đáy cốc, bên trái: to
  [63, 66, 66, 70, 60, 75], // cạnh đáy cốc, bên phải: nhỏ
  [2, 5, 28, 31, 70, 85], // mép trái: vừa
  [83, 86, 55, 61, 140, 165], // mép phải: to
  [28, 31, 21, 25, 40, 50], // viên vụn
  [67, 70, 28, 31, 42, 52], // viên vụn
]

const random = (from, to) => from + Math.random() * (to - from)
const shuffle = (list) => list.map((v) => [Math.random(), v]).sort((a, b) => a[0] - b[0]).map((p) => p[1])

// đủ cả 4 hình, mỗi hình dùng 2 lần, rồi xáo trộn
const picked = shuffle([...images, ...images])

const cubes = zones.map(([x1, x2, y1, y2, w1, w2], i) => ({
  src: picked[i],
  style: {
    left: `${random(x1, x2)}%`,
    top: `${random(y1, y2)}%`,
    '--w': random(w1, w2),
    '--tilt': `${random(-25, 25)}deg`,
    '--delay': `${random(0.3, 0.8)}s`,
    '--speed': `${random(3.5, 5.5)}s`,
  },
}))
</script>

<template>
  <div class="ice">
    <img
      v-for="(cube, i) in cubes"
      :key="i"
      :src="cube.src"
      :style="cube.style"
      :class="{ off: !visible(i) }"
      alt=""
    />
  </div>
</template>

<style scoped>
.ice {
  position: absolute;
  inset: 0;
  pointer-events: none;
}
img {
  position: absolute;
  width: min(calc(var(--w) * 1px), calc(var(--w) * 0.075vw)); /* màn hẹp thì đá nhỏ lại */
  rotate: var(--tilt);
  transition: opacity 0.45s, scale 0.45s;
  /* rơi xuống (1 lần), sau đó lắc lư (lặp mãi) */
  animation:
    drop 0.9s cubic-bezier(0.3, 1.3, 0.5, 1) var(--delay) both,
    bob var(--speed) ease-in-out calc(var(--delay) + 0.9s) infinite alternate;
}
.off { opacity: 0; scale: 0.3; }
@keyframes drop {
  from { translate: 0 -55vh; rotate: calc(var(--tilt) - 140deg); opacity: 0; }
}
@keyframes bob {
  to { translate: 0 14px; rotate: calc(var(--tilt) + 9deg); }
}

/* điện thoại: chỉ giữ 2 viên trên và viên mép phải, to hơn một chút */
@media (max-width: 700px) {
  img { width: calc(var(--w) * 0.55px); }
  img:not(:nth-child(-n + 2), :nth-child(6)) { display: none; }
}

@media (prefers-reduced-motion: reduce) {
  img { animation: none; }
}
</style>
