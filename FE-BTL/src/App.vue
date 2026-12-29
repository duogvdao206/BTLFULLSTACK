<script setup>
import { useNotifyStore } from '@/stores/notify'

const notify = useNotifyStore()
</script>

<template>
  <v-app>
    <router-view />
    <v-snackbar v-model="notify.state.show" :color="notify.state.color" location="top right" :timeout="3000">
      {{ notify.state.text }}
    </v-snackbar>
  </v-app>
</template>
