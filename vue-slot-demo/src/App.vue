<script setup>
import BaseButton from './components/BaseButton.vue'
import MyCard from './components/MyCard.vue'
import StudentList from './components/StudentList.vue';

</script>
<template>
  <main>
    <BaseButton>Lưu thay đổi</BaseButton>
    <BaseButton>Hủy</BaseButton>
    <MyCard>
      <template #header>
        <h2>Thông tin sinh viên</h2>
      </template>
      <p>Họ và tên: Nguyễn Văn A</p>
      <p>Mã sinh viên: 123456</p>
      <template #footer>
        <button>Lưu thông tin</button>
      </template>
    </MyCard>
    <StudentList v-slot="{students}"> 
<table>
  <thead>
    <tr>
      <th>STT</th>
      <th>Họ và tên</th>
      <th>Mã sinh viên</th>
    </tr>
  </thead>
  <tbody>
    <tr v-for="student in students" :key="student.id">
      <td>{{ student.id }}</td>
      <td>{{ student.name }}</td>
      <td>{{ student.age }}</td>
    </tr>
  </tbody>
</table>
    </StudentList>

  </main>
</template>