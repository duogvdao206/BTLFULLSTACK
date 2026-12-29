<script setup>
import ComponentChild from './components/ComponentChild.vue';
import {ref} from 'vue'
const number = ref(10);
function thayDoiNumber(newValue,message){
  number.value = newValue;
  console.log(message);
}
</script>
<template>
  <div>
    <h1>Đây là component cha</h1>
    <ComponentChild :propNumber="number" @capNhatNumber="thayDoiNumber" />
  </div>
</template>
<style scoped>
</style>