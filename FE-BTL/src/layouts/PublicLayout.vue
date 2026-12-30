<script setup>
// Giao diện cho khách: thanh trên cùng trong suốt nằm đè lên trang
import BrandLogo from '@/components/common/BrandLogo.vue'
import CartButton from '@/components/public/CartButton.vue'
import GlassNav from '@/components/public/GlassNav.vue'
import { useAuthStore } from '@/stores/auth'
import '@/styles/liquid.css'

const auth = useAuthStore()
</script>

<template>
  <v-main>
    <header>
      <router-link :to="{ name: 'home' }" class="brand"><BrandLogo /></router-link>

      <GlassNav />

      <div class="account">
        <CartButton />
        <v-btn v-if="!auth.token" :to="{ name: 'login' }" class="raised liquid" variant="flat" rounded="pill">Đăng nhập</v-btn>
        <!-- đã đăng nhập: bấm tên để quay lại trang quản lý hoặc đăng xuất -->
        <v-menu v-else :offset="8">
          <template #activator="{ props }">
            <v-btn v-bind="props" class="raised liquid" variant="flat" rounded="pill" append-icon="mdi-chevron-down">
              {{ auth.user?.fullName }}
            </v-btn>
          </template>
          <v-list class="glass-menu liquid" rounded="xl">
            <v-list-item v-if="auth.can('admin.access')" :to="{ name: 'dashboard' }" prepend-icon="mdi-view-dashboard" title="Trang quản lý" />
            <v-list-item prepend-icon="mdi-logout" title="Đăng xuất" @click="auth.logout()" />
          </v-list>
        </v-menu>
      </div>
    </header>

    <router-view />
  </v-main>
</template>

<style scoped>
/* 3 cột: logo - menu (chính giữa) - tài khoản */
header {
  position: absolute;
  inset: 0 0 auto 0;
  z-index: 5;
  display: grid;
  grid-template-columns: 1fr auto 1fr;
  align-items: center;
  gap: 16px;
  padding: 8px 32px;
  color: #fff4de;
}
header > :deep(.glass) { width: 310px; }
.brand { font-size: 1.15rem; font-weight: 300; letter-spacing: 1px; color: inherit; text-decoration: none; }
.account { justify-self: end; display: flex; align-items: center; gap: 10px; }

/* gạch mảnh dưới thanh top, mờ dần ở hai đầu */
header::after {
  content: '';
  position: absolute;
  inset: auto 32px 0 32px;
  height: 1px;
  transform: scaleY(0.5); /* mảnh bằng nửa 1px */
  background: linear-gradient(90deg, transparent, rgba(255, 244, 222, 0.3) 15% 85%, transparent);
}

/* nút tài khoản và menu xổ xuống (kiểu kính ở styles/liquid.css) */
.raised {
  height: 30px; /* nút thấp cho thanh top gọn */
  font-size: 0.8rem;
  font-weight: 500;
  transition: transform 0.2s;
}
.raised:hover { transform: translateY(-2px); }
.glass-menu { padding: 6px; --liquid-dim: 0.72; }
.glass-menu .v-list-item { border-radius: 14px; }

/* màn hình hẹp: logo + tài khoản ở trên, menu xuống dòng dưới */
@media (max-width: 900px) {
  header { grid-template-columns: 1fr auto; padding: 6px 12px; gap: 6px; }
  header::after { left: 12px; right: 12px; }
  header > :deep(.glass) { grid-row: 2; grid-column: 1 / -1; justify-self: center; width: min(310px, 100%); }
  .account { grid-row: 1; grid-column: 2; }
  .brand { font-size: 1.05rem; }
}
</style>

<style>
/* Trang khách: ẩn thanh cuộn (vẫn cuộn được). Trang dài có thanh cuộn, trang ngắn không, làm menu giật 7px khi chuyển trang */
html:has(.glass) { scrollbar-width: none; }
</style>
