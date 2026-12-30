<script setup>
// Danh sách chi nhánh cho khách: ảnh quán, địa chỉ và bản đồ nhỏ
import { onMounted, reactive, ref } from 'vue'
import { publicApi } from '@/api'
import { errorMessage } from '@/api/http'
import { useFlavorStore } from '@/stores/flavor'
import { useNotifyStore } from '@/stores/notify'

const notify = useNotifyStore()
const theme = useFlavorStore() // nền theo vị cốc đang chọn ở trang chủ
const branches = ref([])

// Ảnh quán đặt theo mã chi nhánh: public/images/chi-nhanh-<id>.jpg. Chưa có ảnh thì hiện khung chờ.
const photo = (branch) => `/images/chi-nhanh-${branch.id}.jpg`
const missing = reactive({})

// Bản đồ nhúng của Google, tìm theo địa chỉ (không cần API key)
const query = (branch) => encodeURIComponent(`${branch.address}, Việt Nam`)
const mapEmbed = (branch) => `https://www.google.com/maps?q=${query(branch)}&z=16&output=embed`
const mapLink = (branch) => `https://www.google.com/maps/search/?api=1&query=${query(branch)}`

onMounted(async () => {
  try {
    branches.value = (await publicApi.branches()).data
  } catch (error) {
    notify.error(errorMessage(error))
  }
})
</script>

<template>
  <div class="page" :style="{ background: theme.background }">

    <div class="grid">
      <article v-for="b in branches" :key="b.id">
        <div class="photo">
          <img v-if="!missing[b.id]" :src="photo(b)" :alt="b.name" @error="missing[b.id] = true" />
          <div v-else class="placeholder">
            <img src="/logo.png" alt="" />
            <span>Chưa có ảnh quán</span>
          </div>
        </div>

        <div class="body">
          <div class="info">
            <h2>{{ b.name }}</h2>
            <p>
              <v-icon icon="mdi-map-marker" size="small" /> {{ b.address }}
              <template v-if="b.phone">&nbsp; <v-icon icon="mdi-phone" size="small" /> {{ b.phone }}</template>
            </p>
            <v-btn :href="mapLink(b)" target="_blank" rel="noopener" color="primary" rounded="pill" size="x-small" prepend-icon="mdi-directions">
              Chỉ đường
            </v-btn>
          </div>

          <iframe :src="mapEmbed(b)" :title="`Bản đồ ${b.name}`" loading="lazy" referrerpolicy="no-referrer" />
        </div>
      </article>
    </div>
  </div>
</template>

<style scoped>
.page {
  min-height: 100vh;
  padding: 80px 32px 40px;
  color: #fff4de;
}

/* 2 chi nhánh một dòng, phủ hết bề ngang */
.grid { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 32px; }
article {
  overflow: hidden;
  border-radius: 20px;
  background: #fbf7f0;
  color: #3d2418;
  box-shadow: 0 20px 40px rgba(0, 0, 0, 0.35);
}

.photo { height: clamp(240px, 64vh, 620px); }
.photo > img { display: block; width: 100%; height: 100%; object-fit: cover; object-position: center 21%; } /* ảnh dọc: lấy phần có biển hiệu */
.placeholder {
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  gap: 8px;
  height: 100%;
  background: linear-gradient(135deg, #f0dfc4, #d9b98f);
}
.placeholder img { width: 110px; }

.body { display: grid; grid-template-columns: 3fr 2fr; gap: 12px; padding: 8px 14px; font-size: 0.9rem; }
.info { display: flex; flex-direction: column; align-items: flex-start; gap: 2px; }
h2 { font-size: 1.25rem; line-height: 1.2; }
.info h2, .info p { margin: 0; }
.info { justify-content: center; }
iframe { width: 100%; height: 78px; border: 0; border-radius: 12px; }

@media (max-width: 1000px) {
  .body { grid-template-columns: 1fr; }
}
@media (max-width: 700px) {
  .grid { grid-template-columns: 1fr; }
  .page { padding-inline: 12px; }
}

/* chừa chỗ cho menu 2 dòng */
@media (max-width: 900px) {
  .page { padding-top: 120px; }
}
</style>
