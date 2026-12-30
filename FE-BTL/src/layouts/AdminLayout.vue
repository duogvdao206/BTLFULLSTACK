<script setup>
import BrandLogo from '@/components/common/BrandLogo.vue'
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'
import { menuRoutes } from '@/router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()
const drawer = ref(null)

const menu = computed(() =>
  menuRoutes.filter((r) => !r.meta.permission || auth.can(r.meta.permission)),
)

function logout() {
  auth.logout()
  router.push({ name: 'home' })
}
</script>

<template>
  <v-navigation-drawer v-model="drawer">
    <v-list nav>
      <v-list-item
        v-for="item in menu"
        :key="item.name"
        :to="{ name: item.name }"
        :prepend-icon="item.meta.icon"
        :title="item.meta.title"
        exact
      />
    </v-list>
  </v-navigation-drawer>

  <v-app-bar color="primary">
    <v-app-bar-nav-icon @click="drawer = !drawer" />
    <v-app-bar-title><BrandLogo /></v-app-bar-title>
    <v-btn :to="{ name: 'home' }" variant="text" prepend-icon="mdi-cup">Trang khách hàng</v-btn>
    <span class="mr-2">{{ auth.user?.fullName }}</span>
    <v-btn icon="mdi-logout" title="Đăng xuất" @click="logout" />
  </v-app-bar>

  <v-main>
    <v-container fluid class="pa-6">
      <router-view />
    </v-container>
  </v-main>
</template>
