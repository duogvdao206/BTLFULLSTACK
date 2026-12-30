<script setup>
    import {useStudentStore} from '@/stores/studentStore'
    import {ref} from 'vue'
    const studentStore = useStudentStore()
    const name = ref('')
    const age = ref('')
    function addStudent(){
        if(!name.value || !age.value){
            alert('Vui lòng nhập đầy đủ thông tin')
            return
        }
        useStudentStore.addStudent({
            name: name.value,
            age: Number(age.value)
        })

        name.value = ''
        age.value = ''
    }
</script>
<template>
    <div class="container">
        <div class="mb-3">
            <label for="">Tuổi</label>
            <input type="number" v-model="name" class="form-control">
        </div>
        <div class="mb-3">
            <label for="">Tuổi</label>
            <input type="number" v-model="age" class="form-control">
        </div>
        <button class="btn btn-primary" @click="addStudent">Thêm</button>
    </div>
</template>