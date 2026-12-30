<script setup>
// Giao diện cho khách: thanh trên cùng trong suốt nằm đè lên trang
import BrandLogo from '@/components/common/BrandLogo.vue'
import GlassNav from '@/components/public/GlassNav.vue'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
</script>

<template>
  <v-main>
    <header>
      <router-link :to="{ name: 'home' }" class="brand"><BrandLogo /></router-link>

      <GlassNav />

      <div class="account">
        <v-btn v-if="!auth.token" :to="{ name: 'login' }" class="raised" variant="flat" rounded="pill">Đăng nhập</v-btn>
        <!-- đã đăng nhập: bấm tên để quay lại trang quản lý hoặc đăng xuất -->
        <v-menu v-else>
          <template #activator="{ props }">
            <v-btn v-bind="props" class="raised" variant="flat" rounded="pill" append-icon="mdi-chevron-down">
              {{ auth.user?.fullName }}
            </v-btn>
          </template>
          <v-list>
            <v-list-item :to="{ name: 'dashboard' }" prepend-icon="mdi-view-dashboard" title="Trang quản lý" />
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
.account { justify-self: end; }

/* gạch mảnh dưới thanh top, mờ dần ở hai đầu */
header::after {
  content: '';
  position: absolute;
  inset: auto 32px 0 32px;
  height: 1px;
  transform: scaleY(0.5); /* mảnh bằng nửa 1px */
  background: linear-gradient(90deg, transparent, rgba(255, 244, 222, 0.3) 15% 85%, transparent);
}

/* nút đăng nhập nổi lên */
.raised {
  background: #fff8ec;
  height: 30px; /* nút thấp cho thanh top gọn */
  font-size: 0.8rem;
  color: #3d1c0e;
  font-weight: 500;
  box-shadow: 0 6px 18px rgba(0, 0, 0, 0.35), inset 0 -2px 4px rgba(0, 0, 0, 0.08);
  transition: transform 0.2s, box-shadow 0.2s;
}
.raised:hover {
  transform: translateY(-3px);
  box-shadow: 0 12px 26px rgba(0, 0, 0, 0.4), inset 0 -2px 4px rgba(0, 0, 0, 0.08);
}

/* màn hình hẹp: logo + tài khoản ở trên, menu xuống dòng dưới */
@media (max-width: 900px) {
  header { grid-template-columns: 1fr auto; padding: 6px 12px; gap: 6px; }
  header::after { left: 12px; right: 12px; }
  header > :deep(.glass) { grid-row: 2; grid-column: 1 / -1; justify-self: center; width: min(310px, 100%); }
  .account { grid-row: 1; grid-column: 2; }
  .brand { font-size: 1.05rem; }
}
</style>
