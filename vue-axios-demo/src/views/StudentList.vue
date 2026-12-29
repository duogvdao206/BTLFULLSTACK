<script setup>
    import { ref, onMounted } from 'vue';
    import { getStudents, deleteStudent, addStudent,getStudentById,updateStudent } from '../service/studentService';
    
    const students = ref([]);
    const student = ref({
        name: '',
        email: ''
    });
    // Get: lấy danh sách sinh viên
    async function fetchStudents() {
        try {
            const response = await getStudents();
            students.value = response.data;
        } catch (error) {
            console.log('Lỗi', error);
        }
    }
    //Post: thêm sinh viên
    async function saveStudent(){
        try {
            await addStudent(student.value);
            alert('Thêm sinh viên thành công');
            fetchStudents(); // Cập nhật lại danh sách sinh viên sau khi thêm
        }catch (error) {
            console.log('Lỗi', error);
        }
    }

    // Tự động lấy dữ liệu khi component được khởi tạo
    onMounted(()=> fetchStudents());
    // Xóa sinh viên
    async function removeStudent(id){
        if(confirm('Bạn có chắc chắn muốn xóa sinh viên này không?')) {
            try {
                await deleteStudent(id);
                students.value = students.value.filter((item) => item.id != id);
            } catch (error) {
                console.log('Lỗi', error);
            }
        }
    }
</script>
<template>
    <div class="container mt-4">
        <!-- Form thêm sinh viên -->
        <h2 class="mb-4">Danh sách sinh viên</h2>
        <div class="mb-4">
            <input class="form-control mb-2" v-model="student.name" placeholder="Tên sinh viên">
            <input class="form-control mb-2" v-model="student.email" placeholder="Email sinh viên">
            <button class="btn btn-primary me-2" @click="saveStudent">Lưu thông tin</button>
        </div>
        <!-- Hiển thị danh sách sinh viên -->
        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Tên</th>
                    <th>Email</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="student in students" :key="student.id">
                    <td>{{ student.id }}</td>
                    <td>{{ student.name }}</td>
                    <td>{{ student.email }}</td>
                    <td>
                        <button class="btn btn-warning btn-sm me-2">Sửa</button>
                        <button class="btn btn-danger btn-sm" @click="removeStudent(student.id)">Xóa</button>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>
