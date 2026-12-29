<script setup>
import { computed } from 'vue'
import { menuRoutes } from '@/router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const shortcuts = computed(() =>
  menuRoutes.filter((r) => r.name !== 'dashboard' && (!r.meta.roles || auth.hasRole(...r.meta.roles))),
)
</script>

<template>
  <h2 class="mb-4">Xin chào, {{ auth.user?.fullName }}</h2>
  <v-row>
    <v-col v-for="item in shortcuts" :key="item.name" cols="12" sm="6" md="3">
      <v-card :to="{ name: item.name }" :prepend-icon="item.meta.icon" :title="item.meta.title" />
    </v-col>
  </v-row>
</template>
