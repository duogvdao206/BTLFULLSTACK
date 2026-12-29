<script setup>
import CrudPage from '@/components/common/CrudPage.vue'
import { useIngredientStore } from '@/stores/crud'
import { formatMoney, nonNegative, required } from '@/utils'

const store = useIngredientStore()
const headers = [
  { title: 'Tên nguyên liệu', key: 'name' },
  { title: 'Đơn vị', key: 'unit' },
  { title: 'Giá vốn / đơn vị', key: 'costPerUnit', align: 'end' },
]
const defaultItem = () => ({ name: '', unit: 'g', costPerUnit: 0, isActive: true })
</script>

<template>
  <CrudPage title="Nguyên liệu" :store="store" :headers="headers" :default-item="defaultItem">
    <template #item.costPerUnit="{ item }">{{ formatMoney(item.costPerUnit) }}</template>

    <template #form="{ item }">
      <v-text-field v-model="item.name" label="Tên nguyên liệu" :rules="[required]" />
      <v-select v-model="item.unit" label="Đơn vị" :items="['g', 'ml', 'cái']" :rules="[required]" />
      <v-text-field
        v-model.number="item.costPerUnit"
        label="Giá vốn / đơn vị (đ)"
        type="number"
        :rules="[required, nonNegative]"
      />
    </template>
  </CrudPage>
</template>
