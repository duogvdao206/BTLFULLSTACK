<script setup>
    import { students } from '@/data/students.js'
    import { useRouter } from 'vue-router'
    const router = useRouter()
</script>
<template>
    <h2>Danh Sách Sinh Viên</h2>
    <button @click="router.push('/students/add')">Thêm Sinh Viên</button>
    <table>
        <thead>
            <tr>
                <th>Mã Sinh Viên</th>
                <th>Tên</th>
                <th>Tuổi</th>
            </tr>
        </thead>
        <tbody>
            <tr v-for="student in students" :key="student.id">
                <td>{{ student.id }}</td>
                <td>{{ student.name }}</td>
                <td>{{ student.age }}</td>
                <td><RouterLink :to="`/students/${student.id}`">Chi tiết</RouterLink></td>
            </tr>
        </tbody>
    </table>
</template>