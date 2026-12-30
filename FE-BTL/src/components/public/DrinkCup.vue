<script setup>
// Ly trà sữa: có ảnh thật (image) thì dùng ảnh, chưa có thì tự vẽ bằng SVG theo màu
import { useId } from 'vue'

defineProps({
  drink: { type: Array, required: true }, // [màu trên, màu dưới]
  topping: { type: String, required: true },
  image: { type: String, default: null }, // ảnh cốc đã tách nền
  pearl: { type: String, default: null }, // ảnh 1 viên trân châu, không có thì vẽ chấm tròn
})

const gradientId = useId() // mỗi ly 1 id riêng, tránh trùng màu nhau

// vị trí các viên trân châu
const pearls = [
  [72, 300], [96, 306], [121, 301], [146, 307], [167, 298],
  [82, 280], [108, 284], [134, 281], [158, 277], [95, 262], [145, 258],
]
</script>

<template>
  <img v-if="image" :src="image" class="photo" alt="" />
  <svg v-else viewBox="0 0 240 350" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
    <defs>
      <linearGradient :id="gradientId" x1="0" y1="0" x2="0" y2="1">
        <stop offset="0" :stop-color="drink[0]" />
        <stop offset="1" :stop-color="drink[1]" />
      </linearGradient>
    </defs>

    <!-- ống hút -->
    <rect x="132" y="0" width="17" height="130" rx="7" :fill="topping" transform="rotate(12 140 65)" />

    <!-- nước -->
    <path d="M42 108 H198 L176 318 Q174 334 156 334 H84 Q66 334 64 318 Z" :fill="`url(#${gradientId})`" />
    <template v-for="([x, y], i) in pearls" :key="i">
      <image v-if="pearl" :href="pearl" :x="x - 13" :y="y - 13" width="26" height="26" />
      <circle v-else :cx="x" :cy="y" r="11" :fill="topping" />
    </template>

    <!-- lớp kem -->
    <path
      d="M42 108 C36 82 66 70 82 80 C86 52 126 44 140 66 C158 50 192 66 184 88 C204 88 206 108 198 112
         C182 128 170 108 156 122 C140 138 130 112 112 118 C96 140 84 110 68 120 C54 130 46 120 42 108 Z"
      fill="#fff8ec"
    />

    <!-- ánh sáng trên thành ly -->
    <path d="M62 135 L78 300" stroke="#fff" stroke-width="10" stroke-linecap="round" opacity="0.45" />
    <path d="M42 108 H198 L176 318 Q174 334 156 334 H84 Q66 334 64 318 Z" fill="none" stroke="#fff" stroke-width="3" opacity="0.5" />
  </svg>
</template>

<style scoped>
/* cùng khung với cốc vẽ (240x350) để đổi qua lại không bị nhảy layout */
.photo {
  display: block;
  width: 100%;
  aspect-ratio: 240 / 350;
  object-fit: contain;
  object-position: bottom;
}
</style>
