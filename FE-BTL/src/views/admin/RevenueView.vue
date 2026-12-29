<script setup>
import { computed, onMounted, ref } from 'vue'
import { reportApi } from '@/api'
import { errorMessage } from '@/api/http'
import { useNotifyStore } from '@/stores/notify'
import { formatMoney } from '@/utils'

const notify = useNotifyStore()

// yyyy-MM-dd theo giờ máy
const toInput = (date) => date.toLocaleDateString('en-CA')
const today = new Date()
const from = ref(toInput(new Date(today.getFullYear(), today.getMonth(), today.getDate() - 13)))
const to = ref(toInput(today))

const report = ref(null)
const loading = ref(false)
const maxDaily = computed(() => Math.max(...(report.value?.daily.map((d) => d.revenue) ?? []), 1))

async function load() {
  loading.value = true
  try {
    const { data } = await reportApi.revenue({ from: from.value, to: to.value })
    report.value = data
  } catch (error) {
    notify.error(errorMessage(error))
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <div class="d-flex flex-wrap align-center ga-4 mb-4">
    <h2>Thống kê doanh thu</h2>
    <v-spacer />
    <v-text-field v-model="from" type="date" label="Từ ngày" hide-details max-width="180" min-width="160" />
    <v-text-field v-model="to" type="date" label="Đến ngày" hide-details max-width="180" min-width="160" />
    <v-btn color="primary" :loading="loading" @click="load">Xem</v-btn>
  </div>

  <template v-if="report">
    <v-row>
      <v-col cols="12" sm="6">
        <v-card title="Tổng doanh thu">
          <v-card-text class="text-headline-medium">{{ formatMoney(report.totalRevenue) }}</v-card-text>
        </v-card>
      </v-col>
      <v-col cols="12" sm="6">
        <v-card title="Số đơn hàng">
          <v-card-text class="text-headline-medium">{{ report.orderCount }}</v-card-text>
        </v-card>
      </v-col>

      <v-col cols="12" md="6">
        <v-card title="Theo chi nhánh">
          <v-table>
            <thead>
              <tr>
                <th>Chi nhánh</th>
                <th class="text-end">Số đơn</th>
                <th class="text-end">Doanh thu</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="b in report.branches" :key="b.branchId">
                <td>{{ b.branchName }}</td>
                <td class="text-end">{{ b.orderCount }}</td>
                <td class="text-end">{{ formatMoney(b.revenue) }}</td>
              </tr>
              <tr v-if="!report.branches.length">
                <td colspan="3" class="text-center">Không có dữ liệu</td>
              </tr>
            </tbody>
          </v-table>
        </v-card>
      </v-col>

      <v-col cols="12" md="6">
        <v-card title="Theo ngày">
          <v-card-text>
            <div v-for="d in report.daily" :key="d.date" class="mb-3">
              <div class="d-flex justify-space-between">
                <span>{{ new Date(d.date + 'T00:00').toLocaleDateString('vi-VN') }}</span>
                <span>{{ formatMoney(d.revenue) }}</span>
              </div>
              <v-progress-linear :model-value="(d.revenue / maxDaily) * 100" color="secondary" height="8" rounded />
            </div>
            <div v-if="!report.daily.length" class="text-center">Không có dữ liệu</div>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </template>
</template>
