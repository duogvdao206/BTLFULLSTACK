import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import './assets/main.css'

const app = createApp(App)
//Đăng ký router với ứng dụng Vue
app.use(router)
app.mount('#app')

