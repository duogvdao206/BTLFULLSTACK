<script setup>
import { computed } from 'vue'
import { menuRoutes } from '@/router'
import { ROLE_LABELS } from '@/auth/permissions'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const shortcuts = computed(() =>
  menuRoutes.filter((r) => r.name !== 'dashboard' && (auth.can(r.meta.permission))),
)
</script>

<template>
  <h2>Xin chào, {{ auth.user?.fullName }}</h2>
  <p class="mb-4">Quyền của bạn: {{ ROLE_LABELS[auth.user?.role] }}</p>
  <v-row>
    <v-col v-for="item in shortcuts" :key="item.name" cols="12" sm="6" md="3">
      <v-card :to="{ name: item.name }" :prepend-icon="item.meta.icon" :title="item.meta.title" />
    </v-col>
  </v-row>
</template>
