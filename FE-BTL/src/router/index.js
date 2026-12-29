import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import DefaultLayout from '@/layouts/DefaultLayout.vue'

// Thêm trang mới: thêm 1 dòng ở đây. Có "title" + "icon" thì tự hiện trên menu.
export const menuRoutes = [
  {
    path: '', name: 'dashboard', component: () => import('@/views/DashboardView.vue'),
    meta: { title: 'Tổng quan', icon: 'mdi-view-dashboard' },
  },
  {
    path: 'branches', name: 'branches', component: () => import('@/views/BranchesView.vue'),
    meta: { title: 'Chi nhánh', icon: 'mdi-store' },
  },
  {
    path: 'ingredients', name: 'ingredients', component: () => import('@/views/IngredientsView.vue'),
    meta: { title: 'Nguyên liệu', icon: 'mdi-leaf' },
  },
  {
    path: 'products', name: 'products', component: () => import('@/views/ProductsView.vue'),
    meta: { title: 'Sản phẩm & công thức', icon: 'mdi-cup' },
  },
  {
    path: 'revenue', name: 'revenue', component: () => import('@/views/RevenueView.vue'),
    meta: { title: 'Doanh thu', icon: 'mdi-chart-bar', roles: ['Admin', 'Manager'] },
  },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/login', name: 'login', component: () => import('@/views/LoginView.vue'), meta: { public: true } },
    { path: '/menu', name: 'menu', component: () => import('@/views/MenuView.vue'), meta: { public: true } },
    { path: '/', component: DefaultLayout, children: menuRoutes },
    { path: '/:pathMatch(.*)*', redirect: '/' },
  ],
})

// Chặn trang khi chưa đăng nhập hoặc không đủ quyền
router.beforeEach((to) => {
  const auth = useAuthStore()
  if (!to.meta.public && !auth.token) return { name: 'login', query: { redirect: to.fullPath } }
  if (to.meta.roles && !auth.hasRole(...to.meta.roles)) return { name: 'dashboard' }
})

export default router
