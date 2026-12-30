import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import AdminLayout from '@/layouts/AdminLayout.vue'
import PublicLayout from '@/layouts/PublicLayout.vue'

// Trang quản lý (phải đăng nhập). Thêm trang mới: thêm 1 mục ở đây, tự hiện trên menu.
// permission: xem danh sách ở src/auth/permissions.js
export const menuRoutes = [
  {
    path: '', name: 'dashboard', component: () => import('@/views/admin/DashboardView.vue'),
    meta: { title: 'Tổng quan', icon: 'mdi-view-dashboard' },
  },
  {
    path: 'chi-nhanh', name: 'branches', component: () => import('@/views/admin/BranchesView.vue'),
    meta: { title: 'Chi nhánh', icon: 'mdi-store', permission: 'branches.view' },
  },
  {
    path: 'nguyen-lieu', name: 'ingredients', component: () => import('@/views/admin/IngredientsView.vue'),
    meta: { title: 'Nguyên liệu', icon: 'mdi-leaf', permission: 'ingredients.view' },
  },
  {
    path: 'san-pham', name: 'products', component: () => import('@/views/admin/ProductsView.vue'),
    meta: { title: 'Sản phẩm & công thức', icon: 'mdi-cup', permission: 'products.view' },
  },
  {
    path: 'doanh-thu', name: 'revenue', component: () => import('@/views/admin/RevenueView.vue'),
    meta: { title: 'Doanh thu', icon: 'mdi-chart-bar', permission: 'revenue.view' },
  },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  scrollBehavior: () => ({ top: 0 }),
  routes: [
    // Khu công khai: khách chưa đăng nhập vẫn xem được
    {
      path: '/', component: PublicLayout,
      children: [
        { path: '', name: 'home', component: () => import('@/views/public/HomeView.vue') },
        { path: 'thuc-don', name: 'menu', component: () => import('@/views/public/MenuBoardView.vue') },
        { path: 'chi-nhanh', name: 'shops', component: () => import('@/views/public/ShopsView.vue') },
      ],
    },
    // đăng nhập và đăng ký dùng chung 1 trang, đổi qua lại không chạy lại hiệu ứng
    { path: '/login', name: 'login', component: () => import('@/views/AuthView.vue') },
    { path: '/dang-ky', name: 'register', component: () => import('@/views/AuthView.vue') },
    // Khu quản lý: bắt buộc đăng nhập
    { path: '/quan-ly', component: AdminLayout, meta: { requiresAuth: true }, children: menuRoutes },
    { path: '/:pathMatch(.*)*', redirect: '/' },
  ],
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  if (to.meta.requiresAuth && !auth.token) return { name: 'login', query: { redirect: to.fullPath } }
  if (to.meta.requiresAuth && !auth.can('admin.access')) return { name: 'home' } // khách hàng
  if (to.meta.permission && !auth.can(to.meta.permission)) return { name: 'dashboard' }
  if ((to.name === 'login' || to.name === 'register') && auth.token) {
    return { name: auth.can('admin.access') ? 'dashboard' : 'home' }
  }
})

export default router
