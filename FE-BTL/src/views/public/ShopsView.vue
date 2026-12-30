<script setup>
// Danh sách chi nhánh cho khách
import { onMounted, ref } from 'vue'
import { publicApi } from '@/api'
import { errorMessage } from '@/api/http'
import { useNotifyStore } from '@/stores/notify'

const notify = useNotifyStore()
const branches = ref([])

onMounted(async () => {
  try {
    branches.value = (await publicApi.branches()).data
  } catch (error) {
    notify.error(errorMessage(error))
  }
})
</script>

<template>
  <div class="page">
    <v-container>
      <h1 class="text-center mb-8">Chi nhánh</h1>
      <v-row justify="center">
        <v-col v-for="b in branches" :key="b.id" cols="12" md="5">
          <v-card :title="b.name" prepend-icon="mdi-store">
            <v-card-text>
              <div><v-icon icon="mdi-map-marker" size="small" /> {{ b.address }}</div>
              <div v-if="b.phone"><v-icon icon="mdi-phone" size="small" /> {{ b.phone }}</div>
            </v-card-text>
          </v-card>
        </v-col>
      </v-row>
    </v-container>
  </div>
</template>

<style scoped>
.page {
  min-height: 100vh;
  padding-top: 96px;
  background: radial-gradient(circle at 50% 30%, #8a5128, #2e150a);
  color: #fff4de;
}

/* chừa chỗ cho menu 2 dòng */
@media (max-width: 900px) {
  .page { padding-top: 136px; }
}
</style>
