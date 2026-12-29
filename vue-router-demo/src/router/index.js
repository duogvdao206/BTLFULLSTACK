import { createRouter, createWebHistory } from 'vue-router'
import About from '../views/About.vue'
import Home from '../views/Home.vue'
import Students from '../views/Students.vue'
import StudentDetail from '../views/StudentDetail.vue'
import StudentAdd from '../views/StudentAdd.vue'

const routes = [
    { path: '/', name: 'home', component: Home },
    { path: '/about', name: 'about', component: About },
    { path: '/students', name: 'students', component: Students },
    { path: '/students/:id', name: 'student-detail', component: StudentDetail },
    { path: '/students/add', name: 'student-add', component: StudentAdd }
  ]
// Tạo đối tượng router
const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router