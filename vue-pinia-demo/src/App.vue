<script setup>
  import {ref} from 'vue'
</script>
<template>
  <button @click="showMenu = !showMenu">Menu</button>
  <Transition name="slide">
    <div v-if = "showMenu" class="menu">
      <ul>
        <li>Trang chủ</li>
        <li>Sản phẩm</li>
        <li>Gioi thieu</li>
        <li>Lien he</li>
      </ul>
    </div>
  </Transition>
</template>
<style scoped>
.menu{
  background-color: aqua;
  padding: 15px;
  margin-top: 10px;
}
.slide-enter-from,
.slide-live-to{
  transform: translateY(-20px)
}

.slide-enter-active,
.slide-lever-active{
  transition: all 1.5s ease;
}
</style>