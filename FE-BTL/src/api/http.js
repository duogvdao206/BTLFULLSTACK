import axios from 'axios'
import router from '@/router'
import { useAuthStore } from '@/stores/auth'

// Instance axios dùng chung cho toàn app
const http = axios.create({ baseURL: import.meta.env.VITE_API_URL, timeout: 15000 })

// Tự gắn token vào mỗi request
http.interceptors.request.use((config) => {
  const { token } = useAuthStore()
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// Token hết hạn -> về trang đăng nhập
http.interceptors.response.use(
  (response) => response,
  (error) => {
    const isLogin = error.config?.url === '/auth/login'
    if (error.response?.status === 401 && !isLogin) {
      useAuthStore().logout()
      router.push({ name: 'login' })
    }
    return Promise.reject(error)
  },
)

// Đổi lỗi từ BE thành câu thông báo
export function errorMessage(error) {
  const data = error.response?.data
  if (data?.errors) return Object.values(data.errors).flat().join(' ')
  if (data?.detail) return data.detail
  if (error.response?.status === 403) return 'Bạn không có quyền thực hiện thao tác này.'
  if (!error.response) return 'Không kết nối được máy chủ. BE đã chạy chưa?'
  return 'Có lỗi xảy ra, vui lòng thử lại.'
}

export default http
