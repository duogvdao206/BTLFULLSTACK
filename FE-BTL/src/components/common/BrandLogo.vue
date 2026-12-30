<script setup>
// Logo + tên quán. Đổi tên thì sửa APP_NAME, mọi nơi dùng logo đổi theo.
const APP_NAME = 'MoMi Tea'
</script>

<template>
  <span class="logo">
    <img src="/logo.png" alt="" />
    {{ APP_NAME }}
  </span>
</template>

<style scoped>
.logo {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  font-family: 'Baloo 2', sans-serif;
  line-height: 1;
  white-space: nowrap;
}
img { width: 2.1em; height: 2.1em; }
</style>
