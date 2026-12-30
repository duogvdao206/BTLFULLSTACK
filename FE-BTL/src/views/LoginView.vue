<script setup>
import BrandLogo from '@/components/common/BrandLogo.vue'
import '@fontsource/baloo-2/800.css'
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { errorMessage } from '@/api/http'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'
import { required } from '@/utils'

const auth = useAuthStore()
const notify = useNotifyStore()
const route = useRoute()
const router = useRouter()

const username = ref('')
const password = ref('')
const loading = ref(false)

async function submit(event) {
  const { valid } = await event
  if (!valid) return
  loading.value = true
  try {
    await auth.login(username.value, password.value)
    router.push(route.query.redirect || { name: 'dashboard' })
  } catch (error) {
    notify.error(errorMessage(error))
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <v-main>
    <v-container class="d-flex justify-center align-center h-100">
      <v-card width="400" title="Đăng nhập" subtitle="Quản lý chuỗi cửa hàng">
        <div class="text-center text-primary text-headline-medium pt-4"><BrandLogo /></div>
        <v-card-text>
          <v-form @submit.prevent="submit">
            <v-text-field v-model="username" label="Tên đăng nhập" :rules="[required]" autofocus />
            <v-text-field v-model="password" label="Mật khẩu" type="password" :rules="[required]" />
            <v-btn type="submit" color="primary" block :loading="loading">Đăng nhập</v-btn>
          </v-form>
          <v-btn :to="{ name: 'home' }" variant="text" block class="mt-2" prepend-icon="mdi-arrow-left">Về trang chủ</v-btn>
        </v-card-text>
      </v-card>
    </v-container>
  </v-main>
</template>
