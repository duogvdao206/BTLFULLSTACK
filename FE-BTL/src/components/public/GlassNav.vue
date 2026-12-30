<script setup>
// Thanh điều hướng "liquid glass". Thêm mục mới: thêm 1 dòng vào items.
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()

// Chỉ gồm trang cho khách. Nhân viên / admin đăng nhập xong tự được chuyển sang trang quản lý.
const items = [
  { name: 'home', label: 'Trang chủ' },
  { name: 'menu', label: 'Thực đơn' },
  { name: 'shops', label: 'Chi nhánh' },
]

const activeIndex = computed(() => items.findIndex((i) => i.name === route.name))
</script>

<template>
  <nav class="glass" :style="{ '--count': items.length, '--index': activeIndex }">
    <!-- miếng kính sáng trượt tới mục đang chọn -->
    <span v-show="activeIndex >= 0" class="indicator" />
    <router-link
      v-for="item in items"
      :key="item.name"
      :to="{ name: item.name }"
      :class="{ active: route.name === item.name }"
    >
      {{ item.label }}
    </router-link>
  </nav>
</template>

<style scoped>
.glass {
  --gap: 4px; /* khoảng cách từ viền tới các mục */
  position: relative;
  display: grid;
  grid-template-columns: repeat(var(--count), 1fr); /* các mục rộng bằng nhau */
  width: min(310px, 100%);
  padding: var(--gap);
  border-radius: 999px;
}

.indicator {
  position: absolute;
  top: var(--gap);
  bottom: var(--gap);
  left: var(--gap);
  width: calc((100% - 2 * var(--gap)) / var(--count));
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.2);
  box-shadow: inset 0 1px 0 rgba(255, 255, 255, 0.4), 0 2px 8px rgba(0, 0, 0, 0.12);
  translate: calc(var(--index) * 100%) 0;
  transition: translate 0.5s cubic-bezier(0.34, 1.4, 0.64, 1); /* nảy nhẹ */
}

a {
  position: relative; /* nằm trên miếng kính */
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 4px;
  padding: 4px;
  border-radius: 999px;
  font-family: 'Segoe UI', system-ui, sans-serif; /* dấu tiếng Việt rõ, không bị méo ở cỡ nhỏ */
  font-size: 0.86rem;
  font-weight: 500;
  line-height: 1.4;
  letter-spacing: 0.3px;
  white-space: nowrap;
  color: inherit;
  text-decoration: none;
  transition: color 0.3s, background 0.3s;
}
a:hover:not(.active) { background: rgba(255, 255, 255, 0.1); }
a.active { color: #fff; }

@media (prefers-reduced-motion: reduce) {
  .indicator { transition: none; }
}
</style>
