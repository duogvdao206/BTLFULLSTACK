<script setup>
import Counter from './components/Counter.vue'
import { ref } from 'vue'
const show = ref(true)
</script>
<template>
  <div>
    <h2>Component Cha</h2>
    <button @click="show = !show">Ẩn hiện component con</button>
    <Counter v-if="show"></Counter>
  </div>
</template>
