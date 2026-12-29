<script setup>
import { computed } from 'vue';
import { useStore } from 'vuex';

const store = useStore();
// Lấy danh sách sinh viên từ Vuex store
const students = computed(() => store.getters.getAllStudents)
//Lấy danh sách sinh viên có tuổi >=20 
const studentsOver20 = computed(() => 
    store.getters.getAllStudents.filter((student) => student.age >= 20))
//lấy ra tổng số sinh viên
const totalStudents = computed(() => store.getters.getStudentCount)
//Xóa sinh viên
function deleteStudent(id) {
        store.dispatch('deleteStudentAction', id);
    }
    //thêm sinh viên
    function addStudent(students) {
        const student = {
            id: Date.now(),
            name: 'student.name',
            age: 28
        }
        store.dispatch('addStudentAction', student);
    }
</script>
<template>
    <h2>Quản lý sinh viên</h2>
    <p>Tổng số sinh viên: {{ totalStudents }}</p>
    <button @click="addStudent">Thêm sinh viên</button>
    <table class="table table-bordered">
        <thead>
            <tr>
                <th>ID</th>
                <th>Tên</th>
                <th>Tuổi</th>
                <th>Thao tác</th>
            </tr>
        </thead>
        <tbody>
            <tr v-for="student in students" :key="student.id">
                <td>{{ student.id }}</td>
                <td>{{ student.name }}</td>
                <td>{{ student.age }}</td>
                <td>
                    <button>Xóa</button>
                    <button>Sửa</button>
                </td>
            </tr>
        </tbody>
    </table>

    <!--Danh sách sinh viên có tuổi lớn hơn 20-->
    <h3>Danh sách sinh viên có tuổi lớn hơn 20</h3>
    <li v-for="student in studentsOver20":key="student.id">
        {{ student.name }} - {{ student.age }} tuổi

    </li>
</template>