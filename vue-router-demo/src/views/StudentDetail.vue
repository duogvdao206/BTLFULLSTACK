<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { students } from '@/data/students.js'
// Lấy tham số
const route = useRoute()
//Lấy thông tin của sinh viên theo id
const student = computed(() => {
  return students.value.find(s => s.id === Number(route.params.id))
})
</script>

<template>
  <h2>Chi tiết sinh viên</h2>
  <p>Mã sinh viên: {{ student.id }}</p>
  <p>Tên: {{ student.name }}</p>
  <p>Tuổi: {{ student.age }}</p>
</template>