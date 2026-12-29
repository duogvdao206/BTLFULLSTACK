<script setup>
import CrudPage from '@/components/common/CrudPage.vue'
import { useBranchStore } from '@/stores/crud'
import { required } from '@/utils'

const store = useBranchStore()
const headers = [
  { title: 'Tên chi nhánh', key: 'name' },
  { title: 'Địa chỉ', key: 'address' },
  { title: 'Điện thoại', key: 'phone' },
  { title: 'Trạng thái', key: 'isActive' },
]
const defaultItem = () => ({ name: '', address: '', phone: '', isActive: true })
</script>

<template>
  <CrudPage title="Chi nhánh" :store="store" :headers="headers" :default-item="defaultItem">
    <template #item.isActive="{ item }">
      <v-chip :color="item.isActive ? 'success' : 'grey'" size="small">
        {{ item.isActive ? 'Hoạt động' : 'Ngừng' }}
      </v-chip>
    </template>

    <template #form="{ item }">
      <v-text-field v-model="item.name" label="Tên chi nhánh" :rules="[required]" />
      <v-text-field v-model="item.address" label="Địa chỉ" :rules="[required]" />
      <v-text-field v-model="item.phone" label="Điện thoại" />
      <v-switch v-model="item.isActive" label="Đang hoạt động" color="primary" />
    </template>
  </CrudPage>
</template>
