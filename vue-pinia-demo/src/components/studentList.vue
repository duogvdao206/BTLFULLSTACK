<script setup>
import {useStudentStore} from 'Store/studentStore'

const studentStore = useStudentStore()
function deleteStudent(id){
    studentStore.deleteStudent(id)
}
</script>
<template>
    <div class="container mt-4">
        <h3>Danh sách sinh viên</h3>
        <p>Tổng số: {{ studentStore.totalStudents }}</p>
        <table class="table table-borderd">
            <thead>
                <tr>
                    <th>Mã sinh viên</th>
                    <th>Họ tên</th>
                    <th>Tuổi</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="s in studentStore.students" :key ="s.id">
                    <td>{{ s.id }}</td>
                    <td>{{ s.name }}</td>
                    <td>{{ s.age }}</td>
                    <td>
                        <button class="btn btn-warning btn-sm me-2">Sửa</button>
                        <button @click="deleteStudent(s.id)" class="btn btn=danger btn sm">Xóa</button>
                    </td>
                </tr>
            </tbody>

        </table>
    </div>
</template>