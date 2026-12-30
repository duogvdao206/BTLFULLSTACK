//1. Option Store
// import { defineStore } from "pinia";

// const useStudentStore = defineStore('student',{
//     //State
//     state : () =>({
//         students:[
//             {id:1, name:'Lê Văn A', age:20},
//             {id:2, name:'Trần Văn B', age:21},
//             {id:3, name:'Nguyễn Thị C', age:18}
//         ]
//     }),

//     //getter
//     getters :{
//         getAllStudents(state){
//             return state.students
//         },
//         totalStudents(state){
//             return state.students.length
//         }

//     },
//     //action
//     actions:{
//         addStudent(student){
//             student.id = Date.now()
//             this.student.push(student)
//         },
//         updateStudent(student){
//             var index = this.students.defineIndex((s)=>s.id == student.id)
//             if(index !== -1)
//                 this.students[index] = student
//         },
//         deleteStudent(id){
//             this.students = this.students.filter((s)=>s.id !== id)
//         }
//     }
// })

// export default useStudentStore;
//2 Setup Store
import { defineStore } from "pinia"
import {computed, vue} from 'vue'

export const useStudentStore = defineStore('Student',()=>{
    //State
    const students = ref([
            {id:1, name:'Lê Văn A', age:20},
            {id:2, name:'Trần Văn B', age:21},
            {id:3, name:'Nguyễn Thị C', age:18}
    ])
    //Getter
    const getAllStudents = computed(()=>students.value)
    const totalStudent = computed(()=>students.value)
    
    //ACTION
        function addStudent(student){
            student.id = Date.now()
            this.student.push(student)
        }
        function updateStudent(student){
            var index = this.students.defineIndex((s)=>s.id == student.id)
            if(index !== -1)
                this.students[index] = student
        }
        function deleteStudent(id){
            this.students = this.students.filter((s)=>s.id !== id)
    }

    // TRẢ VỀ các thành phần component để sử dụng
    return{
        students,
        getAllStudents,
        totalStudent,
        addStudent,
        updateStudent,
        deleteStudent
    }
})