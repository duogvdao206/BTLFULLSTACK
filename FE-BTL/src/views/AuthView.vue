<script setup>
// Trang đăng nhập (/login) và đăng ký (/dang-ky)
import { computed, onUnmounted, reactive, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { errorMessage } from '@/api/http'
import SplashScene from '@/components/auth/SplashScene.vue'
import BrandLogo from '@/components/common/BrandLogo.vue'
import { useAuthStore } from '@/stores/auth'
import { required } from '@/utils'
import '@fontsource/baloo-2/800.css'
import '@/styles/liquid.css'

const auth = useAuthStore()
const route = useRoute()
const router = useRouter()

const isRegister = computed(() => route.name === 'register')
const form = reactive({ fullName: '', username: '', password: '', confirm: '' })
const formRef = ref(null)
const showPassword = ref(false)
const loading = ref(false)

// thông báo hiện ngay trong khung, không dùng popup góc màn hình
const error = ref('')
const done = ref(null) // { title, text } khi thành công
let timer
onUnmounted(() => clearTimeout(timer))

// đổi giữa đăng nhập / đăng ký thì xoá báo lỗi cũ
watch(isRegister, () => {
  error.value = ''
  formRef.value?.resetValidation()
})
// sửa lại ô nhập thì ẩn lỗi vừa báo
watch(form, () => (error.value = ''))

// cùng quy tắc với BE (Dtos.cs)
const rules = {
  username: [required, (v) => !isRegister.value || /^[a-zA-Z0-9._]{3,50}$/.test(v) || 'Từ 3 ký tự: chữ không dấu, số, . hoặc _'],
  password: [required, (v) => !isRegister.value || v.length >= 6 || 'Mật khẩu ít nhất 6 ký tự'],
  confirm: [required, (v) => v === form.password || 'Mật khẩu nhập lại chưa khớp'],
}

async function submit(event) {
  const { valid } = await event
  if (!valid) return
  loading.value = true
  error.value = ''
  try {
    if (isRegister.value) {
      await auth.register({ fullName: form.fullName, username: form.username, password: form.password })
    } else {
      await auth.login(form.username, form.password)
    }
    done.value = {
      title: isRegister.value ? 'Tạo tài khoản thành công' : 'Đăng nhập thành công',
      text: `Chào ${auth.user.fullName}, đang chuyển trang…`,
    }
    // nhân viên vào trang quản lý, khách hàng về trang chủ
    const next = auth.can('admin.access') ? route.query.redirect || { name: 'dashboard' } : { name: 'home' }
    timer = setTimeout(() => router.push(next), 1500) // để kịp đọc thông báo
  } catch (e) {
    error.value =
      isRegister.value && e.response?.status === 404
        ? 'Máy chủ chưa có chức năng đăng ký, hãy chạy lại BE.'
        : errorMessage(e)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <v-main>
    <div class="auth">
      <img class="ground" src="/images/duong-den-song.webp" alt="" />
      <SplashScene />

      <v-theme-provider theme="dark">
        <section class="card liquid">
          <Transition name="done">
            <div v-if="done" class="done" role="status">
              <svg viewBox="0 0 52 52" class="tick">
                <circle cx="26" cy="26" r="24" />
                <path d="M15 27 l8 8 l15 -17" />
              </svg>
              <strong>{{ done.title }}</strong>
              <p>{{ done.text }}</p>
            </div>
          </Transition>

          <div class="brand"><BrandLogo /></div>
          <h1>{{ isRegister ? 'Tạo tài khoản' : 'Chào mừng trở lại' }}</h1>
          <p class="sub">{{ isRegister ? 'Đăng ký để đặt trà sữa nhanh hơn' : 'Đăng nhập để tiếp tục' }}</p>

          <nav class="tabs">
            <router-link :to="{ name: 'login', query: route.query }" replace :class="{ active: !isRegister }">Đăng nhập</router-link>
            <router-link :to="{ name: 'register', query: route.query }" replace :class="{ active: isRegister }">Đăng ký</router-link>
          </nav>

          <v-form ref="formRef" @submit.prevent="submit">
            <v-expand-transition>
              <div v-if="isRegister">
                <label class="field-label" for="auth-name">Họ và tên</label>
                <v-text-field
                  v-model="form.fullName" id="auth-name" prepend-inner-icon="mdi-card-account-details-outline"
                  variant="outlined" rounded="lg" density="comfortable" hide-details="auto" autocomplete="name" :rules="[required]"
                />
              </div>
            </v-expand-transition>
            <label class="field-label" for="auth-user">Tên đăng nhập</label>
            <v-text-field
              v-model="form.username" id="auth-user" prepend-inner-icon="mdi-account-outline"
              variant="outlined" rounded="lg" density="comfortable" hide-details="auto" autocomplete="username" :rules="rules.username"
            />
            <label class="field-label" for="auth-pass">Mật khẩu</label>
            <v-text-field
              v-model="form.password" id="auth-pass" prepend-inner-icon="mdi-lock-outline"
              :type="showPassword ? 'text' : 'password'"
              :append-inner-icon="showPassword ? 'mdi-eye-off-outline' : 'mdi-eye-outline'"
              variant="outlined" rounded="lg" density="comfortable" hide-details="auto"
              :autocomplete="isRegister ? 'new-password' : 'current-password'" :rules="rules.password"
              @click:append-inner="showPassword = !showPassword"
            />
            <v-expand-transition>
              <div v-if="isRegister">
                <label class="field-label" for="auth-confirm">Nhập lại mật khẩu</label>
                <v-text-field
                  v-model="form.confirm" id="auth-confirm" prepend-inner-icon="mdi-lock-check-outline"
                  :type="showPassword ? 'text' : 'password'"
                  variant="outlined" rounded="lg" density="comfortable" hide-details="auto" autocomplete="new-password" :rules="rules.confirm"
                />
              </div>
            </v-expand-transition>

            <v-expand-transition>
              <p v-if="error" :key="error" class="error" role="alert">
                <v-icon icon="mdi-alert-circle-outline" size="18" /> {{ error }}
              </p>
            </v-expand-transition>

            <v-btn type="submit" class="submit" block size="large" rounded="pill" variant="flat" :loading="loading">
              {{ isRegister ? 'Đăng ký' : 'Đăng nhập' }}
            </v-btn>
          </v-form>

          <router-link :to="{ name: 'home' }" class="back"><v-icon icon="mdi-arrow-left" size="16" /> Về trang chủ</router-link>
        </section>
      </v-theme-provider>
    </div>
  </v-main>
</template>

<style scoped>
.auth {
  position: relative;
  isolation: isolate;
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center; /* cảnh và khung nhập đứng cạnh nhau ở giữa màn hình */
  gap: clamp(16px, 4vw, 80px);
  padding: 16px;
  overflow: hidden;
  background: radial-gradient(circle at 40% 45%, #b8702f, #3d1c0e 75%);
  color: #fff4de;
}
/* dòng sữa mờ trải hết đáy trang làm nền */
.ground { position: absolute; left: 0; bottom: 0; z-index: -1; width: 100%; height: 40vh; object-fit: fill; opacity: 0.45; }
.field-label { display: block; margin: 0 0 4px 4px; font-size: 0.82rem; font-weight: 600; }
/* ô được trình duyệt tự điền: bỏ nền xanh xám mặc định */
.card :deep(input:-webkit-autofill) { -webkit-text-fill-color: #fff; transition: background-color 100000s; }
.card {
  position: relative;
  z-index: 1;
  width: min(400px, 100%);
  padding: 26px 28px 18px;
  border-radius: 28px;
  --liquid-dim: 0.72;
  animation: card-in 0.8s cubic-bezier(0.22, 1, 0.36, 1) both;
}
@keyframes card-in { from { opacity: 0; translate: 60px 0; } }

/* lỗi: khung đỏ nhạt ngay trên nút, rung nhẹ để dễ thấy */
.error { display: flex; align-items: center; gap: 8px; margin-bottom: 8px; padding: 8px 12px; border-radius: 12px; border: 1px solid rgba(255, 150, 140, 0.7); background: rgba(200, 45, 35, 0.35); font-size: 0.85rem; animation: shake 0.45s; }
@keyframes shake { 20%, 60% { translate: -6px 0; } 40%, 80% { translate: 6px 0; } }

/* thành công: phủ lên form */
.done { position: absolute; inset: 0; z-index: 2; display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 10px; padding: 24px; border-radius: inherit; text-align: center; background: rgba(61, 28, 14, 0.94); }
.done strong { font-family: 'Baloo 2', sans-serif; font-size: 1.35rem; }
.done p { font-size: 0.9rem; opacity: 0.85; }
.done-enter-active { transition: opacity 0.35s; }
.done-enter-from { opacity: 0; }
.tick { width: 84px; height: 84px; fill: none; stroke: #9be27a; stroke-width: 3.5; stroke-linecap: round; stroke-linejoin: round; }
.tick circle { stroke-dasharray: 151; animation: stroke 0.6s ease-out both; }
.tick path { stroke-dasharray: 36; animation: stroke-tick 0.35s ease-out 0.5s both; }
@keyframes stroke { from { stroke-dashoffset: 151; } }
@keyframes stroke-tick { from { stroke-dashoffset: 36; } }

.brand { text-align: center; font-size: 1.4rem; }
h1 { margin-top: 8px; text-align: center; font-family: 'Baloo 2', sans-serif; font-size: 1.7rem; }
.sub { text-align: center; font-size: 0.88rem; opacity: 0.85; }

.tabs { display: flex; gap: 4px; margin: 16px 0 18px; padding: 4px; border-radius: 999px; background: rgba(0, 0, 0, 0.2); }
.tabs a { flex: 1; padding: 7px; border-radius: 999px; text-align: center; font-size: 0.9rem; font-weight: 600; color: inherit; text-decoration: none; transition: background 0.3s, color 0.3s; }
.tabs a.active { background: #fff8ec; color: #3d1c0e; text-shadow: none; }

.v-input { margin-bottom: 10px; }
.submit { margin-top: 6px; background: #fff8ec !important; color: #3d1c0e !important; font-weight: 700; text-shadow: none; letter-spacing: 0; text-transform: none; }
.back { display: block; margin-top: 14px; text-align: center; font-size: 0.85rem; color: inherit; opacity: 0.85; text-decoration: none; }

/* màn hẹp: cảnh ở trên, khung nhập ở dưới */
@media (max-width: 899px) {
  .auth { flex-direction: column; justify-content: flex-start; }
}
</style>
