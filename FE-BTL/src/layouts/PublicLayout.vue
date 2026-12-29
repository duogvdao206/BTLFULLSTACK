<script setup>
// Giao diện cho khách: thanh trên cùng trong suốt nằm đè lên trang chủ
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
</script>

<template>
  <v-main>
    <header>
      <router-link :to="{ name: 'home' }" class="brand">Chuỗi Trà Sữa</router-link>

      <nav>
        <v-btn :to="{ name: 'menu' }" variant="text">Thực đơn</v-btn>
        <v-btn :to="{ name: 'shops' }" variant="text">Chi nhánh</v-btn>
        <!-- Chưa đăng nhập mà bấm vào sẽ được đưa tới trang đăng nhập -->
        <v-btn :to="{ name: 'dashboard' }" variant="text" :prepend-icon="auth.token ? 'mdi-view-dashboard' : 'mdi-lock'">
          Quản lý
        </v-btn>

        <v-btn v-if="!auth.token" :to="{ name: 'login' }" variant="outlined" rounded="pill">Đăng nhập</v-btn>
        <v-btn v-else variant="outlined" rounded="pill" prepend-icon="mdi-logout" @click="auth.logout()">
          {{ auth.user?.fullName }}
        </v-btn>
      </nav>
    </header>

    <router-view />
  </v-main>
</template>

<style scoped>
header {
  position: absolute;
  inset: 0 0 auto 0;
  z-index: 5;
  display: flex;
  flex-wrap: wrap;
  justify-content: space-between;
  align-items: center;
  gap: 8px;
  padding: 20px 32px;
  color: #fff4de;
}
.brand { font-size: 1.5rem; font-weight: 800; color: inherit; text-decoration: none; }
nav { display: flex; flex-wrap: wrap; align-items: center; gap: 4px; }

@media (max-width: 700px) {
  header { padding: 12px; justify-content: center; }
}
</style>
